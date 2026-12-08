/*
 * 듀얼 DC 모터 드라이버 통합 스케치 (Arduino Uno)
 *
 *  DualMotorDriver.ino : 공통부 - 핀, 시리얼 명령 처리, 통신 워치독, 오류 상태, LED, 상태 보고
 *  MotorA.ino          : A 담당 - 수동 PWM 속도 제어
 *  MotorB.ino          : B 담당 - 자동 가속/감속/반복 제어 (millis 기반 상태 머신)
 *
 *  세 파일은 같은 폴더에 두면 Arduino IDE가 하나로 합쳐서 컴파일한다.
 *
 *  배선
 *   D9  → 220Ω → MOSFET A Gate (Gate-GND 10kΩ 풀다운)
 *   D10 → 220Ω → MOSFET B Gate (Gate-GND 10kΩ 풀다운)
 *   D4  → 220Ω → 초록 LED → GND   (A 운전 명령)
 *   D5  → 220Ω → 파랑 LED → GND   (B 운전 명령)
 *   D6  → 220Ω → 빨강 LED → GND   (오류: 모의 오류=점등, 통신 오류=점멸)
 *   ※ D9/D10은 같은 Timer1 PWM(약 490Hz). Servo 라이브러리를 쓰면 PWM이 깨지므로 사용 금지.
 *
 *  시리얼: 115200bps, 명령 1건 = 한 줄(\n). 프로토콜 전체는 README.md 참고.
 *  시리얼 모니터로 단독 시험할 때: "A,START", "A,PWM,50", "B,START,REPEAT", "ALL,STOP",
 *  "E"(모의 오류), "R"(오류 해제) 를 입력하면 된다. 이때는 PING을 보내지 않으므로 워치독이 동작하지 않는다.
 */

// ---------------- 핀 배정 ----------------
const byte PIN_MOTOR_A = 9;
const byte PIN_MOTOR_B = 10;
const byte PIN_LED_A   = 4;   // 초록
const byte PIN_LED_B   = 5;   // 파랑
const byte PIN_LED_ERR = 6;   // 빨강

// ---------------- 동작 설정 ----------------
const unsigned long BAUD             = 115200;
const unsigned long WATCHDOG_MS      = 1500;  // PC의 PING이 이 시간 동안 없으면 통신 오류
const unsigned long STATUS_PERIOD_MS = 200;   // 상태 보고 주기
const unsigned long ERR_BLINK_MS     = 250;   // 통신 오류 시 빨간 LED 점멸 주기

// ---------------- 오류 상태 ----------------
const byte ERR_NONE = 0;
const byte ERR_COMM = 1;   // PC 통신 끊김 (워치독)
const byte ERR_SIM  = 2;   // 모의 오류 (PC 버튼 또는 시리얼 "E")

byte errorCode = ERR_NONE;

// ---------------- 통신 상태 ----------------
bool watchdogArmed = false;        // 첫 PING을 받은 뒤부터 감시 시작
unsigned long lastPingMs = 0;
unsigned long lastStatusMs = 0;

char rxBuf[48];
byte rxLen = 0;
bool rxOverflow = false;

// ============================================================
void setup() {
  // 부팅 직후 모터가 튀지 않도록 출력 레벨을 먼저 LOW로 둔 뒤 출력 모드로 전환
  digitalWrite(PIN_MOTOR_A, LOW);
  digitalWrite(PIN_MOTOR_B, LOW);
  digitalWrite(PIN_LED_A, LOW);
  digitalWrite(PIN_LED_B, LOW);
  digitalWrite(PIN_LED_ERR, LOW);

  pinMode(PIN_MOTOR_A, OUTPUT);
  pinMode(PIN_MOTOR_B, OUTPUT);
  pinMode(PIN_LED_A, OUTPUT);
  pinMode(PIN_LED_B, OUTPUT);
  pinMode(PIN_LED_ERR, OUTPUT);

  motorASetup();
  motorBSetup();

  Serial.begin(BAUD);
  Serial.println(F("HELLO,DUAL_DRV,1"));
  motorBReportConfig();
  sendStatus();
}

void loop() {
  readSerial();
  checkWatchdog();
  motorBUpdate();          // B 자동 패턴 진행 (블로킹 없음)
  updateLeds();

  if (millis() - lastStatusMs >= STATUS_PERIOD_MS) {
    sendStatus();
  }
}

// ============================================================
// 공통 유틸
// ============================================================

