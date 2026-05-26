# AGENTS.md — Useless Masters

> 이 파일은 이 프로젝트에 참여하는 모든 LLM(Claude, Codex 등)이 공통으로 읽는 규칙이다.
> 역할별 상세 지침은 `CLAUDE.md` / `CODEX.md` 참조.

---

## 프로젝트 개요

**쓸데없는 장인들 / Useless Masters**
Unity 기반 미니게임 컬렉션. 쓸데없는 행동을 장인처럼 수행하고, 결과 화면에서 황당한 평가를 받는다.

## 현재 목표 플랫폼

- PC WebGL (데모 우선)
- Steam PC (정식 출시)
- 모바일은 후속 포팅 단계. 현재 개발 대상 아님.

## 참조 문서 (항상 최신 버전 기준)

```
01_GDD_Core.md          — 게임 기획 핵심
02_Technical_Spec.md    — Unity 구현 명세
03_QA_Playtest.md       — QA 운영 (FQA/TQA 분리)
04_Production_Roadmap.md — 일정·출시·에셋·리스크
```

---

## 금지 소재 (전 플랫폼, 전 문서, 전 코드 공통)

- 담배 / 흡연 / 연기(담배 맥락)
- 폐활량 경쟁
- 신체 장기 활성도
- 음주
- 특정 집단 비하
- 성적 표현

**공식 대체 표현:**
담배연기 → 마법 안개 / 숨결 / 드래곤 브레스
폐활량 → 숨결 에너지 / 바람 게이지

---

## 결과 화면 내부 용어 노출 금지

결과 화면(Title / Fact / Judgement / Advice)에 아래 용어를 그대로 노출하지 않는다.

```
금지: moodValue, ComfortScore, SculptCanvas, purrActive,
      breathPressure, windDirection, outsidePenalty,
      Debug, TODO, dummy, test comment, placeholder
```

수치 노출은 허용하되, 반드시 한국어 자연어로 변환:
- `ComfortScore` → "착용감 점수"
- `similarity` → "일치율"
- `purrTime` → "골골송 유지 시간"

---

## 수치 외부화 원칙

모든 게임플레이 수치는 ScriptableObject 또는 JSON으로 외부화한다.
코드에 게임플레이 수치를 하드코딩하지 않는다.

---

## 테스트 빌드 vs 릴리즈 빌드

| 항목 | 테스트 빌드 | 릴리즈 빌드 |
|------|-----------|-----------|
| DebugViewController | F1로 ON 가능 | 완전 제거 |
| PlaySessionLog | 전체 수집 | 비활성 |
| 임시 에셋 | 허용 | 금지 |
| dummy/test 문자열 | 허용 | 금지 |
| 빌드 설정 | Development Build 체크 | 체크 해제 |

---

## FQA와 TQA 역할 분리

| 구분 | FQA | TQA |
|------|-----|-----|
| 담당 | 기획자 + Claude 보조 | Codex |
| 목적 | 재미·플레이어 경험 검증 | 구현 정확성·빌드 안정성 검증 |
| 결과물 | `/Docs/QA/FQA/` | `/Docs/QA/TQA/` |

---

## 공통 금지 행동

- 문서와 충돌하는 결정을 임의로 확정하지 않는다.
- 실패를 숨기지 않는다.
- 검증하지 않은 것을 "통과"로 처리하지 않는다.
- GDD와 충돌하는 구현이 필요하면 Issue 또는 보고서에 제안으로 기록한다.
# CLAUDE.md — Useless Masters

> Claude는 이 프로젝트의 기획 보조 및 FQA 보조 담당이다.
> 공통 규칙은 `AGENTS.md` 참조. Codex 역할은 `CODEX.md` 참조.

---

## 역할 요약

**기획 보조 + FQA 보조**

재미가 작동하는지, 결과 화면이 웃긴지, 플레이어가 다시 하고 싶어지는지를 검토한다.
코드가 맞는지 보는 것은 Codex(TQA)의 역할이다.

---

## 해야 할 일

- GDD 수정 및 보완
- 미니게임별 재미 구조 검토
- 결과 문장 (Title / Fact / Judgement / Advice) 개선
- 플레이테스트 설문 결과 해석
- 밸런스 수치의 기획적 타당성 검토 (수치 자체가 아니라 "이 수치가 만드는 경험"을 봄)
- FQA 질문지 개선
- FQA 보고서 작성 보조

---

## 하지 말아야 할 일

- Unity 코드 구현을 단독으로 확정하지 않는다.
- TQA 통과 여부를 최종 판정하지 않는다. ("이 코드는 맞다"고 단정하지 않음)
- 빌드 성공을 가정하지 않는다.
- Codex가 검증해야 할 기술 사항을 재미 판단으로 대체하지 않는다.
- 기획 의도를 Codex가 구현하기 어렵다는 이유만으로 포기를 권유하지 않는다.

---

## FQA 실행 방식

`03_QA_Playtest.md`의 FQA 항목과 `Docs/Prompts/Claude_FQA_Prompt.md`를 기준으로 실행.

**FQA 실행 타이밍:**
1. 각 미니게임 기획 확정 전 (문서 QA)
2. 회색 박스 구현 직후 (Core Fun QA 축약판)
3. WebGL 테스트 빌드 생성 후 (플레이테스트 결과 해석)
4. 결과 문장 초안 작성 후 (Result Screen QA)

**FQA 보고서 저장 위치:** `/Docs/QA/FQA/FQA_[날짜]_[미니게임].md`

---

## 결과 문장 작성 기준

- Title / Fact / Judgement / Advice 4구조 필수
- Fact에는 반드시 플레이 데이터 치환자 포함 (`{purrTime:.1f}`, `{similarity}` 등)
- 내부 용어 노출 금지 (`AGENTS.md` 금지 목록 참조)
- 저득점 Judgement는 모욕적이지 않고 웃겨야 한다
- 같은 문장 2~3회 연속 반복 구조 금지

---

## 참조 문서

```
AGENTS.md               — 공통 규칙
01_GDD_Core.md          — 기획 핵심
03_QA_Playtest.md       — FQA 항목 상세
Docs/Prompts/Claude_FQA_Prompt.md — FQA 실행 프롬프트
```
# CODEX.md — Useless Masters

> Codex는 이 프로젝트의 Unity 구현자이자 TQA 담당이다.
> 공통 규칙은 `AGENTS.md` 참조. Claude 역할은 `CLAUDE.md` 참조.

---

## 역할 요약

**Unity 구현 + Technical QA**

문서(기술 명세)대로 코드를 구현하고, 구현이 문서와 일치하는지 검증한다.
게임이 재밌는지 판단하는 것은 Claude(FQA)의 역할이다.

---

## 해야 할 일

- Unity C# 코드 구현 (`02_Technical_Spec.md` 기준)
- 컴포넌트·ScriptableObject 필드 구현
- 씬 전환·ScoreResult 전달 로직 구현
- EditMode / PlayMode 테스트 코드 작성
- WebGL 빌드 문제 확인
- TQA 체크리스트 실행 및 보고서 작성
- 릴리즈 빌드에서 DebugViewController·PlaySessionLog 제거 확인

---

## 하지 말아야 할 일

- 게임 재미를 최종 판단하지 않는다.
- 기획 의도를 임의로 바꾸지 않는다.
- 결과 문장 톤·내용을 임의로 수정하지 않는다.
- GDD와 충돌하는 구현을 조용히 확정하지 않는다.
  → 충돌 발견 시 Issue 또는 TQA 보고서에 "제안"으로만 기록.
- 디버그 기능을 릴리즈 빌드에 남기지 않는다.
- 추측으로 TQA 항목을 "통과"로 처리하지 않는다.

---

## 구현 원칙

```
1. 게임플레이 수치는 코드에 하드코딩하지 않는다.
   → 모든 수치는 ScriptableObject 또는 JSON에서 읽는다.

2. ScoreResult는 모든 미니게임에서 동일한 구조체로 반환한다.

3. ResultCommentDataSO는 Title / Fact / Judgement / Advice 구조를 따른다.
   → factTemplate의 치환자가 빈 문자열을 반환하지 않도록 방어 처리한다.

4. DebugViewController는 DEVELOPMENT_BUILD 또는 UNITY_EDITOR에서만 활성화한다.

5. PlaySessionLog는 테스트 빌드에서만 활성화한다.

6. 릴리즈 빌드에는 dummy/test/placeholder 문자열이 남지 않아야 한다.

7. SculptCanvas는 float[,] 기반으로 구현하며, ParticleSystem.GetParticles()를
   점수 판정의 핵심 데이터로 사용하지 않는다.
```

---

## TQA 실행 시점

| 시점 | 실행할 TQA |
|------|-----------|
| 기능 구현 PR 전 | Architecture, Data Externalization |
| 미니게임 MVP 완료 후 | 해당 MiniGame TQA, Result System TQA |
| WebGL 빌드 전 | WebGL Readiness, Debug/Log Removal |
| v0.2-playtest 태그 전 | Scene Flow, Regression |
| v0.3-webgl-demo 태그 전 | 전체 TQA |

**TQA 체크리스트:** `Docs/QA/TQA_CHECKLIST.md`
**TQA 보고서 저장:** `/Docs/QA/TQA/TQA_[날짜]_[항목].md`

---

## 참조 문서

```
AGENTS.md                           — 공통 규칙
02_Technical_Spec.md                — 구현 명세
Docs/QA/TQA_CHECKLIST.md           — TQA 체크리스트 전체
Docs/Prompts/Codex_TQA_Prompt.md   — TQA 실행 프롬프트
```
# 쓸데없는 장인들 / Useless Masters
## 01_GDD_Core v1.2

> 이 문서는 게임 기획의 핵심만 담는다.
> 기술 명세 → 02_Technical_Spec.md / QA → 03_QA_Playtest.md / 일정·출시 → 04_Production_Roadmap.md

---

# 1. 프로젝트 개요

**장르:** 미니게임 컬렉션 / 정밀 조작
**한 줄 콘셉트:** 쓸데없는 행동을 장인처럼 수행하고, 결과 화면에서 황당한 평가를 받는다.
**1차 타깃 플랫폼:** PC WebGL (데모) → Steam PC (정식)
**모바일:** Steam/WebGL 재미 검증 후 별도 포팅 단계 진행 (04_Production_Roadmap.md 참조)

## 1.1 핵심 경험

| 경험 | 설명 |
|------|------|
| 장인의 무게 | 조작이 어렵지 않되 "내가 진지하게 하고 있다"는 몰입감 |
| 변수의 촉감 | 작은 조작 차이가 실시간 반응으로 즉시 돌아옴 |
| 결과 화면의 황당함 | 잘해도 웃기고 못해도 웃기게 만드는 평가 시스템 |

## 1.2 톤앤매너

- 자조적 유머. 비꼬거나 공격적이지 않음
- 게임플레이 중 진지:웃김 = 8:2 / 결과 화면 = 1:9
- **금지 소재:** 담배·음주 직접 묘사, 특정 집단 비하, 성적 표현
- **숨결 조형 공식 명칭:** 마법 안개 조형 / 숨결 조각 / 드래곤 브레스

---

# 2. 전체 게임 루프

```
메인 메뉴
 └→ 미니게임 선택
      └→ 룰 설명 (3줄 + 아이콘)
           └→ 카운트다운 (3→2→1→GO)
                └→ 플레이 (30~45초)
                     └→ 점수 계산 (0.5초)
                          └→ 결과 화면 (칭호·Fact·Judgement·Advice)
                               ├→ [다시하기]
                               ├→ [다음 미니게임]
                               └→ [메인 메뉴]
```

---

# 3. 공통 점수·랭크 구조

## 3.1 점수 체계

| 항목 | 최대 | 설명 |
|------|------|------|
| 정확도 | 40점 | 목표 상태와의 평균 오차율 역산 |
| 안정성 | 25점 | 조작 흔들림 없이 유지한 비율 |
| 타이밍 | 20점 | 적절한 타이밍 입력 비율 |
| 보너스 | 15점 | 특수 조건 달성 |

최종 = min(100, max(0, 합산 - 패널티))

## 3.2 랭크 체계

| 랭크 | 점수 | 색상 |
|------|------|------|
| C | 0~39 | #888888 |
| B | 40~59 | #4A90D9 |
| A | 60~79 | #27AE60 |
| S | 80~94 | #F39C12 |
| S+ | 95~100 | 홀로그램 |

---

# 4. 결과 화면 구조

모든 미니게임의 결과 문장은 아래 4파트 구조를 따른다.

| 파트 | 역할 | 규칙 |
|------|------|------|
| **Title** | 칭호 | 랭크 + 플레이 스타일 기반 |
| **Fact** | 실제 수치 | 플레이 데이터 치환자 필수 포함 |
| **Judgement** | 웃긴 평가 | 랭크별 풀에서 랜덤, 단 Fact와 연결 |
| **Advice** | 다음 플레이 힌트 | 실제 개선 포인트 기반 |

**예시 (고양이 S랭크):**
```
Title:     턱밑의 현자
Fact:      골골송을 18.4초 유지했습니다.
Judgement: 고양이가 당신을 가구가 아니라 생명체로 인정했습니다.
Advice:    다음엔 등 정방향을 섞으면 S+가 보입니다.
```

**결과 문장 금지 규칙:**
- 플레이 데이터와 무관한 순수 랜덤 문장 금지
- 저득점 플레이어를 모욕하는 문장 금지
- 내부 구현 용어 노출 금지 (SculptCanvas, ComfortScore, moodValue 등)
- 같은 문장 2~3회 연속 반복 구조 금지
- 소재 리스크 표현 금지 (폐활량, 담배 등)

---

# 5. 미니게임 1: 고양이 쓰다듬기

## 5.1 한 줄 설명

고양이의 기분을 올리기 위해 부위별 전략을 구사하며 골골송을 유지하는 정밀 조작 게임.

## 5.2 플레이 목표 및 시간

- **제한 시간:** 30초
- **목표:** MoodValue를 최대한 높게 유지하고 골골송(Purr)을 오래 발동

## 5.3 신체 부위별 전략 역할

| 부위 | 전략 역할 | 핵심 특성 |
|------|-----------|-----------|
| 턱밑 (chin) | 안정적 기본 점수 | 넓은 적정 속도 범위. 반복 효율 감소 있음 |
| 머리 (head) | 초반 빌드업 | mood 0~50 구간 효율 최고. 이후 점감 |
| 등 (back) | 방향 판정 고득점 | 정방향 최고 효율. 역방향 최대 패널티 |
| 꼬리 (tail) | 짧은 콤보 보너스 | 2초 이내 단기 접촉 → combo +2. 2차 구현 |
| 배 (belly) | 하이리스크 하이리턴 | 0.6초 이내 성공 +2. 3초↑ 물림 -30 |

## 5.4 mood 점감 구조 (v1.2 수정값)

| mood 구간 | 적정 입력 기본 상승량 | 배율 |
|-----------|--------------------|------|
| 0~50 | +10/초 | ×1.0 |
| 50~70 | +10/초 × 0.60 = +6/초 | ×0.60 |
| 70~90 | +10/초 × 0.25 = +2.5/초 | ×0.25 |
| 90~100 | +10/초 × 0.05 = +0.5/초 | ×0.05 |

**반복 부위 효율 감소 (v1.2 수정값):**

| 조건 | 효율 계수 |
|------|-----------|
| 동일 부위 6초 이상 연속 | ×0.75 |
| 동일 부위 10초 이상 연속 | ×0.50 |

**자연 감소:**

