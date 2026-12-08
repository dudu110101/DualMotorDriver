# 듀얼 DC 모터 드라이버 통합 제어 시스템

Arduino Uno 1개 + IRLZ44N 2개로 DC 모터 2대를 구동하고, C# WinForms HMI 하나에서 제어한다.

| 구분 | 드라이버 A | 드라이버 B (정원형) |
|---|---|---|
| 기능 | 수동 PWM 속도 제어 | 자동 가속·감속·반복 |
| Arduino | `MotorA.ino` | `MotorB.ino` |
| WinForms | `Controls/DriverAControl` | `Controls/DriverBControl` |
| 상태 LED | 초록 D4 | 파랑 D5 |

공통(둘이 같이 관리): `DualMotorDriver.ino`, `Protocol/`, `Comm/SerialLink.cs`, `MainForm`

## 폴더 구조

```
DualMotorDriver/
├─ Arduino/DualMotorDriver/
│   ├─ DualMotorDriver.ino   공통: 핀, 시리얼 파서, 워치독, 오류, LED, 상태 보고
│   ├─ MotorA.ino            A: 수동 PWM
│   └─ MotorB.ino            B: 자동 패턴 상태 머신 (millis 기반)
├─ DualMotorHmi.sln
└─ DualMotorHmi/             C# WinForms (.NET Framework 4.8)
    ├─ MainForm              연결, 보드 LED 표시, 비상 정지, 모의 오류/해제, 로그
    ├─ Controls/
    │   ├─ DriverAControl    A 탭: 슬라이더, 30/50/70% 프리셋, START/STOP, PWM 그래프
    │   ├─ DriverBControl    B 탭: 가속/감속/반복/STOP, 패턴 설정, PWM 그래프
    │   ├─ LedIndicator      원형 LED 표시 컨트롤
    │   └─ DutyGraph         최근 30초 PWM 그래프 컨트롤
    ├─ Comm/SerialLink.cs    시리얼 연결, 줄 단위 수신, PING 하트비트, 응답 감시
    └─ Protocol/             명령 문자열(Commands) / 수신 메시지 파싱(Messages)
```

탭 화면을 UserControl로 나눠 두었기 때문에, 각자 자기 Control만 고치면 `MainForm.Designer.cs`가 충돌하지 않는다.

## 배선

| Arduino | 연결 |
|---|---|
| D9 | 220Ω → MOSFET A Gate (Gate–GND 10kΩ) |
| D10 | 220Ω → MOSFET B Gate (Gate–GND 10kΩ) |
| D4 | 220Ω → 초록 LED → GND |
| D5 | 220Ω → 파랑 LED → GND |
| D6 | 220Ω → 빨강 LED → GND |
| GND | 외부 모터 전원 GND와 공통 |

- PWM 핀을 바꾸면 `DualMotorDriver.ino` 맨 위의 `PIN_MOTOR_A/B`만 수정하면 된다.
- D9/D10은 같은 Timer1(약 490Hz)을 쓴다. **Servo 라이브러리를 함께 쓰면 안 된다.**
- 빨강 LED: 모의 오류 = 계속 점등, 통신 오류 = 점멸.

## 실행 방법

1. **Arduino**: `Arduino/DualMotorDriver/DualMotorDriver.ino`를 Arduino IDE로 연다(세 파일이 탭으로 함께 열림). 보드는 Arduino Uno로 선택하고 업로드한다.
   - 시리얼 모니터(115200, 줄바꿈)만으로도 시험할 수 있다: `A,PWM,50` → `A,START` → `B,START,REPEAT` → `E`(모의 오류) → `R`(해제)
   - **HMI를 실행하기 전에 시리얼 모니터를 반드시 닫는다.** 열려 있으면 포트를 쓸 수 없다.
2. **HMI**: `DualMotorHmi.sln`을 Visual Studio 2022로 열고 실행(F5)한다. 명령줄에서는 아래처럼 빌드한다.
   ```powershell
   dotnet build DualMotorHmi.sln -c Release
   ```
   실행 파일: `DualMotorHmi\bin\Release\net48\DualMotorHmi.exe`
