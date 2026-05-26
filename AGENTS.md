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