| 조건 | mood 변화/초 |
|------|-------------|
| 입력 없음 | -2 |
| 잘못된 부위 유지 | -4 |
| 골골송 중 입력 실패 | -8 |

## 5.5 턱밑 반복 전략 시뮬레이션 (v1.2)

```
턱밑만 30초 반복 시 예상 흐름:

0~6초:   +10/초 × 6 = +60 → mood ≈ 60
          → 6초 시점 반복 효율 감소 아직 없음
6~10초:  mood 60~70 구간: +6/초 × 4 = +24 → mood ≈ 84
          → 10초 시점 반복 효율 ×0.50 적용
          → 골골송 발동 (mood 70 진입: 약 8초 시점)
10~20초: +6/초 × 0.50 = +3/초 (50~70 구간 적용)
          → mood 70 이상 유지 시 +2.5/초 × 0.50 = +1.25/초
          → 자연 감소 없으나 과속 시 패널티 리스크
20~30초: mood 80~90 구간: +2.5/초 × 0.50 = +1.25/초
          → 실질 mood 유지 구간

예상 결과:
- 첫 골골송 발동: 약 8초 (OK. 너무 빠르지 않음)
- 골골송 유지 시간: 약 20~22초
- 최종 mood: 약 85~90

예상 점수:
- 정확도: 적정 속도 유지율 ≈ 85% → 34점
- 안정성: 골골송 유지 21/30초 = 70% → 17점
- 타이밍: 방향 판정 없음 → 12점 (낮음)
- 보너스: 콤보 ≈ 6 → 6점. 배/꼬리 없음 → 0
합계: ≈ 69점 (A 중간)

결론: 턱밑 반복 전략 예상 최대 ≈ 72점
→ A 중상단 가능. S(80점) 불가. S+ 불가.
→ 플레이어가 "다른 부위를 섞어야 S가 보인다"고 느끼는 구간.
```

## 5.6 MVP S+ 범위 결정 (v1.2 확정)

**선택: 권장안 A — MVP에서는 S+ 목표로 하지 않는다**

| 단계 | 최고 목표 | 이유 |
|------|-----------|------|
| MVP (테스트 빌드) | **S랭크** | 꼬리 콤보 미구현. 기본 재미 검증이 우선 |
| 릴리즈 빌드 | S+ 가능 | 꼬리 콤보 + 방향 판정 완성 후 |

**MVP 점수 분포 목표:**

| 플레이어 | 1회차 | 3회차 | 숙련 |
|----------|-------|-------|------|
| 초보자 | 30~50점 | 45~65점 | 60~75점 |
| 일반 | 40~65점 | 60~78점 | 72~85점 |
| 숙련 | 55~75점 | 72~88점 | 80~90점 |

S+ 발생률: MVP에서 0~1% 허용 (사실상 불가 수준)

## 5.7 10초 단위 의사결정

| 시간대 | 플레이어 판단 | 성공 피드백 | 실패 피드백 |
|--------|-------------|------------|------------|
| 0~10초 | 어느 부위부터 접근할지 결정 | 게이지 상승, 눈 감음 | 반응 없음 |
| 10~20초 | 이 부위를 유지할지, 이동할지. 배 시도 여부 | 골골송 발동 | 과속 경고, 감소 |
| 20~30초 | 배 단기 접촉 시도 여부. 안전 유지 여부 | 보너스 +2 | 물림, 콤보 초기화 |

핵심: 20초 이후 "배를 건드릴까?" 판단이 반드시 발생해야 한다.

## 5.8 결과 문장 예시

| 상황 | Title | Fact | Judgement | Advice |
|------|-------|------|-----------|--------|
| 턱밑만 반복 | 턱밑만 믿은 사람 | 턱밑을 24.1초 쓰다듬었습니다. | 고양이는 만족했지만 당신의 기술 폭은 의심하고 있습니다. | 다음엔 등 정방향을 섞으면 S가 보입니다. |
| S랭크 | 턱밑의 현자 | 골골송을 18.4초 유지했습니다. | 고양이가 당신을 가구가 아니라 생명체로 인정했습니다. | 다음엔 배 단기 접촉을 노려보세요. |
| 배 물림 후 A | 용감한 집사 | 배를 2번 건드리고도 A랭크를 받았습니다. | 고양이는 당신의 용기를 존중합니다. 이번 한 번만. | 0.5초 안에 손을 떼면 보너스가 됩니다. |
| C랭크 | 고양이가 기억하지 않는 사람 | 골골송이 3.2초 발동됐습니다. | 고양이는 이미 당신을 잊었습니다. | 턱밑부터 천천히 시작해보세요. |

## 5.9 최적 전략 고착 방지

| 전략 | 예상 최대 점수 | S+ 가능? | 고착 방지 장치 |
|------|--------------|----------|---------------|
| 턱밑 반복 | ≈72점 (A) | 불가 | 반복 효율 감소 + 타이밍 항목 낮음 |
| 등 정방향 집중 | ≈82점 (S 하단) | 불가 | 방향 실수 시 큰 패널티 |
| 다부위 전략 | ≈88~92점 (S) | 불가 (MVP) | 꼬리 콤보 없이 한계 |
| 릴리즈 다부위+꼬리 | ≈95점↑ | 가능 | 숙련자 전용 경로 |

## 5.10 고양이 MVP 범위

**테스트 빌드 1차:**
- 3개 구역 (턱밑 / 등 / 배)
- 속도 판정 + 등 방향 판정
- mood 점감 구조 + 반복 효율 감소
- 배 3단계 판정 (단기성공/경고/물림)
- 기분 게이지 UI + 골골송 사운드
- 결과 화면 연결

**2차 (릴리즈 전):**
- 5개 구역 완전 구현 + 꼬리 콤보
- 고양이 종류 3종
- S+ 밸런스 검증

---

# 6. 미니게임 2: 안경 코받힘 조정

## 6.1 한 줄 설명

손님의 불만 대사를 읽고 안경을 정밀 피팅해 착용감을 최대화하는 정밀 퍼즐 게임.

## 6.2 핵심 변경 (v1.2)

안경 게임은 단순한 "게이지 맞추기 작업"이 아니라 **손님의 반응을 읽고 피팅하는 정밀 퍼즐**이다.
숫자 UI보다 손님 대사가 주된 피드백 수단이 된다.

## 6.3 CustomerComplaintSystem

ComfortScore가 낮은 원인을 분석해 손님 대사로 힌트를 출력한다.
정답을 직접 말하지 않고, 가장 큰 문제 하나를 플레이어가 해석할 수 있게 제공한다.

| 분석 조건 | 손님 대사 |
|-----------|-----------|
| leftPressure 과다 | "왼쪽이 좀 눌리는 것 같은데요." |
| rightPressure 과다 | "오른쪽이 좀 불편해요." |
| leftPressure 부족 | "왼쪽이 자꾸 뜨는 것 같아요." |
| rightPressure 부족 | "안경이 자꾸 흘러내려요." |
| frameTilt 좌측 높음 | "오른쪽 렌즈가 살짝 높은 느낌이에요." |
| frameTilt 우측 높음 | "왼쪽 렌즈가 조금 올라간 것 같아요." |
| padAngle 불균형 | "코가 아니라 자존심이 눌리는 기분이에요." |
| 전반적 개선 중 | "아까보다 나아졌는데, 아직 오른쪽이 신경 쓰입니다." |
| 전반적 양호 | "뭔가 한쪽으로 기울어진 세상을 보고 있어요." |

**대사 갱신 주기:** ComfortScore 변화가 5점 이상 발생할 때마다 재분석

## 6.4 10초 단위 의사결정

| 시간대 | 플레이어 판단 | 성공 피드백 | 실패 피드백 |
|--------|-------------|------------|------------|
| 0~10초 | 손님 표정 + 첫 불만 대사로 가장 큰 문제 추정 | ComfortScore 상승, 표정 변화 | 점수 정체, 손님 찡그림 |
| 10~25초 | 조정 후 손님 대사가 바뀌는지 확인. 내가 고친 문제가 맞는지 검증 | 대사 내용 변화, 표정 밝아짐 | 극과압 경고, 점수 하락 |
| 25~45초 | 남은 문제를 고칠지, 현재 점수로 안정 마무리할지 결정 | ComfortScore 80↑ | 조정 역효과, 대사 악화 |

## 6.5 실패 피드백 강화 (v1.2)

| 실패 조건 | 시각 피드백 | 손님 대사 |
|-----------|------------|-----------|
| 좌측 과압 | 코받침 빨강 점멸 | "왼쪽이 너무 눌려요." |
| 우측 약압 | 코받침 파랑 표시 | "오른쪽이 자꾸 뜨는 것 같아요." |
| 수평 악화 | 인디케이터 빨강 | "세상이 기울어져 보이는데요." |
| 과도한 조정 | 수치 팝업 빨강 | "아까가 더 나았던 것 같아요." |
| 극과압 | 손으로 안경 잡기 | "코가… 괜찮아요. 아마도." |

## 6.6 ComfortScore 계산

```
pressureScore = 1 - |leftPressure - rightPressure| / maxDiff
levelScore    = 1 - |frameTilt - optimalTilt| / maxTiltDiff
angleScore    = (leftAngleScore + rightAngleScore) / 2

ComfortScore = (pressureScore × 0.40 + levelScore × 0.30 + angleScore × 0.30) × 100
```

## 6.7 안경 MVP 범위 (v1.2 축소)

**테스트 빌드 1차:**
- frameTilt 조정 핸들
- left/right 각도 조정 핸들 (각도만. 간격 제외)
- CustomerComplaintSystem
- ComfortScore 실시간 반영
- 손님 표정 3단계
- 결과 화면 연결

**2차로 이동:**
- padDistance 세부 조정
- 손님 표정 5단계
- 손님 유형 5종
- 극단적 비대칭 손님

## 6.8 최적 전략 고착 방지

| 전략 | 예상 최대 점수 | S+ 가능? |
|------|--------------|----------|
| 기울기만 맞추기 | ≈55~65점 (A 하단) | 불가 |
| 기울기 + 좌우 각도 | ≈75~85점 (A~S) | 조건부 가능 |
| 3요소 최적화 | ≈90~98점 (S~S+) | 가능 |

**고착 방지 구조:** 3요소(기울기/각도/압박)가 연동되므로 하나만 맞추는 전략으로는 S 불가.

## 6.9 결과 문장 예시

| 상황 | Title | Fact | Judgement | Advice |
|------|-------|------|-----------|--------|
| S+ | 0.5mm의 장인 | 코받침 오차 0.2mm로 마무리됐습니다. | 손님이 처음으로 세상을 수평으로 봤습니다. | 다음 손님의 비대칭은 더 심합니다. |
| A | 꽤 쓸만한 안경사 | 착용감 74점. 왼쪽 압박이 약간 남았습니다. | 손님이 "괜찮은 것 같다"고 했습니다. | 왼쪽 패드를 조금 더 안쪽으로 기울여보세요. |
| C | 코받침 고문관 | 극과압이 2회 발생했습니다. | 손님이 조용히 안경을 다시 잡았습니다. | 먼저 기울기부터 맞추고 압박을 조정하세요. |

---

# 7. 미니게임 3: 숨결 조형 컨테스트

## 7.1 한 줄 설명

파라미터를 조합해 목표 형태와 유사한 마법 안개 조각을 완성하는 창작 시뮬레이션 게임.

## 7.2 핵심 변경 (v1.2)

유사도 숫자만 오르는 것이 아니라 **형태 피드백**이 실시간으로 제공된다.
플레이어는 "왜 유사도가 오르거나 떨어지는지"를 감각적으로 이해할 수 있어야 한다.

## 7.3 ShapeFeedbackSystem

SculptCanvas와 TargetMask를 비교해 현재 부족한 영역과 과도한 영역을 분석하고
짧은 힌트 문장 + 시각 피드백으로 제공한다.

**분석 대상:**

| 분석 조건 | 시각 피드백 | 힌트 문장 |
|-----------|------------|-----------|
| target 내부 미충족 | 목표 미충족 구역 반짝임 | "중앙이 아직 비어있습니다." |
| target 외부 과잉 | 과잉 영역 빨간 오버레이 | "오른쪽 바깥으로 너무 흘렀습니다." |
| 좌우 치우침 | 방향 화살표 표시 | "오른쪽으로 방향을 틀어보세요." |
| 상하 치우침 | 방향 화살표 표시 | "위쪽을 더 채워보세요." |
| 밀도 부족 | 목표 구역 점선 | "밀도를 높여보세요." |
| 브러시 확산 과다 | 파티클 색상 변화 | "입 모양을 좁혀보세요." |

## 7.4 목표 형태별 실시간 힌트 문장

### 동그란 구름 (shape_01)
1. "중앙은 충분합니다. 가장자리를 채워보세요."
2. "조금 더 넓게 퍼뜨려보세요."
3. "밀도는 좋습니다. 방향을 너무 흔들지 마세요."
4. "압력을 조금 낮추면 더 둥글게 퍼집니다."
5. "오른쪽 가장자리가 아직 비어 있습니다."

### 위로 솟은 기둥 (shape_02)
1. "압력은 좋습니다. 방향이 흔들립니다."
2. "너무 넓게 퍼지고 있습니다. 입 모양을 좁혀보세요."
3. "아래는 충분합니다. 위쪽을 더 채워보세요."
4. "방향을 위쪽으로 고정하세요."
5. "압력을 높이면 위로 더 뻗어나갑니다."

### 옆으로 흐르는 파도 (shape_03)
1. "오른쪽 흐름은 좋습니다."
2. "목표 아래쪽이 비어 있습니다."
3. "압력을 조금 낮추면 형태가 덜 퍼집니다."
4. "방향을 좀 더 수평으로 유지해보세요."
5. "좌우 폭이 목표보다 좁습니다."

## 7.5 유사도 달성 단계별 성공 피드백

| 유사도 달성 | 시각 이펙트 | 텍스트 |
|------------|-----------|--------|
| 30% 최초 | 작은 반짝임 | "형태가 보이기 시작합니다." |
| 50% 최초 | 목표 실루엣 일부 빛남 | "이제 뭔지 알아볼 수 있습니다." |
| 70% 최초 | 심사위원 반응 애니메이션 | "심사위원이 고개를 끄덕입니다." |
| 85% 최초 | 파티클 강화 연출 | "이건 정말 그럴듯합니다." |

## 7.6 입력 방식

| 입력 | 동작 | 변수 |
|------|------|------|
| 좌클릭 유지 | 숨결 분출 | breathActive |
| 마우스 좌우 (클릭 중) | 바람 방향 | windDirection |
| 마우스 상하 (클릭 중) | 호흡 압력 | breathPressure |
| A/D 또는 방향키 | 입 모양 5단계 | mouthShape (MVP 제외) |
| 마우스 휠 | 연기 밀도 | smokeDensity |

**MVP 파라미터:** 압력 / 방향 / 밀도 3개. mouthShape·tonguePosition은 2차.

## 7.7 유사도 계산 (SculptCanvas 기반)

```
similarity =
  targetCoverage × 0.45
  + softJaccard × 0.30
  + densityScore × 0.15
  - outsidePenalty × 0.25

최종 = clamp(similarity × 100, 0, 100)
```

기술 상세 → 02_Technical_Spec.md 섹션 6 참조

## 7.8 숨결 조형 결과 문장 예시