3. COM 포트를 선택하고 [연결]을 누른다. 연결하면 Uno가 리셋되므로 약 2초 뒤에 "통신 정상"으로 바뀐다.

## 시리얼 프로토콜

115200bps, 8N1, ASCII. 명령 1건 = 한 줄(`\n`). 대소문자는 구분하지 않는다.

### PC → Arduino

| 명령 | 의미 |
|---|---|
| `PING` | 하트비트 (HMI가 300ms마다 송신). 첫 PING부터 보드 워치독이 동작한다 |
| `BYE` | HMI 정상 종료: 전체 정지 + 워치독 해제 |
| `ALL,STOP` | 비상 정지 (A, B 모두) |
| `ERR,SIM` (또는 `E`) | 모의 오류: 전체 정지 + 빨강 LED, 운전 잠금 |
| `ERR,RESET` (또는 `R`) | 오류 해제 |
| `A,START` / `A,STOP` | A 운전 / 정지 |
| `A,PWM,<0~100>` | A 듀티비 설정 (운전 중이면 즉시 반영) |
| `B,START,<ACCEL\|DECEL\|REPEAT>` | B 자동 패턴 시작 |
| `B,STOP` | B 정지 |
| `B,CFG,<하한>,<상한>,<단계%>,<간격ms>` | B 패턴 설정 (정지 중에만. 기본값 `20,80,5,200`) |

### Arduino → PC

| 메시지 | 시점 |
|---|---|
| `HELLO,DUAL_DRV,1` | 부팅(리셋) 직후. HMI는 이 메시지를 받으면 화면의 A 설정값과 B 패턴 설정을 다시 보낸다 |
| `A,STATE,<RUN\|STOP>,<설정 듀티>` | 200ms마다 + 변경 시 |
| `B,STATE,<RUN\|STOP>,<모드>,<UP\|DOWN\|HOLD>,<현재 듀티>` | 200ms마다 + 단계 변경 시 |
| `B,CFG,<하한>,<상한>,<단계%>,<간격ms>` | 부팅 시 + 설정 변경 시 |
| `ERR,STATE,<NONE\|COMM\|SIM>` | 200ms마다 + 변경 시 |
| `NAK,<LOCKED\|BUSY\|BAD_CFG\|BAD_CMD\|UNKNOWN>` | 명령을 거부했을 때 |

프로토콜을 바꿀 때는 **Arduino 스케치 / `Protocol/` / 이 표** 세 곳을 함께 고친다.

## 안전 동작

| 상황 | 보드 | HMI |
|---|---|---|
| 비상 정지 버튼 | A, B 즉시 정지 | - |
| 모의 오류 | 전체 정지, 빨강 점등, START 거부(`NAK,LOCKED`) | "모의 오류로 전체 정지됨", START 버튼 비활성 |
| USB 분리 / HMI 강제 종료 | PING이 1.5초 끊기면 전체 정지, 빨강 점멸 | 1초 무응답이면 "응답 없음", 송신 실패 시 연결 해제 |
| HMI 정상 종료 / 연결 해제 | `ALL,STOP` + `BYE` 수신 → 정지, 워치독 해제 | - |
| 오류 해제 | [오류 해제] 버튼(`ERR,RESET`)으로만 해제 | - |

B 패턴은 `delay()` 없이 진행되므로, 가속 도중이라도 정지·오류 명령이 즉시 반영된다.

## 시연 순서

1. HMI 실행 → COM 연결 → "통신 정상" 확인
2. A 탭: 30% → 50% → 70% 프리셋, START → 모터 A 속도 변화 + 초록 LED
3. A STOP → B 탭: [가속 20→80%] → 그래프 상승 + 파랑 LED
4. [반복] → 그래프 톱니파 확인 → [STOP]
5. [모의 오류] → 전체 정지 + 빨강 점등, START가 거부되는지 확인 → [오류 해제]
6. B 반복 운전 중 USB 분리 → 1.5초 안에 모터 정지 + 빨강 점멸 (통신 오류) → 재연결 후 [오류 해제]
