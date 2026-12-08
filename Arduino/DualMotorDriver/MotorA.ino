/*
 * 모터 A - 수동 PWM 속도 제어 (A 담당)
 *
 *  명령
 *   A,START      설정된 듀티비로 운전 시작 (오류 상태에서는 거부)
 *   A,STOP       정지
 *   A,PWM,<0~100> 듀티비 설정. 운전 중이면 즉시 반영
 *
 *  보고
 *   A,STATE,<RUN|STOP>,<설정 듀티>
 */

bool aRunning = false;
int  aDuty    = 0;      // 설정 듀티비 (0~100)

void motorASetup() {
  aRunning = false;
  aDuty = 0;
  motorAApply();
}

void motorAApply() {
  analogWrite(PIN_MOTOR_A, aRunning ? dutyToPwm(aDuty) : 0);
}

void motorAStop() {
  aRunning = false;
  motorAApply();
}

bool motorAIsRunning() {
  return aRunning;
}

// 처리한 명령이면 true, 형식이 틀리면 false (공통부가 NAK 송신)
bool motorACommand(char** tok, byte n) {
  if (n < 2) return false;

  if (strcmp(tok[1], "START") == 0) {
    if (isLocked()) { sendNak("LOCKED"); return true; }
    aRunning = true;
    motorAApply();
  } else if (strcmp(tok[1], "STOP") == 0) {
    motorAStop();
  } else if (strcmp(tok[1], "PWM") == 0 && n >= 3) {
    aDuty = constrain(atoi(tok[2]), 0, 100);
    motorAApply();
  } else {
    return false;
  }

  motorAReport();
  return true;
}

void motorAReport() {
  Serial.print(F("A,STATE,"));
  Serial.print(aRunning ? F("RUN,") : F("STOP,"));
  Serial.println(aDuty);
}