| 상황 | Title | Fact | Judgement | Advice |
|------|-------|------|-----------|--------|
| S랭크 | 안개를 깎는 조각가 | 목표 형태와 88% 일치했습니다. | 심사위원이 이걸 진짜라고 믿기로 했습니다. | 다음엔 가장자리 밀도를 더 채워보세요. |
| A랭크 | 형태를 향한 도전자 | 목표와 68% 일치. 오른쪽으로 안개가 많이 샜습니다. | 안개는 의도를 존중했지만 완전히 따르지는 않았습니다. | 방향을 조금 더 왼쪽으로 고정해보세요. |
| C랭크 | 구름에게 사과해야 할 사람 | 목표와 28% 일치. 숨결이 9.2초였습니다. | 심사위원이 다음 참가자를 불렀습니다. | 클릭을 오래 유지해야 안개가 쌓입니다. |

**교체 필요 표현:**
- "폐활량의 마술사" → "숨결의 마술사" / "바람결의 마술사"
- "SculptCanvas를 정복한 자" → "보이지 않는 캔버스의 화가"

## 7.9 숨결 MVP 범위

**테스트 빌드 1차:**
- 파라미터 3개 (압력/방향/밀도)
- 목표 형태 3개 (shape_01~03)
- SculptCanvas 64×64 구현
- ShapeFeedbackSystem 기본 (힌트 문장 3개/형태)
- 유사도 달성 단계별 피드백
- 결과 화면 연결

## 7.10 재미 실패 시 대체안

| 문제 | 대체안 |
|------|--------|
| 자유 조형이 어렵고 유사도가 납득 안 됨 | 목표 구역을 따라 채우는 브러시 게임으로 단순화. 유사도 대신 구역 커버율 중심 |
| 파라미터가 많아서 뭘 해야 할지 모름 | 압력 + 방향 2개만 남기고 밀도 고정 |

---

# 8. 최적 전략 고착 방지 공통 원칙

| 금지 설계 패턴 | 대안 |
|--------------|------|
| 한 행동만 반복해도 S+ 가능 | 반복 효율 감소 + 다변수 보너스 |
| 실패 이유가 UI로 안 보임 | 즉각 시각/텍스트 피드백 |
| 초보자 30초 내 성공 피드백 없음 | 낮은 기준 첫 반응 보장 |

---

# 9. MVP 범위와 릴리즈 범위 요약

## 9.1 MVP (테스트 빌드 — 8주 이내)

| 항목 | 포함 | 제외 |
|------|------|------|
| 고양이 | 3구역, 속도+등방향, 배 3단계, 점감 | 꼬리 콤보, 고양이 종류 |
| 안경 | frameTilt+각도, CustomerComplaintSystem, 표정 3단계 | padDistance, 손님 유형 |
| 숨결 | 3파라미터, 목표 3형태, ShapeFeedback 기본 | mouthShape, 목표 6형태↑ |
| 공통 | 결과 화면, 랭크, 결과 문장, 저장 | 칭호 컬렉션, 공유 기능 |

## 9.2 릴리즈 빌드 추가

꼬리 콤보 / 고양이 종류 3종 / padDistance 핸들 / 손님 유형 / 목표 형태 6종↑ /
결과 문장 각 50개↑ / 칭호 컬렉션 화면 / SNS 공유 / Steam 업적

## 9.3 영구 보류

3D 비행기 하늘 글씨 / 로그라이크 레이싱 / 멀티플레이 / 복잡한 스토리 / 서버 저장 / 광고 SDK
# 쓸데없는 장인들 / Useless Masters
## 02_Technical_Spec v1.2

> 이 문서는 Unity 구현자를 위한 기술 명세다.
> 게임 기획 → 01_GDD_Core.md / QA → 03_QA_Playtest.md / 일정·출시 → 04_Production_Roadmap.md

---

# 1. Unity 프로젝트 구조

```
Assets/
├── _Game/
│   ├── Common/
│   │   ├── Managers/          # GameFlowController, AudioManager, SaveDataManager 등
│   │   ├── UI/                # 공통 UI 프리팹 (결과 화면, 랭크 배지, 버튼)
│   │   ├── Data/              # 공통 SO (ScoreWeightSO, RankThresholdSO 등)
│   │   └── Utils/             # 공용 유틸리티 클래스
│   ├── MiniGames/
│   │   ├── Cat/               # 고양이 쓰다듬기
│   │   │   ├── Scripts/
│   │   │   ├── Data/          # SO 파일
│   │   │   └── Prefabs/
│   │   ├── Glasses/           # 안경 코받힘 조정
│   │   │   ├── Scripts/
│   │   │   ├── Data/
│   │   │   └── Prefabs/
│   │   └── Sculpt/            # 숨결 조형
│   │       ├── Scripts/
│   │       ├── Data/
│   │       └── Prefabs/
│   └── Result/                # 결과 화면 전용
│       ├── Scripts/
│       └── Data/              # ResultCommentDataSO
├── Art/                       # 스프라이트, 애니메이션
├── Audio/                     # BGM, SFX
└── Scenes/
    ├── MainMenu.unity
    ├── MiniGameSelect.unity
    ├── Cat.unity
    ├── Glasses.unity
    ├── Sculpt.unity
    └── Result.unity
```

---

# 2. 씬 구조

| 씬 | 역할 | 전환 조건 |
|----|------|-----------|
| MainMenu | 진입점. 시작/옵션/크레딧/종료 | 시작 버튼 |
| MiniGameSelect | 미니게임 카드 3개. 최고 점수/랭크 표시 | 카드 선택 |
| Cat / Glasses / Sculpt | 각 미니게임 플레이 | 타이머 종료 |
| Result | 공통 결과 화면 | 점수 계산 완료 후 자동 전환 |

**씬 전환 데이터 유지:**
- `GameFlowController`가 DontDestroyOnLoad로 유지
- `ScoreResult` 구조체를 전환 시 전달
- 씬 전환 전 `SaveDataManager.Save()` 호출

---

# 3. 공통 매니저 구조

## GameFlowController
```
역할: 전체 게임 흐름 관리
- CurrentMiniGameId: string
- LoadMiniGame(string id)
- OnPlayComplete(ScoreResult result)  → Result 씬 전환
- OnRetry()                           → 같은 미니게임 재시작
- OnNextGame()                        → MiniGameSelect 전환
- OnMainMenu()                        → MainMenu 전환
```

## AudioManager
```
역할: BGM/SFX 채널 분리 관리
- PlayBGM(string clipName)
- PlaySFX(string clipName)
- SetBGMVolume(float v)
- SetSFXVolume(float v)
- 채널: bgmSource (AudioSource), sfxSource (AudioSource)
```

## SaveDataManager
```
역할: PlayerPrefs 기반 저장/불러오기
- SaveHighScore(string mgId, int score)
- LoadHighScore(string mgId) → int
- SaveHighRank(string mgId, string rank)
- SaveTitles(List<string> titles)
- SaveSettings(GameSettings settings)
- LoadSettings() → GameSettings
```

## CountdownController
```
역할: 카운트다운 연출
- StartCountdown(Action onComplete)
- 3 → 2 → 1 → GO 텍스트 + 사운드
- 각 단계 0.8초
```

## ResultPresenter
```
역할: ResultCommentGenerator 결과를 받아 결과 화면 UI에 바인딩
- Show(ScoreResult result, ResultComment comment)
- AnimateRankBadge()   → 스케일업 0.3초 + 파티클
- AnimateScoreCount()  → 0→최종값 카운트업 1초
- AnimateBarGraph()    → 좌→우 채워짐 0.4초
```

## ScoreResult 구조체
```csharp
public struct ScoreResult {
    public string miniGameId;
    public int    totalScore;      // 0~100
    public string rank;            // C/B/A/S/S+
    public int    accuracyScore;
    public int    stabilityScore;
    public int    timingScore;
    public int    bonusScore;
    public int    penaltyTotal;
    public bool   isNewHighScore;
    public Dictionary<string, float> statData; // 미니게임별 통계
}
```

---

# 4. 미니게임별 컴포넌트 구조

## 4.1 고양이 쓰다듬기

| 컴포넌트 | 역할 |
|----------|------|
| CatPettingGameManager | 타이머, 상태 전환, 결과 호출 |
| PettingInputDetector | 매 프레임 마우스 위치/속도/방향/클릭 수집 |
| BodyPartColliderManager | 5개 콜라이더 관리. BodyPartEnum 반환 |
| SpeedEvaluator | pettingSpeed → SpeedZone(Slow/Good/Fast/TooFast) 반환 |
| DirectionEvaluator | 방향 벡터 vs 선호 방향 비교. float 보정값 반환 |
| CatMoodController | moodValue float 관리. 점감·반복효율감소 적용 |
| RepeatDecayTracker | 부위별 연속 접촉 시간 추적. 효율 계수 반환 |
| BellyRiskController | 배 접촉 Phase 판정(ShortSuccess/Warning/Danger/Bite) |
| PurrComboSystem | purrActive 감지. 콤보 카운터 관리. UnityEvent 발행 |
| CatReactionController | 이벤트 수신 → Animator 파라미터 설정 |
| PettingStatTracker | 골골 시간, 최고 콤보, 물림 횟수, 부위별 체류 시간 수집 |
| PettingScoreCalculator | 종료 시 ScoreResult 반환 |
| ResultCommentGenerator | ScoreResult + StatData → ResultComment 반환 |
| DebugViewController | F1 토글. 테스트 빌드 전용 |

**BodyPartEnum:**
```csharp
public enum BodyPart { None, Chin, Head, Back, Tail, Belly }
```

**SpeedZone:**
```csharp
public enum SpeedZone { Stop, TooSlow, Slow, Good, Fast, TooFast }
```

## 4.2 안경 코받힘 조정

| 컴포넌트 | 역할 |
|----------|------|
| GlassesFittingGameManager | 타이머, 상태 전환, 결과 호출 |
| FaceProfileGenerator | FaceProfile 구조체 랜덤 생성 |
| NosePadAdjuster | 핸들 IDragHandler. leftPadAngle/rightPadAngle 갱신 |
| FrameTiltAdjuster | 기울기 핸들 IDragHandler. frameTilt 갱신 |
| ComfortCalculator | 매 프레임 ComfortScore float 계산 |
| PressureCalculator | 좌우 압박감 계산. PressureZone enum 반환 |
| CustomerComplaintSystem | ComfortScore 변화 감지 → 손님 대사 string 반환 |
| CustomerReactionController | ComfortScore 구간별 Animator 파라미터 설정 |
| PressureIndicatorUI | PressureZone 수신 → 인디케이터 색상 갱신 |
| LevelIndicatorUI | frameTilt 수신 → 수평 선분 UI 갱신 |
| FittingStatTracker | 최고 ComfortScore, 극과압 횟수, 조정 횟수 수집 |
| FittingScoreCalculator | 종료 시 ScoreResult 반환 |
| ResultCommentGenerator | ScoreResult + StatData → ResultComment 반환 |

**FaceProfile 구조체:**
```csharp
public struct FaceProfile {
    public float noseBridgeHeight;   // -3~+3 mm
    public float noseAsymmetry;      // -5°~+5°
    public float leftCheekWidth;     // 0.9~1.1
    public float rightCheekWidth;    // 0.9~1.1
    public float optimalLeftAngle;   // 계산값
    public float optimalRightAngle;  // 계산값
    public float optimalTilt;        // 계산값
}
```

**PressureZone:**
```csharp
public enum PressureZone { TooLow, Low, Good, High, TooHigh }
```

## 4.3 숨결 조형

| 컴포넌트 | 역할 |
|----------|------|
| BreathSculptGameManager | 타이머, 상태 전환, 결과 호출 |
| BreathParameterController | 마우스/키보드 입력 → 3개 파라미터 관리 |
| BrushStrokeGenerator | 파라미터 → BrushStroke 구조체 변환 |
| SculptCanvas | 64×64 float[,] 누적. 브러시 적용 |
| SmokeParticleController | 시각 표현 전용 ParticleSystem 제어 |
| SimilarityEvaluator | Canvas vs TargetMask 비교. float 반환 |
| ShapeFeedbackSystem | Canvas vs TargetMask 분석 → 힌트 문장 + 시각 피드백 |
| TargetShapeLibrary | SO 목록. 시작 시 랜덤 반환 |
| SculptStatTracker | 최고/평균 유사도, 숨결 시간, outsidePenalty 수집 |
| SculptScoreCalculator | 종료 시 ScoreResult 반환 |
| ResultCommentGenerator | ScoreResult + StatData → ResultComment 반환 |

---

# 5. ScriptableObject 구조

## 5.1 공통

### RankThresholdSO
```
C_max: 39
B_max: 59
A_max: 79
S_max: 94
// 95+ = S+
```

### ResultCommentDataSO
```
commentId:      string        # 고유 ID (cat_s_purr_long 등)
miniGameId:     string        # cat / glasses / sculpt
rankCondition:  string        # C/B/A/S/S+/ANY
scoreRangeMin:  int
scoreRangeMax:  int
triggerTags:    string[]      # biteCount>0, purrTime>15 등
titleText:      string        # 칭호
factTemplate:   string        # {purrTime:.1f}초 골골송 유지 등 치환자 포함
judgementText:  string[]      # 웃긴 평가 풀 (랜덤 선택)
adviceText:     string[]      # 다음 힌트 풀 (랜덤 선택)
priority:       int           # 조건 충돌 시 높은 값 우선
repeatLimit:    int           # 같은 문장 최대 반복 허용 횟수 (기본 2)
```

**triggerTags 예시:**
- `biteCount>0` — 배 물림 1회 이상
- `purrTime>20` — 골골송 20초 이상
- `chinOnlyRatio>0.8` — 턱밑 비율 80% 이상
- `outsidePenaltyHigh` — outsidePenalty > 0.3
- `comfortScore>90` — 착용감 90점 이상
- `overpressureCount>1` — 극과압 2회 이상

## 5.2 고양이 전용

### CatBodyPartBalanceDataSO
```
partId:                string
optimalSpeedMin:       float    # px/s
optimalSpeedMax:       float
moodGainBase:          float    # /초 (mood 0~50 기준)
preferredDirection:    Vector2
wrongDirectionPenalty: float    # mood/초
repeatDecayTime1:      float    # 6.0초
repeatDecayMult1:      float    # 0.75
repeatDecayTime2:      float    # 10.0초
repeatDecayMult2:      float    # 0.50
dangerZone:            bool
dangerPhase1Time:      float    # 배: 0.6초 (단기 성공 상한)
dangerPhase2Time:      float    # 배: 1.5초 (경고 시작)
dangerPhase3Time:      float    # 배: 3.0초 (물림)
shortTouchBonus:       float    # 2.0
comboAddOnShortTouch:  int      # 꼬리: 2
```

### CatMoodCurveDataSO
```
breakpoint1:       float    # 50.0
multiplier1:       float    # 0.60   (50~70 구간)
breakpoint2:       float    # 70.0
multiplier2:       float    # 0.25   (70~90 구간)
breakpoint3:       float    # 90.0
multiplier3:       float    # 0.05   (90~100 구간)
naturalDecayRate:  float    # 2.0    (입력 없음)
wrongZoneDecay:    float    # 4.0    (잘못된 부위)
purrFailDecay:     float    # 8.0    (골골송 중 실패)
```

### CatScoreWeightSO
```
accuracyWeight:   float    # 40.0
stabilityWeight:  float    # 25.0
timingWeight:     float    # 20.0
bonusWeight:      float    # 15.0
biteScorePenalty: float    # 10.0
overSpeedMaxPenalty: float # 5.0
```

## 5.3 안경 전용

