/*
 * 모터 B - 자동 가속·감속·반복 제어 (B 담당)
 *
 *  delay() 없이 millis()로 단계를 진행하는 상태 머신.
 *  운전 중에도 loop()가 계속 돌기 때문에 STOP / ALL,STOP / 통신 오류가 즉시 반영된다.
 *
 *  모드
 *   ACCEL  : 하한 → 상한까지 단계적으로 증가, 도달 후 상한 유지(HOLD)
 *   DECEL  : 상한 → 하한까지 단계적으로 감소, 도달 후 하한 유지(HOLD)
 *   REPEAT : 하한 → 상한 → 하한 … 반복 (정지 명령 전까지)
 *
 *  명령
 *   B,START,<ACCEL|DECEL|REPEAT>
 *   B,STOP
 *   B,CFG,<하한>,<상한>,<단계%>,<간격ms>   (정지 상태에서만 변경 가능)
 *
 *  보고
 *   B,STATE,<RUN|STOP>,<모드>,<UP|DOWN|HOLD>,<현재 출력 듀티>
 *   B,CFG,<하한>,<상한>,<단계%>,<간격ms>
 */

const byte B_MODE_ACCEL  = 0;
const byte B_MODE_DECEL  = 1;
const byte B_MODE_REPEAT = 2;

const byte B_PHASE_UP   = 0;
const byte B_PHASE_DOWN = 1;
const byte B_PHASE_HOLD = 2;

// 패턴 설정 (기본: 20% ↔ 80%, 5%씩, 200ms 간격 → 한 구간 약 2.4초)
int bLow        = 20;
int bHigh       = 80;
int bStep       = 5;
unsigned int bIntervalMs = 200;

// 상태
bool bRunning = false;
byte bMode    = B_MODE_ACCEL;
byte bPhase   = B_PHASE_HOLD;
int  bDuty    = 0;               // 현재 출력 듀티
unsigned long bLastStepMs = 0;

void motorBSetup() {
  bRunning = false;
  bDuty = 0;
  bPhase = B_PHASE_HOLD;
  motorBApply();
}

void motorBApply() {
  analogWrite(PIN_MOTOR_B, bRunning ? dutyToPwm(bDuty) : 0);
}

void motorBStop() {
  bRunning = false;
  bDuty = 0;
  bPhase = B_PHASE_HOLD;
  motorBApply();
}

bool motorBIsRunning() {
  return bRunning;
}

void motorBStart(byte mode) {
  bMode = mode;
  if (mode == B_MODE_DECEL) {
    bDuty = bHigh;
    bPhase = B_PHASE_DOWN;
  } else {                       // ACCEL, REPEAT 은 하한에서 출발
    bDuty = bLow;
    bPhase = B_PHASE_UP;
  }
  bRunning = true;
  bLastStepMs = millis();
  motorBApply();
}

// loop()에서 매번 호출. 간격이 지났을 때만 한 단계 진행
void motorBUpdate() {
  if (!bRunning || bPhase == B_PHASE_HOLD) return;
  if (millis() - bLastStepMs < bIntervalMs) return;
  bLastStepMs = millis();

  if (bPhase == B_PHASE_UP) {
    bDuty += bStep;
    if (bDuty >= bHigh) {
      bDuty = bHigh;
      bPhase = (bMode == B_MODE_REPEAT) ? B_PHASE_DOWN : B_PHASE_HOLD;
    }
  } else {                       // B_PHASE_DOWN
    bDuty -= bStep;
    if (bDuty <= bLow) {
      bDuty = bLow;
      bPhase = (bMode == B_MODE_REPEAT) ? B_PHASE_UP : B_PHASE_HOLD;
    }
  }

  motorBApply();
  motorBReport();
}

bool motorBCommand(char** tok, byte n) {
  if (n < 2) return false;

  if (strcmp(tok[1], "START") == 0 && n >= 3) {
    if (isLocked()) { sendNak("LOCKED"); return true; }
    if      (strcmp(tok[2], "ACCEL") == 0)  motorBStart(B_MODE_ACCEL);
    else if (strcmp(tok[2], "DECEL") == 0)  motorBStart(B_MODE_DECEL);
    else if (strcmp(tok[2], "REPEAT") == 0) motorBStart(B_MODE_REPEAT);
    else return false;
    motorBReport();
    return true;
  }

  if (strcmp(tok[1], "STOP") == 0) {
    motorBStop();
    motorBReport();
    return true;
  }

  if (strcmp(tok[1], "CFG") == 0 && n >= 6) {
    if (bRunning) { sendNak("BUSY"); return true; }
    int lo  = atoi(tok[2]);
    int hi  = atoi(tok[3]);
    int st  = atoi(tok[4]);
    long iv = atol(tok[5]);
    if (lo < 0 || hi > 100 || lo >= hi || st < 1 || st > 50 || iv < 50 || iv > 5000) {
      sendNak("BAD_CFG");
      return true;
    }
    bLow = lo;
    bHigh = hi;
    bStep = st;
    bIntervalMs = (unsigned int)iv;
    motorBReportConfig();
    return true;
  }

  return false;
}

void motorBReport() {
  Serial.print(F("B,STATE,"));
  Serial.print(bRunning ? F("RUN,") : F("STOP,"));
  if      (bMode == B_MODE_DECEL)  Serial.print(F("DECEL,"));
  else if (bMode == B_MODE_REPEAT) Serial.print(F("REPEAT,"));
  else                             Serial.print(F("ACCEL,"));
  if      (bPhase == B_PHASE_UP)   Serial.print(F("UP,"));
  else if (bPhase == B_PHASE_DOWN) Serial.print(F("DOWN,"));
  else                             Serial.print(F("HOLD,"));
  Serial.println(bDuty);
}

void motorBReportConfig() {
  Serial.print(F("B,CFG,"));
  Serial.print(bLow);   Serial.print(',');
  Serial.print(bHigh);  Serial.print(',');
  Serial.print(bStep);  Serial.print(',');
  Serial.println(bIntervalMs);
}
