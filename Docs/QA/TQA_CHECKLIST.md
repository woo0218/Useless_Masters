# Docs/QA/TQA_CHECKLIST.md — Useless Masters
## Technical QA 체크리스트 (Codex 담당)

> 재미 판단은 이 문서의 범위 밖이다.
> 구현이 문서와 일치하는지, 빌드가 안정적인지만 검증한다.
> 참조: `02_Technical_Spec.md`, `CODEX.md`

---

## 1. Architecture TQA

**목적:** 프로젝트 폴더 구조가 `02_Technical_Spec.md` 섹션 1과 일치하는지 확인.

```
[ ] Assets/_Game/Common/Managers 존재
[ ] Assets/_Game/Common/UI 존재
[ ] Assets/_Game/Common/Data 존재
[ ] Assets/_Game/MiniGames/Cat/Scripts 존재
[ ] Assets/_Game/MiniGames/Cat/Data 존재
[ ] Assets/_Game/MiniGames/Glasses/Scripts 존재
[ ] Assets/_Game/MiniGames/Glasses/Data 존재
[ ] Assets/_Game/MiniGames/Sculpt/Scripts 존재
[ ] Assets/_Game/MiniGames/Sculpt/Data 존재
[ ] Assets/_Game/Result/Scripts 존재
[ ] Assets/_Game/Result/Data 존재
[ ] Scenes/MainMenu.unity 존재
[ ] Scenes/MiniGameSelect.unity 존재
[ ] Scenes/Cat.unity 존재
[ ] Scenes/Glasses.unity 존재
[ ] Scenes/Sculpt.unity 존재
[ ] Scenes/Result.unity 존재
```

---

## 2. Data Externalization TQA

**목적:** 게임플레이 수치가 SO/JSON 외부화되어 있고 코드에 하드코딩되지 않음을 확인.

```
[ ] CatBodyPartBalanceDataSO 파일 존재 및 필드 완성
[ ] CatMoodCurveDataSO 파일 존재 및 필드 완성
[ ] CatScoreWeightSO 파일 존재 및 필드 완성
[ ] GlassesBalanceDataSO 파일 존재 및 필드 완성
[ ] CustomerComplaintDataSO 파일 존재 및 필드 완성
[ ] SculptBalanceDataSO 파일 존재 및 필드 완성
[ ] TargetShapeDataSO 파일 존재 및 필드 완성
[ ] ResultCommentDataSO 파일 존재 및 필드 완성
[ ] 점수 배점(40/25/20/15)이 코드에 직접 하드코딩 안 됨
[ ] mood 점감값이 SO에서 읽힘
[ ] ComfortScore 가중치(0.40/0.30)가 SO에서 읽힘
[ ] SculptCanvas 유사도 가중치(0.45/0.30/0.15/0.25)가 SO에서 읽힘
```

**위험 패턴 검색:**
```bash
grep -rn "\b40f\b\|\b25f\b\|\b20f\b\|\b15f\b\|\b0\.45f\b\|\b0\.30f\b\|\b0\.25f\b\|\b0\.15f\b" \
  Assets/_Game/ --include="*.cs" | grep -v "\.Tests\." | grep -v "// allowed"
```
예외 허용: 테스트 코드 기본값, `Mathf.Clamp(v, 0f, 100f)` 패턴

---

## 3. Scene Flow TQA

**목적:** 씬 전환과 ScoreResult 전달이 정상 구현되었는지 확인.

```
[ ] GameFlowController가 DontDestroyOnLoad로 유지됨
[ ] LoadMiniGame(string id) 구현됨
[ ] OnPlayComplete(ScoreResult result) 구현됨
[ ] Result 씬으로 ScoreResult 정상 전달됨
[ ] OnRetry()가 같은 미니게임을 재시작함
[ ] OnNextGame()이 MiniGameSelect로 이동함
[ ] OnMainMenu()가 MainMenu로 이동함
[ ] 씬 전환 전 SaveDataManager.Save() 호출됨
[ ] 씬 전환 5회 반복 테스트에서 ScoreResult 데이터 유실 없음
```

---

## 4. Result System TQA

**목적:** 결과 화면이 Title/Fact/Judgement/Advice 구조로 정상 출력되는지 확인.