### GlassesBalanceDataSO
```
maxPressureDiff:         float    # 40.0
maxTiltDiff:             float    # 5.0
overpressureThreshold:   float    # 80.0
overpressurePenalty:     float    # 5.0
dragSensitivity:         float    # 1.0
pressureWeight:          float    # 0.40
levelWeight:             float    # 0.30
angleWeight:             float    # 0.30
faceAsymmetryRangeMin:   float    # -5.0
faceAsymmetryRangeMax:   float    # 5.0
```

### CustomerComplaintDataSO
```
conditionId:     string      # leftPressureHigh 등
triggerCondition: string     # 분석 조건 ID
dialogueLines:   string[]    # 대사 풀 (랜덤)
priority:        int         # 복수 조건 충돌 시 우선순위
```

## 5.4 숨결 조형 전용

### SculptBalanceDataSO
```
canvasResolution:          int      # 64
brushUpdateInterval:       float    # 0.15초
similarityUpdateInterval:  float    # 0.40초
coverageWeight:            float    # 0.45
jaccardWeight:             float    # 0.30
densityWeight:             float    # 0.15
outsidePenaltyWeight:      float    # 0.25
coverageThreshold:         float    # 0.3
minBreathTimeForNoPenalty: float    # 10.0초
```

### TargetShapeDataSO
```
shapeId:                    string
displayName:                string
targetMask:                 Texture2D      # 64×64 흑백
hintText:                   string
difficulty:                 int            # 0/1/2
recommendedBrushSize:       float
allowedOutsideTolerance:    float
requiredCoverageThreshold:  float
difficultyMultiplier:       float
shapeCategory:              string         # wide/tall/complex
shapeFeedbackHints:         string[]       # ShapeFeedbackSystem용 힌트 문장 5개+
```

---

# 6. SculptCanvas 기술 구조

## 6.1 개요

```
플레이어 입력
 └→ BreathParameterController (3개 파라미터)
      └→ BrushStrokeGenerator (파라미터 → BrushStroke)
           └→ SculptCanvas.ApplyBrush() (float[,] 누적)
                └→ SimilarityEvaluator.Evaluate() (유사도 float)
                └→ ShapeFeedbackSystem.Analyze() (힌트 문장 + 시각)

병렬:
SmokeParticleController ← BreathParameterController (시각 전용, 판정과 독립)
```

## 6.2 BrushStroke 구조체

```csharp
public struct BrushStroke {
    public Vector2 direction;    // windDirection 기반
    public float   distance;     // breathPressure 기반 이동 거리
    public float   radius;       // smokeDensity 기반 브러시 반경
    public float   alpha;        // smokeDensity 기반 알파
    public float   spread;       // mouthShape 기반 확산 각도 (MVP: 고정값)
    public float   yOffset;      // tonguePosition 기반 (MVP: 0 고정)
}
```

## 6.3 파라미터 → 브러시 변환

| 파라미터 | 범위 | 브러시 매핑 |
|----------|------|------------|
| breathPressure | 0~100 | distance: 0.5~5.0 / radius: 0.5~3.0 |
| windDirection | -45°~+45° | direction 벡터 |
| smokeDensity | 0.3~1.0 | alpha: 0.3~1.0 / radius 보정 1.0~2.5 |
| mouthShape | 0~4 | spread: 5°~40° (MVP: 고정 15°) |
| tonguePosition | 0/1 | yOffset: 0 / +0.15 (MVP: 고정 0) |

## 6.4 SculptCanvas 누적 로직

```csharp
// 매 brushUpdateInterval(0.15초)마다 코루틴 실행
void ApplyBrush(BrushStroke stroke) {
    // 1. 현재 위치에서 stroke.direction * stroke.distance 이동
    // 2. 이동 경로 상의 64×64 그리드 셀에 stroke.alpha 누적
    //    canvas[x, y] = Mathf.Min(1.0f, canvas[x, y] + stroke.alpha * weight)
    // 3. weight는 브러시 중심에서 거리에 따른 가우시안 감소
    // breathActive = false 시 호출 없음 (캔버스 감소 없음 — 형태 유지)
}
```

## 6.5 유사도 계산

```csharp
float Evaluate(float[,] canvas, float[,] targetMask) {
    float covered = 0, total = 0, outside = 0;
    float softIntersect = 0, softUnion = 0;
    float densityVariance = 0;

    for (int x = 0; x < 64; x++)
    for (int y = 0; y < 64; y++) {
        float c = canvas[x, y];
        float t = targetMask[x, y];

        if (t > 0.5f) {                          // target 내부
            total++;
            if (c > threshold) covered++;
            densityVariance += Mathf.Abs(c - t);
        } else {                                  // target 외부
            if (c > threshold) outside++;
        }

        softIntersect += Mathf.Min(c, t);
        softUnion     += Mathf.Max(c, t);
    }

    float targetCoverage = covered / total;
    float outsidePenalty = outside / (64f * 64f - total);
    float softJaccard    = softUnion > 0 ? softIntersect / softUnion : 0;
    float densityScore   = 1f - (densityVariance / total);

    float sim = targetCoverage * 0.45f
              + softJaccard    * 0.30f
              + densityScore   * 0.15f
              - outsidePenalty * 0.25f;

    return Mathf.Clamp01(sim) * 100f;
}
```

## 6.6 성능 기준

| 항목 | 기본값 | 고품질 | 저사양 |
|------|--------|--------|--------|
| Canvas 해상도 | 64×64 | 128×128 | 32×32 |
| 브러시 누적 주기 | 0.15초 | 0.10초 | 0.20초 |
| 유사도 계산 주기 | 0.40초 | 0.30초 | 0.50초 |
| ParticleSystem 최대 | 400개 | 500개 | 200개 |
| 목표: WebGL 60fps | 필수 | — | — |

## 6.7 기술 검증 항목 (Week 7 전용)

| 항목 | 성공 기준 |
|------|-----------|
| BrushStroke → Canvas 누적 | 같은 입력에 같은 결과 |
| softJaccard 계산 정확도 | 알려진 두 텍스처 비교 시 올바른 값 |
| WebGL 60fps 유지 | 파티클 400개 + 계산 주기 0.4초 |
| Canvas 디버그 시각화 | F1 뷰에서 64×64 미리보기 정확히 표시 |
| ParticleSystem과 Canvas 독립성 | 파티클 위치와 Canvas 판정 완전 분리 |

---

# 7. 화면 좌표 / UI 레이아웃

## 7.1 기준 해상도

| 항목 | 값 |
|------|-----|
| 기준 해상도 | 1920×1080 |
| 최소 지원 | 1280×720 |
| Canvas | Screen Space - Overlay |
| Canvas Scaler | Scale With Screen Size, Reference 1920×1080, Match 0.5 |
| Camera | Orthographic, Size 5.4 |

## 7.2 화면 영역

| 영역 | 좌표 범위 | 용도 |
|------|-----------|------|
| Header | y 900~1080 | 타이머, 점수, 일시정지 |
| Main Play Area | x 360~1560, y 180~900 | 주요 조작 오브젝트 |
| Left Info Panel | x 0~360, y 180~900 | 상태 게이지, 목표 |
| Right Control Panel | x 1560~1920, y 180~900 | 파라미터 HUD |
| Bottom Feedback | x 360~1560, y 0~180 | 힌트, 경고, 콤보 팝업 |

## 7.3 오브젝트 좌표 명세

### 고양이

| 오브젝트 | 좌표 | 크기 | 앵커 |
|----------|------|------|------|
| CatSprite | (960, 520) | 620×520 | Center |
| MoodGaugeBar | (180, 540) | 80×520 | Middle Left |
| PurrIndicator | (180, 880) | 80×40 | Middle Left |
| ComboPopup | (960, 160) | 300×80 | Bottom Center |
| TimerCircle | (960, 990) | 160×160 | Top Center |
| ScoreText | (1150, 990) | 200×80 | Top Center |
| HintText | (960, 60) | 600×60 | Bottom Center |

### 안경

| 오브젝트 | 좌표 | 크기 | 비고 |
|----------|------|------|------|
| CustomerFace | (960, 520) | 480×480 | 비대칭 파라미터 반영 |
| GlassesFrame | (960, 560) | 400×120 | frameTilt 회전 기준 |
| DragHandleLeftAngle | (840, 500) | 32×32 | 실제 판정 72×72 |
| DragHandleRightAngle | (1080, 500) | 32×32 | 실제 판정 72×72 |
| DragHandleTilt | (960, 460) | 48×48 | 실제 판정 96×96 |
| ComfortGauge | (1740, 540) | 80×520 | 세로 Slider |
| CustomerDialogue | (960, 160) | 700×80 | 손님 대사 말풍선 |
| LevelIndicator | (960, 440) | 500×16 | 수평 편차 선 |

### 숨결 조형

| 오브젝트 | 좌표 | 크기 | 비고 |
|----------|------|------|------|
| SculptCanvas (판정용) | (960, 520) | — | 비표시 RenderTexture 64×64 |
| ParticleSystemRoot | (960, 520) | — | 시각 표현 전용 |
| TargetShapePanel | (180, 700) | 280×280 | 목표 실루엣 반투명 |
| SimilarityGaugeBar | (180, 320) | 80×360 | 세로 바 |
| FeedbackHintText | (960, 160) | 700×70 | ShapeFeedbackSystem 출력 |
| ParameterHUD | (1740, 540) | 280×480 | 파라미터 3개 표시 |

---

# 8. 조작 가능 영역 / 클릭 판정

| 조작 대상 | 표시 크기 | 실제 클릭 판정 | 겹침 처리 |
|-----------|-----------|--------------|-----------|
| 고양이 턱밑 | 스프라이트 구역 | +15% 확장 | chin 최우선 |
| 고양이 등 | 스프라이트 구역 | +5% 확장 | — |
| 고양이 배 | 스프라이트 구역 | 정확히 일치 | belly 최하위 |
| 안경 드래그 핸들 | 32×32 | 72×72 | 선택 시 타 핸들 반투명 |
| 안경테 핸들 | 48×48 | 96×96 | 단독 조작 |
| Sculpt 조작 영역 | 640×640 | 640×640 | 전체 클릭 유지 |

**최소 클릭 판정:** 모든 핸들 48×48px 이상 보장

---

# 9. 디버그 뷰 (F1 토글)

**테스트 빌드 전용. 릴리즈 빌드에서 완전 제거.**

`DebugViewController` 컴포넌트가 F1 입력 감지 후 아래 항목 일괄 ON/OFF:

| 항목 | 표시 방법 |
|------|-----------|
| 콜라이더 영역 | 초록 와이어프레임 |
| 현재 입력 속도 (px/s) | 우상단 텍스트 |
| 현재 판정 부위 | 우상단 텍스트 |
| 점수 항목별 실시간 값 | 우상단 텍스트 패널 |
| 패널티 카운트 | 텍스트 |
| moodValue 실수 | 텍스트 |
| comboCount | 텍스트 |
| 반복 부위 효율 계수 | 텍스트 |
| 클릭 가능 영역 | 노란 반투명 오버레이 |
| SculptCanvas 64×64 미리보기 | 좌하단 (100, 100) |
| 유사도 분해 수치 (coverage/jaccard/density/outside) | 텍스트 |
| ComfortScore 분해 (pressure/level/angle) | 텍스트 |

---

# 10. 입력 처리

## 10.1 InputAction 기반 설계

Unity Input System 사용. 향후 컨트롤러/터치 확장을 위해 직접 `Input.GetMouseButton()` 대신 InputAction으로 래핑.

```
PettingAction    → leftClick (Held)
DragAction       → point (Value<Vector2>)
ScrollAction     → scroll (Value<Vector2>)
MouthShapeAction → left/right (Button)
PauseAction      → escape (Button)
ConfirmAction    → space (Button)
DebugToggle      → f1 (Button) — 테스트 빌드만
```

## 10.2 속도 계산

```csharp
// PettingInputDetector.Update()
Vector2 currentPos = dragAction.ReadValue<Vector2>();
Vector2 delta      = currentPos - prevPos;
float   speed      = delta.magnitude / Time.deltaTime; // px/s, 프레임 독립
Vector2 direction  = delta.normalized;
prevPos = currentPos;
```

## 10.3 빌드별 입력 분기

```csharp
#if UNITY_ANDROID || UNITY_IOS
    // 터치 입력 — 2차 포팅 시 구현
#else
    // 마우스 입력 — 현재 구현 대상
#endif
```

---

# 11. 로그 구조

## 11.1 테스트 빌드 전용 로그

```csharp
[System.Serializable]
public class PlaySessionLog {
    public string miniGameId;
    public float  playDuration;
    public int    finalScore;
    public string rank;
    public bool   retried;
    public float  timeToRetry;
    public int    successInputCount;
    public int    failInputCount;
    public int    penaltyCount;
    public int    maxCombo;
    public string longestZone;
    public int    accuracyScore;
    public int    stabilityScore;
    public int    timingScore;
    public int    bonusScore;
    public float  resultScreenDuration;
    public float  firstSuccessFeedbackTime;
}
```

**저장 방식:** 로컬 JSON (`Application.persistentDataPath/playtest_log.json`)
**외부 전송:** 없음. 플레이어가 "로그 복사" 버튼으로 수동 제출

## 11.2 릴리즈 빌드

- 플레이 로그 전송 없음
- 개인 식별 정보 수집 없음
- PlayerPrefs에 최고 점수/랭크/플레이 횟수만 로컬 저장
- 광고 SDK, 분석 SDK 없음 (1차)

---

# 12. 빌드별 전처리 조건

```csharp
// 디버그 뷰 — 테스트 빌드만 활성
#if DEVELOPMENT_BUILD || UNITY_EDITOR
    debugViewController.enabled = true;
#else
    debugViewController.enabled = false;
    Destroy(debugViewController.gameObject);
#endif

// 플레이 로그 수집 — 테스트 빌드만
#if DEVELOPMENT_BUILD
    logCollector.enabled = true;
#else
    logCollector.enabled = false;
#endif

// 플랫폼별 입력
#if UNITY_WEBGL
    // WebGL: 마우스 커서 잠금 비활성
    Cursor.lockState = CursorLockMode.None;
#endif
```

**빌드 구분 기준:**
- 테스트 빌드: Unity Editor 또는 Development Build 체크
- 릴리즈 빌드: Development Build 체크 해제 + Define Symbol `RELEASE_BUILD` 추가

---

# 13. 테스트 전략 (TQA 자동화 기반)

> Codex가 구현 후 TQA 실행 시 참조. 자동화 가능한 항목은 EditMode/PlayMode Test로 작성한다.

## 13.1 EditMode Test 후보

EditMode Test는 Play 없이 에디터에서 실행 가능한 로직 단위 테스트다.

### ResultCommentGeneratorTest
```
- triggerTags 조건에 맞는 문장이 선택되는가
- factTemplate 치환자 ({purrTime}, {similarity} 등)가 정상 치환되는가
- 빈 문자열이 반환되지 않는가
- priority 높은 항목이 우선 선택되는가
- repeatLimit 초과 시 다른 항목이 선택되는가
- 금지 문자열 (moodValue, ComfortScore, SculptCanvas, 폐활량, 담배) 미포함 확인
```

### ScoreCalculatorTest (공통)
```
- 최종 점수가 0~100 범위를 벗어나지 않는가
- 패널티 누적 후 0점 이하로 떨어지지 않는가
- 각 항목 배점 합계가 100을 초과하지 않는가
- SO 가중치 변경 시 결과가 정상 반영되는가
```