// 듀티비(0~100%) → analogWrite 값(0~255)
byte dutyToPwm(int percent) {
  if (percent < 0) percent = 0;
  if (percent > 100) percent = 100;
  return (byte)((percent * 255UL + 50) / 100);
}

bool isLocked() {
  return errorCode != ERR_NONE;
}

void sendNak(const char* reason) {
  Serial.print(F("NAK,"));
  Serial.println(reason);
}

void stopAll() {
  motorAStop();
  motorBStop();
}

// ============================================================
// 오류 처리
// ============================================================
void enterError(byte code) {
  stopAll();
  errorCode = code;
  sendStatus();
}

void clearError() {
  errorCode = ERR_NONE;
  lastPingMs = millis();   // 해제 직후 워치독이 바로 다시 걸리지 않도록
  sendStatus();
}

void checkWatchdog() {
  if (!watchdogArmed || errorCode != ERR_NONE) return;
  if (millis() - lastPingMs > WATCHDOG_MS) {
    enterError(ERR_COMM);
  }
}

// ============================================================
// LED: 실제 회전이 아니라 Arduino의 운전 명령 상태를 표시
// ============================================================
void updateLeds() {
  digitalWrite(PIN_LED_A, motorAIsRunning() ? HIGH : LOW);
  digitalWrite(PIN_LED_B, motorBIsRunning() ? HIGH : LOW);

  bool errOn = false;
  if (errorCode == ERR_SIM) {
    errOn = true;                                        // 모의 오류: 계속 점등
  } else if (errorCode == ERR_COMM) {
    errOn = ((millis() / ERR_BLINK_MS) % 2) == 0;        // 통신 오류: 점멸
  }
  digitalWrite(PIN_LED_ERR, errOn ? HIGH : LOW);
}

// ============================================================
// 상태 보고
// ============================================================
void sendStatus() {
  lastStatusMs = millis();
  motorAReport();
  motorBReport();
  Serial.print(F("ERR,STATE,"));
  if (errorCode == ERR_COMM)      Serial.println(F("COMM"));
  else if (errorCode == ERR_SIM)  Serial.println(F("SIM"));
  else                            Serial.println(F("NONE"));
}

// ============================================================
// 시리얼 수신: 한 줄씩 모아서 handleLine()으로 전달
// ============================================================
void readSerial() {
  while (Serial.available() > 0) {
    char c = (char)Serial.read();
    if (c == '\r') continue;

    if (c == '\n') {
      if (!rxOverflow && rxLen > 0) {
        rxBuf[rxLen] = '\0';
        handleLine(rxBuf);
      }
      rxLen = 0;
      rxOverflow = false;
    } else if (rxLen < sizeof(rxBuf) - 1) {
      rxBuf[rxLen++] = c;
    } else {
      rxOverflow = true;   // 너무 긴 줄은 줄바꿈까지 통째로 버림
    }
  }
}

void handleLine(char* line) {
  for (char* p = line; *p; ++p) *p = toupper(*p);

  char* tok[6];
  byte n = 0;
  char* t = strtok(line, ",");
  while (t != NULL && n < 6) {
    tok[n++] = t;
    t = strtok(NULL, ",");
  }
  if (n == 0) return;

  // --- 공통 명령 ---
  if (strcmp(tok[0], "PING") == 0) {
    lastPingMs = millis();
    watchdogArmed = true;
    return;
  }
  if (strcmp(tok[0], "BYE") == 0) {          // PC가 정상 종료: 정지 후 워치독 해제
    stopAll();
    watchdogArmed = false;
    sendStatus();
    return;
  }
  if (strcmp(tok[0], "ALL") == 0 && n >= 2 && strcmp(tok[1], "STOP") == 0) {
    stopAll();
    sendStatus();
    return;
  }
  if ((strcmp(tok[0], "ERR") == 0 && n >= 2 && strcmp(tok[1], "SIM") == 0) || strcmp(tok[0], "E") == 0) {
    enterError(ERR_SIM);
    return;
  }
  if ((strcmp(tok[0], "ERR") == 0 && n >= 2 && strcmp(tok[1], "RESET") == 0) || strcmp(tok[0], "R") == 0) {
    clearError();
    return;
  }

  // --- 채널별 명령 ---
  if (strcmp(tok[0], "A") == 0) {
    if (!motorACommand(tok, n)) sendNak("BAD_CMD");
    return;
  }
  if (strcmp(tok[0], "B") == 0) {
    if (!motorBCommand(tok, n)) sendNak("BAD_CMD");
    return;
  }

  sendNak("UNKNOWN");
}