```
[ ] ResultCommentDataSO 구조 구현됨 (commentId, miniGameId, rankCondition, scoreRange,
    triggerTags, titleText, factTemplate, judgementText[], adviceText[], priority, repeatLimit)
[ ] titleText 정상 출력됨
[ ] factTemplate 치환자 정상 동작 (빈 문자열 반환 없음)
[ ] judgementText[] 풀에서 랜덤 선택됨
[ ] adviceText[] 풀에서 랜덤 선택됨
[ ] triggerTags 조건 우선순위 적용됨
[ ] priority 높은 항목이 우선 선택됨
[ ] repeatLimit 적용됨 (동일 문장 N회 이상 연속 방지)
[ ] 결과 문장 빈 문자열 방지 처리 있음
```

**금지 문자열 검사 (결과 화면 출력 텍스트에 포함 금지):**
```
moodValue / ComfortScore / SculptCanvas / outsidePenalty /
Debug / TODO / dummy / test comment / placeholder /
폐활량 / 담배 / 흡연
```

---

## 5. Cat MiniGame TQA

```
[ ] CatPettingGameManager 존재
[ ] PettingInputDetector 존재
[ ] BodyPartColliderManager 존재 (BodyPartEnum: None/Chin/Head/Back/Tail/Belly)
[ ] SpeedEvaluator 존재 (SpeedZone: Stop/TooSlow/Slow/Good/Fast/TooFast)
[ ] DirectionEvaluator 존재
[ ] CatMoodController 존재
[ ] RepeatDecayTracker 존재
[ ] BellyRiskController 존재
[ ] PurrComboSystem 존재
[ ] CatReactionController 존재
[ ] PettingStatTracker 존재
[ ] PettingScoreCalculator 존재
[ ] CatMoodController가 CatMoodCurveDataSO를 참조함
[ ] BellyRiskController가 CatBodyPartBalanceDataSO를 참조함
[ ] moodValue가 0~100으로 clamp됨
[ ] 입력 없음 시 naturalDecayRate 적용됨
[ ] 동일 부위 repeatDecayTime1(6초) 초과 시 effectivenessMultiplier ×0.75 적용됨
[ ] 동일 부위 repeatDecayTime2(10초) 초과 시 effectivenessMultiplier ×0.50 적용됨
[ ] 배 Phase 판정: 0~0.6초=ShortSuccess, 0.6~1.5초=Warning, 1.5~3.0초=Danger, 3.0초↑=Bite
[ ] Bite 발생 시 mood -30, 콤보 초기화, 화면 흔들림
[ ] ScoreResult.statData에 purrTime, biteCount, longestZone 포함
```

---

## 6. Glasses MiniGame TQA

```
[ ] GlassesFittingGameManager 존재
[ ] FaceProfileGenerator 존재 (FaceProfile 구조체 포함)
[ ] NosePadAdjuster 존재 (IDragHandler 구현)
[ ] FrameTiltAdjuster 존재 (IDragHandler 구현)
[ ] ComfortCalculator 존재
[ ] PressureCalculator 존재 (PressureZone: TooLow/Low/Good/High/TooHigh)
[ ] CustomerComplaintSystem 존재
[ ] CustomerReactionController 존재
[ ] FittingStatTracker 존재
[ ] FittingScoreCalculator 존재
[ ] ComfortCalculator가 GlassesBalanceDataSO를 참조함
[ ] CustomerComplaintSystem이 CustomerComplaintDataSO를 참조함
[ ] ComfortScore가 0~100으로 clamp됨
[ ] 대사 갱신 조건 존재 (ComfortScore 5점↑ 변화 시)
[ ] 극과압 횟수가 statData에 기록됨
[ ] ScoreResult.statData에 comfortScore, overpressureCount 포함
[ ] 결과 화면에 "ComfortScore" 문자열이 직접 노출되지 않음 ("착용감 점수"로 표시)
```

---

## 7. Sculpt MiniGame TQA

```
[ ] BreathSculptGameManager 존재
[ ] BreathParameterController 존재 (breathPressure, windDirection, smokeDensity)
[ ] BrushStrokeGenerator 존재 (BrushStroke 구조체 포함)
[ ] SculptCanvas 존재 (float[,] 기반 64×64)
[ ] SimilarityEvaluator 존재
[ ] ShapeFeedbackSystem 존재
[ ] SmokeParticleController 존재 (시각 전용)
[ ] TargetShapeLibrary 존재
[ ] SculptStatTracker 존재
[ ] SculptScoreCalculator 존재
[ ] SculptCanvas가 float[,] 기반으로 구현됨
[ ] ParticleSystem.GetParticles()가 점수 판정의 핵심 데이터로 사용되지 않음
[ ] SimilarityEvaluator가 SculptBalanceDataSO 가중치를 참조함
[ ] 유사도가 0~100으로 clamp됨
[ ] outsidePenalty가 계산됨
[ ] ShapeFeedbackSystem이 힌트 문장 string을 반환함
[ ] ScoreResult.statData에 bestSimilarity, averageSimilarity, outsidePenalty 포함
```