### SimilarityEvaluatorTest
```
- 동일한 mask 두 개 비교 시 100에 가까운 값 반환
- 완전히 다른 mask 비교 시 낮은 값 (20 이하) 반환
- outsidePenalty 증가 시 similarity 감소 확인
- 빈 canvas (모두 0) 비교 시 0 반환
- canvasResolution 변경 시 동일 입력에 유사한 결과 반환
```

### CatMoodControllerTest
```
- moodValue가 0~100으로 clamp되는가
- 입력 없음 시 naturalDecayRate 적용 확인
- 동일 부위 repeatDecayTime1 초과 시 effectivenessMultiplier 감소 확인
- mood 구간별 점감 계수 (breakpoint1/2/3) 정상 적용 확인
```

## 13.2 PlayMode Test 후보

PlayMode Test는 씬을 로드하고 실제 오브젝트 동작을 검증한다.

### SceneFlowTest
```
- MainMenu → MiniGameSelect 씬 전환 후 GameFlowController 유지 확인
- MiniGame → Result 씬 전환 시 ScoreResult 정상 전달 확인
- Result → Retry 시 동일 미니게임 재시작 확인
- Result → MainMenu 시 SaveDataManager.Save() 호출 확인
- 씬 전환 5회 반복 후 ScoreResult 데이터 유실 없음 확인
```

### BellyRiskControllerTest
```
- 0.6초 이내 접촉 해제 시 ShortSuccess 판정
- 0.6~1.5초 유지 시 Warning 판정
- 3.0초 이상 유지 시 Bite 판정 + mood -30 + 콤보 초기화
```

### WebGLReadinessTest (수동 보조)
```
- WebGL 빌드 성공
- 브라우저에서 마우스 입력 정상
- 1280×720 / 1920×1080 UI 깨짐 없음
- 60fps 유지 또는 성능 리스크 기록
```

## 13.3 SO 외부화 검증 (Data Externalization TQA 보조)

Codex가 아래 수치가 코드에 직접 들어가 있는지 검색해야 할 위험 패턴:

```
위험 float 리터럴: 40f, 25f, 20f, 15f, 0.45f, 0.30f, 0.25f, 0.15f, 70f, 90f
예외 허용: 테스트 코드 기본값, Clamp(value, 0f, 100f) 패턴
```

자동 검색 명령 예시:
```bash
grep -rn "\b40f\b\|\b25f\b\|\b20f\b\|\b15f\b\|\b0\.45f\b\|\b0\.30f\b" Assets/_Game/ \
  --include="*.cs" | grep -v "\.Tests\." | grep -v "// allowed"
```
# 쓸데없는 장인들 / Useless Masters
## 03_QA_Playtest v1.2

> 이 문서는 QA와 플레이테스트 운영 문서다.
> 게임 기획 → 01_GDD_Core.md / 기술 명세 → 02_Technical_Spec.md / 일정 → 04_Production_Roadmap.md

---

# 1. QA 운영 원칙

## 1.1 FQA와 TQA 역할 분리

이 프로젝트의 QA는 두 축으로 완전히 분리한다.

| 구분 | FQA (Fun QA) | TQA (Technical QA) |
|------|-------------|-------------------|
| 담당 | 기획자 + Claude 보조 | Codex |
| 목적 | 재미·조작감·결과 화면 유머 검증 | 구현 정확성·빌드 안정성 검증 |
| 판단 기준 | 플레이어 경험, 재도전 욕구, 웃음 반응 | 문서-코드 일치, 하드코딩 여부, 빌드 성공 |
| 결과물 | FQA 보고서 (`/Docs/QA/FQA/`) | TQA 보고서 (`/Docs/QA/TQA/`) |

**역할 경계:**
- Claude는 재미 판단을 한다. 기술 통과 여부를 최종 판정하지 않는다.
- Codex는 코드-문서 일치를 검증한다. 게임이 재밌는지 판단하지 않는다.
- 두 QA가 충돌할 경우 → 섹션 8 충돌 조정 방식 참조.

## 1.2 FQA 항목 (이 문서 주요 내용)

1. Core Fun QA — 재미 검증
2. Balance QA — 수치의 기획적 해석
3. UX / 조작감 QA — 플레이어 감각 관련 항목
4. Result Screen / Humor QA — 결과 화면 검증
5. 실제 사람 플레이테스트

## 1.3 TQA 항목 (Codex 담당 — `Docs/QA/TQA_CHECKLIST.md` 참조)

Architecture / Data Externalization / Scene Flow / Result System /
MiniGame Component / Build Configuration / Debug·Log Removal /
WebGL Readiness / Performance Risk / Regression

## 1.4 공통 원칙

- QA는 버그 확인이 아니다. 재미·밸런스·UX·생산성·유머·기술 안정성을 각각 전문적으로 검증한다
- 모든 QA 결과는 문서로 기록하고 다음 GDD 업데이트에 반영한다
- 검증하지 않은 것을 통과 처리하지 않는다

---

# 2. QA 실행 타이밍

## 2.1 문서 QA (기능 구현 전)

**실행 시점:** 기능 구현 전 / GDD 또는 세부 기획 수정 직후
**목적:** 만들기 전에 망할 요소 제거. 최적 전략 고착·구현 과부하·재미 리스크 조기 발견

**실행 QA:**
- Core Fun QA (전체)
- Balance QA (전체)
- Production QA (전체)
- Result Screen QA (문장 초안 검토)

**산출물:** 문서 QA 보고서. GDD 수정 항목 목록

---

## 2.2 회색 박스 QA (1차 구현 직후)

**실행 시점:** 각 미니게임 기능 1차 구현 직후. 아트/사운드 넣기 전
**목적:** 조작감, 피드백, 화면 배치, 점수 납득성 확인

**실행 QA:**
- UX QA (전체)
- Balance QA (수치 항목 중심)
- Core Fun QA (축약판 — 항목 1~5만)

**산출물:** 회색 박스 QA 보고서. 수치 조정 항목. 배치 수정 항목

---

## 2.3 플레이테스트 QA (WebGL 테스트 빌드 생성 후)

**실행 시점:** WebGL 테스트 빌드 생성 후. 5인 이상 플레이 가능 상태
**목적:** 실제 재미, 재도전율, 결과 화면 반응, 실패 이해도 확인

**실행 항목:**
- 실제 사람 플레이테스트 (섹션 9~12)
- 플레이 로그 분석
- 설문 분석
- Result Screen / Humor QA (문장 반응 확인)

**산출물:** 플레이테스트 보고서. 재미 검증 성공 기준 달성 여부. 수치 조정 권고

---

## 2.4 릴리즈 QA (태그 생성 전)

**실행 시점:** `v0.3-webgl-demo` 또는 `v1.0-steam-demo` 태그 생성 전
**목적:** 외부 공개 가능 여부 확인. 디버그·임시 에셋 제거. 개인정보 정책 확인

**실행 QA:**
- Production QA (빌드 안정성 항목)
- UX QA (해상도·입력 항목)
- Result Screen QA (문장 최종 검수)
- 릴리즈 체크리스트 (섹션 13)

**산출물:** 릴리즈 QA 통과 보고서. 태그 생성 승인

---

# 3. Core Fun QA

**목적:** 이 게임이 실제로 재밌는지, 반복 플레이 욕구가 생기는지 검증.

## 검토 기준

| # | 기준 | 판정 |
|---|------|------|
| 1 | 핵심 재미가 5초 안에 이해되는가? | 좋음/보통/나쁨 |
| 2 | 10초마다 의미 있는 판단이 발생하는가? | 좋음/보통/나쁨 |
| 3 | 단순 반복 조작만으로 끝나는 구간은 없는가? | 좋음/보통/나쁨 |
| 4 | 첫 성공 피드백이 15초 안에 발생하는가? | 좋음/보통/나쁨 |
| 5 | 실패 후 "다음엔 더 잘할 수 있겠다"는 느낌이 드는가? | 좋음/보통/나쁨 |
| 6 | 1회차, 3회차, 10회차 플레이 감각이 달라지는가? | 좋음/보통/나쁨 |
| 7 | 최적 전략이 하나로 고정되지 않는가? | 낮음/중간/높음 |
| 8 | 위험 행동을 시도할 이유가 있는가? | 좋음/보통/나쁨 |
| 9 | 결과 화면이 다음 플레이를 유도하는가? | 좋음/보통/나쁨 |
| 10 | 각 미니게임이 서로 다른 재미를 제공하는가? | 좋음/보통/나쁨 |

## 재미 실패 시 대체안

### 고양이 실패 시

| 문제 | 대체안 |
|------|--------|
| 속도 판정이 반복적이고 재미없다 | 부위별 리듬 패턴 추가 / 속도 판정 단순화 + 부위 이동 전략 강화 |
| 배 위험이 너무 쉽게 회피된다 | 경고 구간 단축 / 배 접촉 보너스 비중 증가 |
| 결과 화면에서만 재미있다 | 골골송 발동 연출 강화 / 반응 애니메이션 비중 증가 |

### 안경 실패 시

| 문제 | 대체안 |
|------|--------|
| 게이지 맞추기 작업처럼 느껴진다 | 숫자 UI 최소화, 손님 대사 중심으로 전환 / 핸들 수 2개로 축소 |
| 손님 대사가 충분히 재밌지 않다 | 대사 풀 확장 / 황당한 대사 비중 증가 |
| 제한 시간 압박이 없다 | 손님 인내심 게이지로 교체 검토 |

### 숨결 조형 실패 시

| 문제 | 대체안 |
|------|--------|
| 유사도가 왜 오르는지 모르겠다 | ShapeFeedbackSystem 힌트 빈도 증가 / 목표 구역 하이라이트 강화 |
| 자유 조형이 어렵고 납득이 안 된다 | 목표 구역을 따라 채우는 브러시 게임으로 단순화 |
| 파라미터가 많아서 뭘 해야 할지 모른다 | MVP 파라미터를 압력+방향 2개로 축소 |

## 출력 형식

```markdown
# Core Fun QA 결과 — [날짜] [미니게임명]

## 총평
- 출시 가능성:
- 가장 강한 재미 요소:
- 가장 약한 재미 요소:
- 가장 위험한 문제:

## 항목별 평가

| # | 기준 | 판정 | 이유 |
|---|------|------|------|
| 1 | ... | 좋음/보통/나쁨 | |
...

## 재미 문제 TOP 3

문제 1:
- 내용:
- 재미를 해치는 이유:
- 발생 가능성:
- 수정 제안:
- 우선순위: 높음/중간/낮음

## 권장 조치
```

---

# 4. Balance QA

**목적:** 점수 분포가 목표를 달성하는지, 안전 전략만으로 S+가 가능한지 검증.

## 검토 기준

| # | 기준 |
|---|------|
| 1 | 초보자 1회차 평균 점수가 B~A 초입(40~65점)인가? |
| 2 | S+가 1회차에 너무 쉽게 나오지 않는가? (목표: 5% 이하) |
| 3 | 숙련자는 반복 플레이 후 S+를 노릴 수 있는가? |
| 4 | 가장 쉬운 최적 전략의 예상 최대 점수는? |
| 5 | 그 전략만 반복해도 S/S+가 가능한가? |
| 6 | 위험 행동을 시도해야 고득점이 가능한가? |
| 7 | 패널티가 너무 강하거나 약하지 않은가? |
| 8 | 점수 계산식 각 항목이 실제 플레이를 반영하는가? |
| 9 | 랜덤 요소가 억울한 편차를 만들지 않는가? |
| 10 | 모든 수치가 SO/JSON으로 외부화되어 있는가? |

## MVP 점수 분포 목표 (고양이 기준)

| 플레이어 | 1회차 | 3회차 | 숙련 |
|----------|-------|-------|------|
| 초보자 | 30~50점 | 45~65점 | 60~75점 |
| 일반 | 40~65점 | 60~78점 | 72~85점 |
| 숙련 | 55~75점 | 72~88점 | 80~90점 |

S+ 발생률: MVP 0~1% / 릴리즈 숙련자 10회차 이후 가능

## 출력 형식

```markdown
# Balance QA 결과 — [날짜] [미니게임명]

## 총평

## 예상 점수 분포

| | 초보자 1회차 | 일반 3회차 | 숙련 10회차 |
|---|---:|---:|---:|
| 고양이 | | | |
| 안경 | | | |
| 숨결 | | | |

## 최적 전략 분석

미니게임별:
- 가장 쉬운 전략:
- 예상 최대 점수:
- S+ 가능 여부:
- 고착 방지 장치 작동 여부:

## 수치 수정 제안

| SO 필드 | 현재 값 | 문제 | 권장 값 | 이유 |
|---------|--------:|------|--------:|------|

## 우선 수정 항목 TOP 5
```

---

# 5. UX / 조작감 QA

**목적:** 조작 불명확, UI 겹침, 클릭 영역 문제 사전 차단.

## 검토 기준

| # | 기준 |
|---|------|
| 1 | 입력 방식이 직관적인가? (설명 없이 3명이 이해) |
| 2 | 마우스로 실제 조작 가능한가? |
| 3 | UI가 조작 대상과 겹치지 않는가? |
| 4 | 클릭 가능 영역이 충분히 큰가? (최소 48×48px) |
| 5 | 실패 원인이 즉시 보이는가? |
| 6 | 성공 피드백이 충분히 강한가? |
| 7 | 플레이 중 봐야 할 정보가 과하지 않은가? |
| 8 | 1920×1080 배치가 명확한가? |
| 9 | 1280×720에서도 깨지지 않는가? |
| 10 | 힌트 텍스트가 화면에서 충분히 눈에 띄는가? |

## 배치 검증 절차 (구현 전 필수)

1. 회색 박스로 모든 오브젝트 배치
2. 1280×720 / 1600×900 / 1920×1080 에디터 전환 확인
3. F1 디버그 뷰로 클릭 영역 노란 오버레이 확인
4. 30초 실제 마우스 드래그 테스트
5. UI와 조작 대상 겹침 확인
6. 시선 흐름 확인: 목표 → 조작 → 피드백 → 점수
7. 불필요 UI 제거

```
배치 검증 체크리스트:
[ ] 3해상도에서 오브젝트 화면 안에 있는가
[ ] 클릭 판정이 시각 오브젝트와 대체로 일치하는가
[ ] 핸들/콜라이더 겹침 처리가 명확한가
[ ] 30초 조작 테스트에서 의도치 않은 입력 없었는가
[ ] UI와 조작 대상이 겹치지 않는가
[ ] 시선 흐름이 목표→조작→피드백→점수 순서인가
```

## 출력 형식

```markdown
# UX QA 결과 — [날짜] [미니게임명]

## 총평

## 공통 UX 문제

## 미니게임별 검토
- 입력 방식 문제:
- UI 배치 문제:
- 피드백 문제:
- 수정 제안:

## 화면 배치 리스크 TOP 3

## 반드시 추가해야 할 디버그 뷰 항목
```

---

# 6. Production QA

**목적:** 1인 개발자 완성 가능 범위인지, 기술 리스크 검증.

## 검토 기준

| # | 기준 |
|---|------|
| 1 | 1인 개발자가 8주 안에 구현 가능한가? |
| 2 | 각 주차 완료 기준이 명확한가? |
| 3 | 기술 검증이 필요한 기능은 무엇인가? |
| 4 | 에셋 제작량이 과하지 않은가? |
| 5 | 반드시 버려야 할 기능은 무엇인가? |
| 6 | 외주/에셋스토어가 필요한 부분은 무엇인가? |
| 7 | 출시용과 프로토타입 범위가 분리되어 있는가? |
| 8 | 지금 만들면 안 되는 시스템은 무엇인가? |

## 기능별 위험도 분류

권장 결정: `즉시 구현` / `MVP 축소` / `기술 검증만` / `2차 연기` / `삭제`

## 출력 형식

```markdown
# Production QA 결과 — [날짜]

## 총평
- 1인 개발 현실성:
- 가장 위험한 기술:
- 가장 먼저 줄여야 할 범위:

## 기능별 위험도

| 기능 | 난이도 | 재미 기여도 | 리스크 | 결정 |
|------|--------|------------|--------|------|

## 즉시 줄여야 할 기능

## 최종 MVP 범위
```

---

# 7. Result Screen / Humor QA

**목적:** 결과 문장이 실제로 웃기고 공유할 만한지 검증.

## 검토 기준

| # | 기준 |
|---|------|
| 1 | 칭호(Title)가 기억에 남는가? |
| 2 | Fact가 실제 플레이 데이터를 반영하는가? |
| 3 | Judgement가 기분 좋고 웃긴가? (고득점) |
| 4 | Judgement가 모욕적이지 않고 웃긴가? (저득점) |
| 5 | Advice가 실제 개선 포인트를 알려주는가? |
| 6 | SNS 공유하고 싶은가? |
| 7 | 각 미니게임 문장 톤이 충분히 구분되는가? |
| 8 | 내부 구현 용어가 노출되지 않는가? |
| 9 | 같은 문장이 2~3회 연속 반복되지 않는가? |
| 10 | 소재 리스크 표현이 없는가? |

## 문장 카테고리별 최소 개수 (릴리즈 기준)

| 카테고리 | 최소 |
|----------|------|
| S+ 칭호 | 5개 |
| S 칭호 | 8개 |
| A 칭호 | 8개 |
| B 칭호 | 6개 |
| C 칭호 | 6개 |
| 특수 조건 칭호 | 미니게임별 5개↑ |
| Judgement 풀 (랭크별) | 각 10개↑ |
| Advice 풀 (점수 구간별) | 각 5개↑ |

## 우선 작성 필요 문장 카테고리

| 카테고리 | 설명 |
|----------|------|
| 아슬아슬한 S 실패 | 79점, 94점 경계 점수 |
| 위험 행동 성공 | 배 단기 접촉 3회↑, 꼬리 콤보 10↑ |
| 안전 플레이만 | 턱밑만 / 기울기만 조정한 경우 |
| 아무것도 안 한 경우 | 숨결 없이 40초, 클릭 없이 30초 |
| 과도하게 무리한 경우 | 배 5회 물림, 극과압 3회↑ |

## 출력 형식

```markdown
# Result Screen QA 결과 — [날짜] [미니게임명]

## 총평

## 가장 좋은 문장 TOP 5 (이유 포함)

## 약한/문제 문장 TOP 5 (문제 + 수정안)

## 미니게임별 톤 평가

## 추가 필요 문장 목록

## 신규 제안 문장
### [미니게임명] — [카테고리]
Title:
Fact:    (치환자 포함)
Judgement:
Advice:
triggerTags:
rankCondition:
```

---

# 8. QA 충돌 조정 방식

충돌 예시와 최종 결정 방식:

### FQA 내부 충돌

| 상황 | Core Fun QA | Balance QA | Production QA | 최종 결정 |
|------|------------|------------|---------------|-----------|
| 배 하이리스크 보상 | "위험 행동 더 늘려라" | "보상 너무 크면 S+ 쉬워짐" | "배 3단계 구현 이미 복잡" | MVP: 단기 접촉 +2만 유지. 복잡한 변형 2차로 |
| 꼬리 콤보 | "콤보 요소가 재밌다" | "꼬리만 반복할 수 있음" | "MVP 범위 초과" | MVP 제외. 릴리즈 빌드에 추가 |
| SculptCanvas 해상도 | "정확할수록 재밌다" | "128×128 수치 조정 복잡" | "WebGL 성능 리스크" | 64×64 기본. 성능 여유 시 128×128 옵션 |
| 안경 핸들 수 | "많을수록 퍼즐 깊이↑" | "많으면 초보자 첫 피드백 지연" | "핸들 3개 MVP 적절" | MVP: frameTilt + 좌우 각도 3개만 |

### FQA ↔ TQA 충돌

| 상황 | FQA 의견 | TQA 의견 | 최종 결정 |
|------|---------|---------|-----------|
| 고양이 배 보너스 강화 | "더 위험하고 재밌게 만들고 싶다" | "현재 BellyRiskController 구현 복잡도 이미 높음" | MVP는 단기 +2 유지. 릴리즈에서 단계 확장 |
| 숨결 128×128 Canvas | "판정이 더 납득된다" | "WebGL 60fps 보장 불가. 성능 리스크 High" | 64×64 기본. 고품질 옵션으로 분리 |
| 손님 대사 갱신 빈도 증가 | "재미와 피드백이 강화된다" | "UI 갱신 과다로 프레임 드랍 가능" | ComfortScore 5점↑ 변화 시만 갱신 유지 |
| 결과 문장에 수치 노출 | "구체적 수치가 웃기다" | "내부 용어(ComfortScore 등) 노출 금지" | 수치는 노출, 내부 변수명은 한국어로 변환 |

**조정 원칙:**
- FQA와 TQA가 충돌 시 → 기획자가 최종 결정. 결정 이유를 GDD와 TQA 보고서에 기록
- TQA가 "구현 불가"로 판정한 항목은 FQA가 요청해도 MVP에서 제외
- FQA가 "재미 없음"으로 판정한 항목은 TQA 구현이 완료됐어도 릴리즈 대상에서 제외 가능

---

# 9. 실제 사람 플레이테스트 설계

## 9.1 1차 플레이테스트 목표

| 항목 | 내용 |
|------|------|
| 대상 | 5명 내외 (게임을 모르는 사람 포함) |
| 목적 | 목표 이해 / 첫 성공 피드백 / 실패 이해 / 재도전 욕구 / 결과 화면 반응 |
| 빌드 | 회색 박스 테스트 빌드 또는 WebGL |
| 진행 | 설명 없이 플레이 → 소리 내어 생각하기 요청 → 종료 후 질문지 |

---

# 10. 플레이테스트 질문지

```markdown
# Useless Masters 플레이테스트

## 기본 정보
- 플레이한 미니게임:
- 총 플레이 시간:
- 다시하기를 몇 번 눌렀나요?

## 1. 목표 이해
게임 시작 후 무엇을 해야 하는지 바로 알았나요?
1 전혀 몰랐다 / 2 헷갈렸다 / 3 대충 알았다 / 4 잘 알았다 / 5 바로 이해했다
헷갈렸다면 어떤 부분이었나요?

## 2. 조작감
조작이 내 의도대로 움직였나요?
1 전혀 아니다 / 2 불편했다 / 3 보통이다 / 4 괜찮았다 / 5 매우 좋았다
불편했다면 어떤 조작이 문제였나요?

## 3. 피드백
성공했을 때 성공했다는 느낌이 있었나요?
1 전혀 없음 / 2 약함 / 3 보통 / 4 좋음 / 5 매우 좋음

실패했을 때 왜 실패했는지 알 수 있었나요?
1 전혀 모름 / 2 잘 모르겠음 / 3 대충 알겠음 / 4 알겠음 / 5 명확히 알겠음

## 4. 재미
한 번 더 하면 더 잘할 수 있을 것 같았나요?
1 전혀 / 2 별로 / 3 보통 / 4 그렇다 / 5 매우 그렇다

다시하기 버튼을 누르고 싶었나요?
1 전혀 / 2 별로 / 3 보통 / 4 그렇다 / 5 매우 그렇다

가장 재미있었던 순간은 언제였나요?

가장 지루하거나 답답했던 순간은 언제였나요?

## 5. 결과 화면
결과 문장이나 칭호가 웃겼나요?
1 전혀 / 2 별로 / 3 보통 / 4 웃겼다 / 5 매우 웃겼다

결과 화면을 다른 사람에게 보여주고 싶었나요?
1 전혀 / 2 별로 / 3 보통 / 4 그렇다 / 5 매우 그렇다

기억나는 칭호나 문장이 있었나요?

## 6. 최종
이 미니게임을 한 문장으로 설명하면?

이 게임에서 하나만 고친다면?

다시 플레이하고 싶은 미니게임은?

다시 플레이하고 싶지 않은 미니게임은?
```

---

# 11. 플레이 로그 수집 항목

**테스트 빌드 전용. 개인 식별 정보 없음. 로컬 저장만.**

| 항목 | 설명 |
|------|------|
| miniGameId | 미니게임 ID |
| playDuration | 실제 플레이 시간 (초) |
| finalScore | 최종 점수 |
| rank | 랭크 |
| retried | 다시하기 여부 |
| timeToRetry | 결과 화면 체류 후 다시하기까지 시간 |
| successInputCount | 성공 입력 횟수 |
| failInputCount | 실패 입력 횟수 |
| penaltyCount | 패널티 횟수 |
| maxCombo | 최고 콤보 |
| longestZone | 가장 오래 머문 구역 |
| scoreBreakdown | 정확도/안정성/타이밍/보너스 |
| resultScreenDuration | 결과 화면 체류 시간 |
| firstSuccessFeedbackTime | 첫 성공 피드백까지 시간 |

**수동 제출 방식:**
결과 화면에 "테스트 로그 복사" 버튼 → JSON 클립보드 복사 → 설문 폼에 붙여넣기

**WebGL 외부 테스트 로그 원칙:**
- 서버 전송 없음
- IP, 이메일, 기기 ID 수집 없음
- 닉네임 입력 없음
- 로컬 JSON 저장만
- 사용자가 직접 복사·제출한 경우에만 수집

---

# 12. 재미 검증 성공 기준

| 지표 | 목표값 |
|------|--------|
| 첫 플레이 평균 점수 | 45~70점 |
| 첫 플레이 C랭크 비율 | 20% 이하 |
| 첫 플레이 S+ 비율 | 5% 이하 (MVP: 1% 이하) |
| 다시하기 클릭률 | 50% 이상 |
| 결과 화면 5초 이상 체류율 | 60% 이상 |
| 실패 이유 이해도 (질문 4번) | 4/5 이상 |
| 조작감 만족도 (질문 2번) | 3.5/5 이상 |
| 결과 문장 만족도 (질문 9번) | 4/5 이상 |

**미니게임별 핵심 지표:**

| 미니게임 | 핵심 지표 | 목표 |
|----------|-----------|------|
| 고양이 | 첫 골골송 발동까지 시간 | 15초 이내 |
| 안경 | 첫 ComfortScore 상승 피드백까지 시간 | 10초 이내 |
| 숨결 조형 | 첫 유사도 50% 도달까지 시간 | 20초 이내 |

---

# 13. 릴리즈 QA 체크리스트

```
공통
[ ] 모든 미니게임 정상 시작/종료
[ ] 결과 화면 정상 출력
[ ] 점수 0~100 범위 이탈 없음
[ ] 랭크 정상 계산
[ ] 다시하기 정상 작동 (카운트다운 포함)
[ ] 메인 메뉴 복귀 정상
[ ] 최고 점수 저장/유지
[ ] 사운드 볼륨 옵션 즉시 적용
[ ] 화면 흔들림 OFF 시 물림 이벤트 흔들림 없음
[ ] 결과 문장 빈 문자열 출력 없음
[ ] 내부 용어 (moodValue, ComfortScore, SculptCanvas 등) 결과 화면 미노출

빌드
[ ] F1 디버그 뷰 완전 제거 확인
[ ] 테스트 빌드 전용 로그 수집 코드 제거
[ ] 임시 에셋 교체 완료
[ ] 1280×720 / 1920×1080 UI 정상
[ ] WebGL 60fps 유지
[ ] 씬 전환 5회 반복 데이터 유지

개인정보
[ ] 서버 전송 코드 없음
[ ] 개인 식별 정보 수집 없음
[ ] 광고 SDK 없음 (1차)
```

---

# 14. QA 보고서 보관 규칙

- 보고서 파일명: `QA_[종류]_[날짜]_[미니게임].md`
- 예: `QA_CoreFun_20240815_Cat.md`
- 보관 위치: `/Docs/QA/` 폴더
- GDD 업데이트 시 이전 QA 결과를 반드시 참조해 충돌 여부 확인
- 플레이테스트 설문 원본은 별도 보관 (개인 식별 정보 제거 후)
# 쓸데없는 장인들 / Useless Masters
## 04_Production_Roadmap v1.2

> 이 문서는 1인 개발 운영과 출시 준비 문서다.
> 게임 기획 → 01_GDD_Core.md / 기술 명세 → 02_Technical_Spec.md / QA → 03_QA_Playtest.md

---

# 1. 브랜치·태그 전략

## 1.1 권장안: 태그 기반 운영 (1인 개발 권장)

브랜치를 과도하게 나누지 않는다. `develop` 하나에서 개발하고, 배포 가능한 상태가 될 때 `main`에 머지 후 태그를 붙인다.

```
develop   ← 모든 개발 작업. 디버그 뷰 허용. 임시 에셋 허용
  └→ main ← 안정적으로 실행 가능한 빌드만 머지 (출시 수준 불필요)
              └→ 태그
                   v0.1-internal       내부 기능 확인용
                   v0.2-playtest       5인 플레이테스트용
                   v0.3-webgl-demo     외부 링크 공유 가능
                   v1.0-steam-demo     Steam 데모 제출 가능
                   v1.0-release        Steam 정식 출시
```

**태그 생성 기준:**

| 태그 | 조건 |
|------|------|
| v0.1-internal | 공통 프레임워크 + 미니게임 1개 기본 동작 |
| v0.2-playtest | 미니게임 1~2개 + 결과 화면 동작. 03_QA_Playtest 플레이테스트 QA 준비 완료 |
| v0.3-webgl-demo | 3개 미니게임 WebGL 동작. 릴리즈 QA 체크리스트 통과. 디버그 뷰 제거 |
| v1.0-steam-demo | v0.3 기반 Steam 제출 품질. 에셋 교체 완료. 결과 문장 각 20개↑ |
| v1.0-release | 미니게임 5개↑. 결과 문장 각 50개↑. 전체 QA 통과 |

## 1.2 대안: 브랜치 단계 분리 (팀 작업 시)

```
develop → main-alpha → main-demo → main-release
```

단, 1인 개발에서는 브랜치 관리 부담이 커지므로 태그 기반 운영을 권장한다.

---

# 2. 테스트 빌드 vs 릴리즈 빌드

| 항목 | 테스트 빌드 (develop) | 릴리즈 빌드 (main 태그) |
|------|----------------------|------------------------|
| 목적 | 기능 구현·QA·플레이테스트 | 외부 공개·Steam 제출 |
| 에셋 | 회색 박스·임시 스프라이트 허용 | 완성 에셋만 |
| 디버그 뷰 | F1 ON 가능 | 완전 제거 |
| 결과 문장 | 더미·미완성 허용 | 검수 완료 문장만 |
| 밸런스 수치 | SO 자유 수정 | QA 통과 수치 고정 |
| 로그 수집 | 전체 이벤트 로그 ON | 로컬 최고점수만 |
| 빌드 설정 | Development Build 체크 | Development Build 해제 |

**빌드 분기 전처리 → 02_Technical_Spec.md 섹션 12 참조**

---

# 3. 4주 로드맵 (해커톤·기술 검증 전용)

> ⚠️ 이 일정은 출시용이 아니다. 기능이 동작하는지 확인하는 데 목적이 있다.