**금지 패턴:**
```
ParticleSystem.GetParticles() — 판정 핵심 데이터로 사용 금지
사용 허용: 시각 디버그, 파티클 수 제한 용도만
```

---

## 8. Debug / Log Removal TQA

```
[ ] DebugViewController는 DEVELOPMENT_BUILD 또는 UNITY_EDITOR에서만 활성
[ ] RELEASE_BUILD 정의 시 DebugViewController 제거 또는 비활성
[ ] F1 DebugToggle은 릴리즈 빌드에서 동작하지 않음
[ ] PlaySessionLogCollector는 릴리즈 빌드에서 비활성
[ ] "테스트 로그 복사" 버튼은 릴리즈 빌드에서 제거됨
[ ] dummy, test, placeholder 문자열이 결과 화면에 노출되지 않음
[ ] Development Build 체크 해제 후 디버그 기능 작동하지 않음 확인
```

---

## 9. WebGL Readiness TQA

```
[ ] WebGL 빌드 성공 (에러 없음)
[ ] WebGL에서 마우스 입력 정상 (클릭, 드래그, 휠)
[ ] WebGL에서 씬 전환 정상
[ ] WebGL에서 결과 화면 정상 출력
[ ] Cursor.lockState 관련 문제 없음
[ ] Application.persistentDataPath 사용이 WebGL에서 적절히 처리됨
[ ] "테스트 로그 복사" 버튼 WebGL에서 클립보드 복사 정상
[ ] 1280×720 해상도 UI 깨짐 없음
[ ] 1920×1080 해상도 UI 깨짐 없음
[ ] 60fps 유지 또는 성능 리스크 항목 기록
[ ] SculptCanvas 브러시 누적 주기(0.15초)에서 프레임 드랍 없음
```

---

## 10. Regression TQA

**목적:** 새 기능 추가 후 기존 루프가 깨지지 않았는지 확인.

```
씬 전환
[ ] MainMenu → MiniGameSelect 정상
[ ] MiniGameSelect → Cat → Result 정상
[ ] MiniGameSelect → Glasses → Result 정상
[ ] MiniGameSelect → Sculpt → Result 정상
[ ] Result → Retry (같은 미니게임) 정상
[ ] Result → NextGame (MiniGameSelect) 정상
[ ] Result → MainMenu 정상

데이터
[ ] 최고 점수 저장 및 유지 정상
[ ] 최고 랭크 저장 및 유지 정상
[ ] 사운드 볼륨 설정 유지 정상
[ ] 화면 흔들림 설정 유지 정상

결과 화면
[ ] 결과 문장 빈 문자열 없음
[ ] 점수 0~100 범위 유지
[ ] 내부 용어 미노출 확인
[ ] 금지 소재 문자열 미포함 확인
```

---

## TQA 보고서 출력 형식

```markdown
# Codex TQA Report — [날짜] [항목 또는 태그]

## 총평
- 판정: Pass / Conditional Pass / Fail
- 가장 큰 기술 리스크:
- 즉시 수정해야 할 항목:
- 릴리즈 전 반드시 확인할 항목:

## 항목별 결과

### 1. Architecture TQA
- 결과: Pass / Fail
- 근거:
- 누락 항목:
- 수정 제안:

### 2. Data Externalization TQA
- 결과:
- 하드코딩 의심 수치 발견:
- 수정 제안:

[... 나머지 항목 동일 형식 ...]

## 발견된 문제 목록

| 심각도 | 위치 | 문제 | 수정 제안 |
|--------|------|------|-----------|
| Critical | | | |
| High | | | |
| Medium | | | |
| Low | | | |

## 자동화 테스트 제안

| 테스트명 | 목적 | 방식 (EditMode/PlayMode) |
|---------|------|--------------------------|

## 최종 판단
- 현재 태그 생성 가능 여부:
- 불가능한 경우 막는 이유:
```