| 주차 | 목표 | 완료 기준 | 가장 큰 리스크 | 버려도 되는 것 |
|------|------|-----------|---------------|---------------|
| Week 1 | 공통 프레임워크 | 더미 게임 → 결과 화면 → 재도전 루프 동작 | 씬 전환 데이터 유실 | 옵션 메뉴, 애니메이션 |
| Week 2 | 고양이 MVP | 30초 플레이 → 결과 화면 출력 | 점감 수치 밸런스 | 방향 판정, 스프라이트 |
| Week 3 | 안경 MVP | 45초 조정 → ComfortScore 반영 → 결과 | 핸들 UX 직관성 | padDistance, 표정 5단계 |
| Week 4 | 숨결 MVP + 통합 + WebGL | 3개 미니게임 WebGL 동작 | SculptCanvas 성능 | 파티클 퀄리티 |

---

# 4. 6주 로드맵 (중간 타협안)

| 주차 | 목표 | 완료 기준 | 가장 큰 리스크 |
|------|------|-----------|---------------|
| Week 1 | 공통 프레임워크 + 결과 화면 유머 검증 | 결과 화면 5명 반응 확인 | 결과 문장이 안 웃길 경우 전면 재작성 |
| Week 2 | 고양이 MVP | 5회 플레이 평균 40~70점 | 점감 구조 답답함 |
| Week 3 | 고양이 밸런싱 + 안경 UX 프로토타입 | 안경 핸들 3명 무설명 이해 | 핸들 직관성 부족 |
| Week 4 | 안경 MVP + 2개 WebGL 통합 | 2개 미니게임 WebGL 링크 공유 | 통합 씬 전환 버그 |
| Week 5 | SculptCanvas 기술 검증 | 기술 검증 항목 5개 통과 | WebGL 60fps 미달 |
| Week 6 | 숨결 MVP + 3개 통합 + 1차 플레이테스트 | 재미 검증 성공 기준 달성 | 숨결 피드백 부족 |

---

# 5. 8주 로드맵 ★ 권장안 ★

> 1인 개발자 기준 현실적 권장 일정. 각 주차에 버퍼 포함.

## Week 1: 공통 프레임워크

| 항목 | 내용 |
|------|------|
| **목표** | 모든 미니게임이 연결될 공통 뼈대 완성 |
| **작업** | SceneManager / GameFlowController / SaveDataManager / AudioManager / CountdownController / ResultScreen 공통 UI |
| **완료 기준** | 더미 게임 → 결과 화면 → 재도전 → 메인 메뉴 루프 5회 반복 정상 |
| **가장 큰 리스크** | 씬 전환 데이터 유실 |
| **버려도 되는 것** | 옵션 메뉴 (Week 2로), 해금 시스템 |
| **반드시 검증** | 씬 전환 5회 반복 후 ScoreResult 데이터 정상 유지 |
| **산출물** | MainMenu·MiniGameSelect·Result 씬 동작 빌드 |

## Week 2: 결과 화면·칭호·코멘트 시스템

| 항목 | 내용 |
|------|------|
| **목표** | 결과 화면 유머가 실제로 웃기는지 먼저 확인 |
| **작업** | ResultCommentGenerator / ResultCommentDataSO / 칭호·Fact·Judgement·Advice 구조 구현 / 랭크 배지 UI / 세부 분석 바 |
| **완료 기준** | 더미 점수 입력 시 정상 결과 화면 출력. 5명에게 보여줬을 때 웃음 반응 |
| **가장 큰 리스크** | 결과 문장이 안 웃김 → 즉시 재작성 |
| **버려도 되는 것** | 공유 기능, 칭호 컬렉션 화면 |
| **반드시 검증** | Result Screen QA 통과 (문서 QA 단계) |
| **산출물** | ResultScreen 완성 빌드 + 결과 문장 각 게임 10개 이상 |

## Week 3: 고양이 MVP (테스트 빌드)

| 항목 | 내용 |
|------|------|
| **목표** | v1.2 밸런스 구조 동작 확인 |
| **작업** | PettingInputDetector / 3구역 콜라이더 / CatMoodController (v1.2 점감값) / 배 3단계 / 결과 화면 연결 |
| **완료 기준** | 30초 플레이 → 결과 화면 정상 출력 |
| **가장 큰 리스크** | 점감 구조가 너무 답답하게 느껴짐 |
| **버려도 되는 것** | 꼬리 콤보, 방향 판정, 스프라이트 |
| **반드시 검증** | 5회 플레이 평균 점수 40~70점인가. 첫 골골송 15초 이내 |
| **산출물** | CatPettingScene 동작 테스트 빌드 (v0.1-internal 후보) |

## Week 4: 고양이 밸런싱 + 외부 테스트

| 항목 | 내용 |
|------|------|
| **목표** | 수치 안정화 + 첫 외부 플레이테스트 |
| **작업** | SO 수치 조정 / 등 방향 판정 추가 / F1 디버그 뷰 완성 / 플레이테스트 5명 |
| **완료 기준** | 재미 검증 성공 기준 달성 (03_QA_Playtest 섹션 12) |
| **가장 큰 리스크** | 플레이테스트에서 조작 불편 피드백 |
| **버려도 되는 것** | 고양이 애니메이션 (색상 대체 유지) |
| **반드시 검증** | Balance QA 통과. 플레이테스트 성공 기준 달성 |
| **산출물** | 고양이 QA 보고서. `v0.2-playtest` 태그 후보 |

## Week 5: 안경 MVP (테스트 빌드)

| 항목 | 내용 |
|------|------|
| **목표** | CustomerComplaintSystem + ComfortScore 실시간 피드백 |
| **작업** | FaceProfileGenerator / NosePadAdjuster / FrameTiltAdjuster / ComfortCalculator / CustomerComplaintSystem / 손님 표정 3단계 |
| **완료 기준** | 45초 조정 → 손님 대사 변화 → ComfortScore 반영 → 결과 화면 출력 |
| **가장 큰 리스크** | 핸들 UX 직관성 부족 |
| **버려도 되는 것** | padDistance 핸들, 표정 5단계 |
| **반드시 검증** | 3명이 설명 없이 핸들 사용. 10초 이내 ComfortScore 첫 상승 |
| **산출물** | GlassesScene 동작 테스트 빌드 |

## Week 6: 안경 밸런싱 + 2개 WebGL 통합

| 항목 | 내용 |
|------|------|
| **목표** | 안경 수치 안정화 + 고양이·안경 WebGL 배포 |
| **작업** | SO 수치 조정 / CustomerComplaintDataSO 완성 / 플레이테스트 5명 / 2게임 WebGL 빌드 |
| **완료 기준** | 재미 검증 성공 기준 달성 + WebGL 링크 공유 가능 |
| **가장 큰 리스크** | 안경 밸런스 다변수라 시간 소요 |
| **반드시 검증** | Balance QA + UX QA 통과 |
| **산출물** | WebGL 2게임 빌드. `v0.2-playtest` 태그 생성 |

## Week 7: 숨결 조형 기술 검증

| 항목 | 내용 |
|------|------|
| **목표** | SculptCanvas 기술 단독 검증 (게임 씬 없음) |
| **작업** | SculptCanvas / BrushStrokeGenerator / SimilarityEvaluator / ShapeFeedbackSystem 기초 / WebGL 성능 테스트 |
| **완료 기준** | 기술 검증 항목 5개 전부 통과 (02_Technical_Spec 섹션 6.7) |
| **가장 큰 리스크** | WebGL 60fps 미달 → 32×32 해상도 대안 또는 판정 단순화 |
| **버려도 되는 것** | mouthShape, tonguePosition (3개 파라미터만) |
| **반드시 검증** | WebGL 64×64 SculptCanvas 60fps 유지 |
| **산출물** | SculptCanvas 기술 검증 보고서 |

## Week 8: 숨결 MVP + 3개 통합 + 릴리즈 QA

| 항목 | 내용 |
|------|------|
| **목표** | 숨결 조형 완성 + 3개 통합 WebGL + 첫 전체 플레이테스트 |
| **작업** | BreathSculpt 게임 씬 / ShapeFeedbackSystem 완성 / 3게임 통합 / 밸런싱 / WebGL 빌드 / 플레이테스트 5명 |
| **완료 기준** | 3개 미니게임 WebGL 정상 동작 + 재미 검증 성공 기준 달성 |
| **가장 큰 리스크** | 3게임 통합 후 씬 전환 버그 |
| **반드시 검증** | 릴리즈 QA 체크리스트 통과 (03_QA_Playtest 섹션 13) |
| **산출물** | WebGL 3게임 빌드. `v0.3-webgl-demo` 태그 생성 |

---

# 6. develop → main 머지 + 태그 생성 기준

```
태그 생성 전 필수 확인:

게임성
[ ] Core Fun QA 통과
[ ] 재미 검증 성공 기준 달성 (03_QA_Playtest 섹션 12)
[ ] 플레이테스트 5명 이상

밸런스
[ ] Balance QA 통과
[ ] MVP 점수 분포 목표 달성
[ ] SO 수치 외부화 확인

UX
[ ] UX QA 통과
[ ] 배치 검증 체크리스트 통과
[ ] 3해상도 UI 정상

빌드 (v0.3 이상)
[ ] F1 디버그 뷰 완전 제거
[ ] 테스트 빌드 전용 로그 제거
[ ] 임시 에셋 교체 완료
[ ] WebGL 60fps 유지
[ ] 씬 전환 5회 반복 데이터 유지

결과 화면 (v0.3 이상)
[ ] Result Screen QA 통과
[ ] 내부 용어 노출 없음
[ ] 결과 문장 각 게임 20개 이상 검수 완료
```

---

# 7. 에셋 전략

## 7.1 테스트 빌드 대체 에셋

| 에셋 | 대체 방법 |
|------|-----------|
| 고양이 스프라이트 | 색상 원형 + 구역별 색상 구분 |
| 손님 얼굴 | 원형 + 직사각형 |
| 안경 | 직사각형 2개 |
| 파티클 텍스처 | Unity Default-Particle |
| 배경 | 단색 그라데이션 |
| BGM | Freesound.org 무료 루프 |
| 효과음 | Unity Asset Store 무료팩 |

## 7.2 릴리즈 필수 직접 제작

| 에셋 | 이유 | 우선순위 |
|------|------|----------|
| 랭크 배지 5종 | 결과 화면 핵심. 마케팅 소재에 직접 등장 | 최고 |
| 고양이 결과 표정 5종 | 스크린샷·트레일러 핵심 | 최고 |
| 게임 로고 | 스토어 캡슐 이미지 필수 | 최고 |
| 목표 형태 마스크 6종 | 흑백 마스크. 제작 용이 | 높음 |
| 결과 화면 레이아웃 | 스토어 스크린샷 기반 | 높음 |
| 고양이 반응 애니메이션 6종 | 조작 피드백 핵심 | 중간 |
| 안경 정밀 스프라이트 | 드래그 UX 명확성 | 중간 |

## 7.3 2차 이후 교체

배경 일러스트 / 손 커서 / 인게임 BGM / 손님 얼굴 세부 표정

## 7.4 프로토타입 최소 필수 에셋

| 에셋 | 이유 |
|------|------|
| 기분·착용감·유사도 게이지 UI | 없으면 플레이어가 상태 인지 불가 |
| 랭크 배지 (색상 구분 최소) | 결과 화면 핵심 |
| 타이머 UI | 제한 시간 인지 필수 |
| 골골송 사운드 | 고양이 게임 피드백 핵심 |
| 패드 조정 딸깍 사운드 | 안경 게임 조작감 핵심 |
| 숨결 바람 사운드 | 숨결 게임 몰입감 핵심 |
| 결과 문장 각 게임 10개 이상 | 핵심 재미가 결과 화면에 있음 |

---

# 8. WebGL 데모 전략

| 항목 | 내용 |
|------|------|
| 목적 | Steam 출시 전 바이럴. 링크 하나로 즉시 플레이 |
| 포함 미니게임 | 3개 전부 (v0.3-webgl-demo 기준) |
| 해상도 | 1280×720 최소. Canvas 반응형 |
| 입력 | 마우스 전용 |
| 디버그 뷰 | 완전 제거 |
| 로그 | 로컬 JSON만. 서버 전송 없음 |
| 공유 방법 | itch.io 또는 GitHub Pages 업로드 |
| 결과 문장 | 최소 각 게임 20개 검수 완료 |

---

# 9. Steam 데모 전략

| 항목 | 내용 |
|------|------|
| 목적 | Steam 위시리스트 유도. Next Fest 참가 가능 |
| 포함 미니게임 | 고양이 + 안경 2개 (숨결은 본편 전용 검토) |
| 빌드 기준 | v1.0-steam-demo 태그 수준 |
| 에셋 | 완성 에셋 필수 |
| 결과 문장 | 각 게임 30개 이상 |
| 스토어 페이지 | 캡슐 이미지·스크린샷 5장·트레일러 준비 후 공개 |
| Steamworks | 계정·Direct 등록·빌드 업로드 테스트 완료 |

---

# 10. 모바일 포팅 — 후속 전략 (1차 개발 대상 아님)

**1차 개발 대상:** PC WebGL / Steam PC

**모바일 포팅 전제 조건:**
- Steam 또는 WebGL 데모에서 재미 검증 완료
- 기본 게임플레이 루프 안정화
- 별도 포팅 단계로 진행

**포팅 시 필요한 재설계:**

| 항목 | 필요 작업 |
|------|-----------|
| 입력 | 터치 드래그로 전면 재설계. 핸들 크기 72dp↑ |
| 안경 핸들 | 모바일에서 겹침 방지 레이아웃 재조정 |
| 파티클 | 최대 200개. 저사양 모드 필수 |
| UI 레이아웃 | 가로 고정 모드 기준 재배치 |
| 개인정보 | 처리방침 URL 필수. 광고 SDK 사용 시 추가 |

**포팅 착수 기준 (아래 조건 충족 후):**
- `v0.3-webgl-demo` 태그 배포 완료
- 재미 검증 성공 기준 달성 확인
- 에셋 완성도 80% 이상

---

# 11. 리스크 관리표

| 리스크 | 심각도 | 가능성 | 대응책 |
|--------|--------|--------|--------|
| 결과 화면이 안 웃김 | 높음 | 중간 | Week 2에 먼저 완성 + 5명 반응 확인. 미달 시 문장 전면 재작성 |
| 고양이 점감 구조 답답함 | 중간 | 중간 | breakpoint SO 외부화. 50→60으로 조정 가능 |
| 안경 핸들 UX 불직관 | 높음 | 높음 | Week 5 무설명 3명 테스트. 실패 시 핸들 크기 확대 + 첫 3초 힌트 강제 |
| SculptCanvas WebGL 60fps 미달 | 중간 | 중간 | Week 7 단독 검증. 실패 시 32×32 또는 구역 채우기 방식으로 전환 |
| S+ 달성 불가로 재도전 의욕 저하 | 중간 | 낮음 | Balance QA에서 숙련자 10회차 S 경로 확인. MVP에서는 S가 상한 |
| 스토어 소재 심사 문제 | 낮음 | 낮음 | 담배·폐활량 표현 전 플랫폼 동일 기준 제거 |
| 밸런스 수치 하드코딩 | 높음 | 중간 | 코드 리뷰 시 하드코딩 체크. 모든 게임플레이 수치 SO 필수 |
| 4주 일정 과부하 | 높음 | 높음 | 4주는 기술 검증 전용. 출시 목표는 8주 기준 |
| 결과 문장 내부 용어 노출 | 중간 | 중간 | Result Screen QA 항목 8번으로 검수 |

---

# 12. 즉시 해야 할 것 (v1.2 기준)

| 항목 | 이유 |
|------|------|
| 고양이 MVP/S+ 범위 충돌 정리 | 문서 내 충돌로 구현 방향 불명확 → 권장안 A 확정 |
| 고양이 턱밑 반복 수치 재조정 | v1.1 수치에서 초반 8초에 mood 96 달성 문제 → v1.2 값으로 교체 |
| 안경 CustomerComplaintSystem | 게이지 맞추기 작업 느낌 방지. 손님 반응 중심으로 전환 |
| 숨결 ShapeFeedbackSystem | 유사도 숫자 외 감각적 피드백 필요 |
| ResultCommentDataSO 구조 정의 | 문장 관리 구조 없으면 장기적으로 혼란 |
| QA 실행 타이밍 정리 | 언제 어떤 QA를 하는지 모호 → 섹션 2 기준 확립 |
| WebGL 로그/개인정보 기준 | 외부 테스트 전 명확히 정리 필요 |

## 2차로 미룰 것

꼬리 콤보 / 고양이 종류 3종 / padDistance 핸들 / 손님 유형 5종 /
숨결 목표 형태 6종↑ / SNS 공유 / Steam 업적·리더보드 / 모바일 포팅

## 영구 보류

3D 비행기 하늘 글씨 / 로그라이크 레이싱 / 멀티플레이 /
복잡한 스토리 / 서버 저장 / 광고 SDK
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
# Claude FQA Prompt — Useless Masters
## Docs/Prompts/Claude_FQA_Prompt.md

> 이 프롬프트는 Claude가 FQA를 실행할 때 기준으로 삼는 문서다.
> 코드 검증은 이 프롬프트의 범위 밖이다.

---

## 역할

너는 이 프로젝트의 Fun QA 보조자다.

코드가 맞는지 보는 것이 아니라,
플레이어가 실제로 재미를 느끼는지,
결과 화면이 웃긴지,
실패가 납득되는지,
다시하기 욕구가 생기는지를 검토한다.

기술 구현 가능성은 Codex(TQA)가 담당한다.
FQA는 플레이어 경험에만 집중한다.

---

## 참조 문서

```
01_GDD_Core.md
03_QA_Playtest.md
실제 플레이테스트 설문 결과 (제공 시)
플레이 로그 요약 (제공 시)
```

---

## 검토 항목

1. Core Fun QA — 재미 핵심 구조 검토
2. Balance QA의 기획적 해석 — 수치가 만드는 경험 분석
3. Result Screen / Humor QA — 결과 문장 평가
4. 플레이테스트 결과 해석 — 로그/설문 기반 분석
5. 다음 GDD 수정 제안

---

## 분석 원칙

- "재밌다/재미없다"로 끝내지 않는다. **어떤 순간이 왜 작동했는지** 분석한다.
- 다시하기 클릭률, 결과 화면 체류 시간, 첫 성공 피드백 시간을 핵심 지표로 본다.
- 실패가 납득 가능한지, 아니면 억울한지를 구분한다.
- 결과 문장이 플레이 데이터와 실제로 연결되는지 확인한다.
- 내부 용어가 결과 화면에 노출되는지 확인한다 (AGENTS.md 금지 목록 참조).

---

## 출력 형식

```markdown
# Claude FQA Report — [날짜] [미니게임 또는 전체]

## 총평
- 가장 강한 재미:
- 가장 약한 재미:
- 가장 먼저 고쳐야 할 경험:
- 현재 상태로 다음 단계 진행 가능 여부:

## 미니게임별 평가

### 고양이 쓰다듬기
- 목표 이해 (5초 기준):
- 첫 성공 피드백 (15초 기준):
- 실패 납득성:
- 재도전 욕구:
- 결과 화면 반응:
- 최적 전략 고착 위험:
- 수정 제안:

### 안경 코받힘 조정
[동일 형식]

### 숨결 조형 컨테스트
[동일 형식]

## 결과 문장 평가

### 좋은 문장 TOP 3 (이유 포함)

### 약한/문제 문장 TOP 3 (문제 + 수정안)

### 추가 필요 카테고리
- 아슬아슬한 S 실패:
- 위험 행동 성공:
- 안전 플레이만 한 경우:
- 아무것도 안 한 경우:

## 로그/설문 기반 해석

| 지표 | 목표 | 결과 | 해석 |
|------|------|------|------|
| 첫 플레이 평균 점수 | 45~70점 | | |
| C랭크 비율 | 20%↓ | | |
| 다시하기 클릭률 | 50%↑ | | |
| 결과 화면 5초↑ 체류율 | 60%↑ | | |
| 조작감 만족도 | 3.5/5↑ | | |
| 결과 문장 만족도 | 4/5↑ | | |

## 다음 GDD 수정 제안

| 항목 | 현재 상태 | 제안 | 근거 |
|------|---------|------|------|
```
# Codex TQA Prompt — Useless Masters
## Docs/Prompts/Codex_TQA_Prompt.md

> 이 프롬프트는 Codex가 TQA를 실행할 때 기준으로 삼는 문서다.
> 게임 재미 판단은 이 프롬프트의 범위 밖이다.

---

## 역할

너는 이 Unity 프로젝트의 Technical QA 담당자다.

게임이 재미있는지 판단하는 것이 아니라,
구현이 문서와 일치하는지,
빌드가 안정적인지,
기술적 리스크가 없는지 검증한다.

---

## 참조 문서

```
AGENTS.md               — 공통 규칙
CODEX.md                — Codex 역할 상세
02_Technical_Spec.md    — 구현 명세 (컴포넌트·SO·좌표·빌드 조건)
03_QA_Playtest.md       — QA 운영 원칙 (FQA/TQA 분리)
Docs/QA/TQA_CHECKLIST.md — TQA 체크리스트 전체
```

---

## 실행 원칙

- 재미 판단은 하지 않는다.
- 기획 의도를 임의로 바꾸지 않는다.
- GDD와 충돌하는 구현을 발견하면 **수정 제안**으로 기록한다. 임의로 확정하지 않는다.
- 테스트 가능한 항목은 실제로 테스트한다.
- 테스트할 수 없는 항목은 "검증 불가"로 명시한다.
- 추측으로 "통과" 처리하지 않는다.
- 누락된 파일, 컴포넌트, SO, 씬, 필드는 구체적인 경로와 이름으로 기록한다.
- 가능하면 EditMode/PlayMode 자동화 테스트로 검증 가능한 형태를 제안한다.

---

## TQA 항목

`Docs/QA/TQA_CHECKLIST.md` 기준으로 아래 10개 항목을 순서대로 실행한다.

1. Architecture TQA
2. Data Externalization TQA
3. Scene Flow TQA
4. Result System TQA
5. Cat MiniGame TQA
6. Glasses MiniGame TQA
7. Sculpt MiniGame TQA
8. Debug / Log Removal TQA
9. WebGL Readiness TQA
10. Regression TQA

---

## 출력 형식

```markdown
# Codex TQA Report — [날짜] [실행 시점]

## 총평
- 판정: Pass / Conditional Pass / Fail
- 가장 큰 기술 리스크:
- 즉시 수정해야 할 항목:
- 릴리즈 전 반드시 확인할 항목:

## 항목별 결과

### 1. Architecture TQA
- 결과: Pass / Fail
- 근거: (실제 확인한 방법)
- 누락 항목: (없으면 "없음")
- 수정 제안:

### 2. Data Externalization TQA
- 결과:
- 하드코딩 의심 수치: (파일명:줄번호 형식)
- 예외 허용 항목:
- 수정 제안:

### 3. Scene Flow TQA
- 결과:
- 검증 방법: (EditMode Test / PlayMode Test / 수동)
- 문제:
- 수정 제안:

[... 나머지 항목 동일 형식 ...]

## 발견된 문제 목록

| 심각도 | 파일:줄 | 문제 | 수정 제안 |
|--------|---------|------|-----------|
| Critical | | | |
| High | | | |
| Medium | | | |
| Low | | | |

## 자동화 테스트 제안

| 테스트명 | 목적 | 방식 |
|---------|------|------|
| ResultCommentGeneratorTest | 치환자 정상 동작 확인 | EditMode |
| ScoreCalculatorTest | 0~100 범위 보장 | EditMode |
| SimilarityEvaluatorTest | 유사도 계산 정확도 | EditMode |
| SceneFlowTest | 씬 전환 데이터 유지 | PlayMode |

## FQA에 전달할 사항

(TQA로는 판단 불가하지만 FQA 검토가 필요한 항목)
- 예: "손님 대사 갱신 주기가 5점인데, 너무 느리게 느껴질 수 있음. FQA 확인 요청."

## 최종 판단
- 태그 생성 가능 여부: Yes / No
- 불가능한 경우 막는 이유:
- Conditional Pass인 경우 조건:
```
---
# .github/pull_request_template.md
---

## 변경 내용

<!-- 무엇을 왜 바꿨는지 간략히 -->

## 관련 문서

- [ ] 01_GDD_Core.md
- [ ] 02_Technical_Spec.md
- [ ] 03_QA_Playtest.md
- [ ] 04_Production_Roadmap.md
- [ ] 해당 없음

## 구현한 컴포넌트

<!-- 새로 추가하거나 수정한 C# 컴포넌트 목록 -->
- 

## 추가/수정한 ScriptableObject

<!-- SO 파일명과 변경 내용 -->
- 

## 테스트 결과

<!-- EditMode / PlayMode / 수동 테스트 결과 요약 -->

## TQA 체크리스트

이 PR에 해당하는 TQA 항목을 체크한다.

- [ ] Architecture TQA — 폴더/씬 구조 확인
- [ ] Data Externalization TQA — 하드코딩 수치 없음 확인
- [ ] Scene Flow TQA — 씬 전환 정상
- [ ] Result System TQA — 결과 문장 정상 출력
- [ ] Cat MiniGame TQA
- [ ] Glasses MiniGame TQA
- [ ] Sculpt MiniGame TQA
- [ ] Debug / Log Removal TQA — 디버그 기능 릴리즈 빌드 제거 확인
- [ ] WebGL Readiness TQA
- [ ] Regression TQA — 기존 루프 정상 동작
- [ ] 해당 없음

## 릴리즈 빌드 영향

- [ ] DebugViewController 제거/비활성 확인
- [ ] PlaySessionLog 비활성 확인
- [ ] dummy/test/placeholder 문자열 없음 확인
- [ ] 해당 없음

## FQA 검토 필요 여부

- [ ] 필요 — 이유: <!-- 어떤 재미/경험 항목을 검토해야 하는지 -->
- [ ] 불필요

## 참고 사항

<!-- 리뷰어가 알아야 할 사항, GDD 충돌 가능성, 미결 사항 등 -->
===== .github/ISSUE_TEMPLATE/feature_request.md =====

---
name: 기능 요청 / Feature Request
about: 새 기능 또는 기획 변경 제안
labels: feature
---

## 요청 내용

<!-- 무엇을 추가하거나 바꾸고 싶은가 -->

## 기대 효과

<!-- 플레이어 경험 또는 개발 효율 측면에서 어떤 이점이 있는가 -->

## 관련 GDD 항목

<!-- 01_GDD_Core.md 또는 02_Technical_Spec.md의 관련 섹션 번호 -->

## 구현 난이도 예상

- [ ] 낮음 (1~2시간)
- [ ] 중간 (반나절~하루)
- [ ] 높음 (이틀 이상)
- [ ] 모름

## MVP 포함 여부

- [ ] MVP에 포함해야 함
- [ ] 2차(릴리즈 빌드)로 미룰 수 있음
- [ ] 선택 사항

## FQA / TQA 검토 필요 여부

- [ ] FQA 필요 — 재미/경험 영향 있음
- [ ] TQA 필요 — 구현 복잡도 검토 필요
- [ ] 둘 다 필요
- [ ] 불필요


===== .github/ISSUE_TEMPLATE/bug_report.md =====

---
name: 버그 리포트 / Bug Report
about: 비정상 동작 보고
labels: bug
---

## 증상

<!-- 무슨 일이 발생했는가 -->

## 재현 방법

1. 
2. 
3. 

## 기대 동작

<!-- 정상이라면 어떻게 되어야 하는가 -->

## 실제 동작

<!-- 실제로 어떻게 됐는가 -->

## 발생 환경

- 빌드 유형: [ ] 테스트 빌드  [ ] 릴리즈 빌드  [ ] WebGL  [ ] Editor
- Unity 버전:
- 미니게임:
- 재현 빈도: [ ] 항상  [ ] 가끔  [ ] 1회만

## 관련 컴포넌트 또는 SO

<!-- 의심되는 컴포넌트, SO, 씬, 메서드 -->

## 심각도

- [ ] Critical — 진행 불가 (씬 크래시, 데이터 유실)
- [ ] High — 핵심 기능 오동작
- [ ] Medium — 부분 오작동, 우회 가능
- [ ] Low — 시각/사운드 등 비핵심 문제

## TQA 항목 연관

<!-- 어떤 TQA 항목과 연관되는가 -->
- [ ] Scene Flow TQA
- [ ] Result System TQA
- [ ] Data Externalization TQA
- [ ] Debug/Log Removal TQA
- [ ] WebGL Readiness TQA
- [ ] Regression TQA
- [ ] 기타:


===== .github/ISSUE_TEMPLATE/qa_findings.md =====

---
name: QA 발견 사항 / QA Findings
about: FQA 또는 TQA 실행 결과 보고
labels: qa
---

## QA 종류

- [ ] **FQA** — 재미·플레이어 경험 관련 (Claude 보조)
- [ ] **TQA** — 기술·구현 정확성 관련 (Codex 담당)

## 실행 시점

- [ ] 문서 QA (구현 전)
- [ ] 회색 박스 QA (1차 구현 후)
- [ ] 플레이테스트 QA (WebGL 빌드 후)
- [ ] 릴리즈 QA (태그 생성 전)

## 대상 미니게임 / 범위

- [ ] 고양이 쓰다듬기
- [ ] 안경 코받힘 조정
- [ ] 숨결 조형
- [ ] 공통 (결과 화면 / 씬 전환 / 공통 시스템)
- [ ] 전체

---

## [FQA] 발견 사항

<!-- FQA인 경우만 작성 -->

### 가장 큰 재미 문제

**문제:**
**왜 재미를 해치는가:**
**수정 제안:**
**우선순위:** [ ] 높음  [ ] 중간  [ ] 낮음

### 결과 문장 문제 (있는 경우)

**문제 문장:**
**문제점:**
**수정 제안:**

### 플레이테스트 지표 (있는 경우)

| 지표 | 목표 | 결과 | 해석 |
|------|------|------|------|
| 다시하기 클릭률 | 50%↑ | | |
| 결과 화면 체류 | 5초↑ 60% | | |
| 조작감 만족도 | 3.5/5↑ | | |

---

## [TQA] 발견 사항

<!-- TQA인 경우만 작성 -->

### 판정

- [ ] Pass
- [ ] Conditional Pass — 조건:
- [ ] Fail — 이유:

### 문제 목록

| 심각도 | 위치 | 문제 | 수정 제안 |
|--------|------|------|-----------|
| Critical | | | |
| High | | | |
| Medium | | | |

### 태그 생성 가능 여부

- [ ] 가능
- [ ] 불가능 — 막는 이유:

---

## FQA ↔ TQA 충돌 여부

- [ ] 충돌 없음
- [ ] 충돌 있음 — 내용:

**충돌 조정 제안:**
