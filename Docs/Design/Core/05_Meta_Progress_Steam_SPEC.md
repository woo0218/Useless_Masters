# 05_Meta_Progress_Steam_SPEC.md
## 공통 진행도 UI와 Steam 업적 연동 기획

## 1. 목적

모든 미니게임은 플레이 중 “지금 판이 얼마나 진행됐는지”와 “이 미니게임을 얼마나 수집/달성했는지”를 낮은 방해도로 보여주는 공통 UI를 가진다.

단, 각 미니게임의 핵심 추론 재미를 해치는 내부 상태 게이지는 노출하지 않는다.

예:

- 고양이 쓰다듬기: 기분값, 정확한 성공 수치, 현재 부위명은 숨긴다.
- 공통 HUD: 남은 시간 기반 진행률, 반응 도감 달성도만 보여준다.

## 2. 공통 진행도 HUD

공통 HUD는 각 미니게임 화면 좌측 상단에 작게 표시한다.

| 요소 | 의미 | 노출 여부 |
|---|---|---|
| 이번 판 진행률 | 제한 시간 또는 단계 진행 | 노출 |
| 미니게임 달성도 | 도감/칭호/과제 수집률 | 노출 |
| 현재 목표 힌트 | 짧은 상태 문구 | 선택 |
| 내부 성공/실패 수치 | 밸런스용 변수 | 금지 |
| 캐릭터 기분/정답 수치 | 추론 대상 | 금지 |

UI 톤:

- 크림/주황 계열의 낮은 대비
- 작고 둥근 패널
- 게임별 메인 화면을 가리지 않음
- 숫자 최적화 게임처럼 보이지 않도록 보조 정보 수준으로 유지

## 3. 미니게임별 연결 방식

각 미니게임은 `IMiniGameProgressSource`를 구현한 어댑터를 제공한다.

공통 HUD는 미니게임 내부 구현을 알지 않고 다음 값만 읽는다.

| 값 | 설명 |
|---|---|
| `SessionProgress01` | 0~1 사이 이번 판 진행률 |
| `MasteryProgress01` | 0~1 사이 수집/달성률 |
| `SessionLabel` | 예: 이번 판 32초 |
| `MasteryLabel` | 예: 집사 노트 4/15 |
| `StatusLabel` | 예: 진행 상황 |

고양이 게임 MVP 연결:

- `CatPettingProgressSource`가 `CatPettingGameManager`를 읽는다.
- 이번 판 진행률은 `1 - TimeRemaining / SessionDuration`으로 계산한다.
- 달성도는 고양이별 반응 도감 해금 수 / 전체 반응 수로 계산한다.
- 기분값, 만족도, 부위명, 점수는 HUD에 표시하지 않는다.

## 4. Steam ID 연결 방향

Steam 정식 빌드에서는 Steamworks 계정의 고유 ID를 플랫폼 사용자 ID로 사용한다.

구현 원칙:

- 게임 내부 저장 키는 `GameProfileService.ActiveProfileId`를 기준으로 분리한다.
- Steam이 준비되지 않은 WebGL/에디터에서는 `local` 사용자로 동작한다.
- Steam 사용자 ID는 UI에 불필요하게 노출하지 않는다.
- 업적/스탯은 게임 내부 이벤트에서 직접 Steam API를 호출하지 않고, 공통 `AchievementProgressService`를 통해 요청한다.
- Steam 초기화가 완료되기 전 저장을 읽으면 `local` 프로필로 분리되므로, Steam PC 빌드에서는 미니게임 진입 전 플랫폼 초기화를 먼저 끝내야 한다.
- 플레이 중 프로필이 바뀌면 진행도 키가 갈라질 수 있으므로, Steam PC 빌드에서는 게임 씬 진입 전에 플랫폼 사용자 확정을 끝낸다.

Steamworks 연동 시 필요한 흐름:

1. Steam API 초기화
2. 현재 사용자 Steam ID 확인
3. 현재 업적/스탯 상태가 사용 가능해질 때까지 플랫폼 클라이언트 준비 대기
4. 스탯 준비 콜백 또는 동등한 준비 완료 지점에서 `AchievementProgressService.NotifyClientReady()` 호출
5. 게임 이벤트 발생 시 `AchievementProgressService.Unlock` 또는 `SetStat` 요청
6. 플랫폼 어댑터 내부에서 `SetAchievement`, `SetStat`, `StoreStats` 처리

주의:

- Steamworks 문서에서는 `RequestCurrentStats`가 더 이상 게임 세션 시작 시 필수는 아니라고 표시되어 있지만, 동시에 stats/achievement 함수 호출은 초기 상태 수신 후 진행해야 한다는 설명이 남아 있다.
- 따라서 게임 코드는 `RequestCurrentStats` 호출 여부에 의존하지 않고, Steam 어댑터의 `IsReady`와 `NotifyClientReady()`를 기준으로 업적/스탯 전송 시점을 통제한다.

로컬/에디터 처리:

- `NullAchievementPlatformClient`는 로컬 no-op 플랫폼으로 즉시 준비 상태를 반환한다.
- 실제 Steam 클라이언트는 `RequestCurrentStats` 완료 전까지 준비되지 않은 상태를 반환한다.
- 준비 전 발생한 업적/스탯 요청은 `AchievementProgressService`가 pending으로 보관하고, `NotifyClientReady()` 이후 한 번에 flush한다.
- Steam 미연결 빌드에서 로컬 업적 로그는 개발 확인용이며, 실제 플랫폼 업적 달성과 동일하게 취급하지 않는다.

구조 리스크와 대응:

| 리스크 | 대응 |
|---|---|
| Steam SDK 미연결 환경에서 컴파일 오류 | Steam 직접 참조 금지. `IAchievementPlatformClient` 어댑터 뒤로 숨김 |
| 같은 업적 반복 전송 | `AchievementProgressService`에서 런타임 중복 요청 방지 |
| Steam 준비 전 업적/스탯 요청 손실 | 준비 전 요청은 pending 큐에 저장하고, 준비 완료 후 flush |
| 유저별 로컬 진행도 섞임 | 저장 키에 `GameProfileService.ActiveProfileId` 포함 |
| 프로필 전환 중 저장 키 변경 | Steam PC 빌드는 부트스트랩에서 사용자 확정 후 미니게임 진입 |
| Steam 초기화 전 로컬 키 사용 | Steam 빌드에서는 부트스트랩 씬에서 플랫폼 초기화 후 게임 진입 |
| PlayerPrefs 용량/변조 가능성 | MVP/데모용 로컬 캐시로만 사용. 정식은 별도 저장/Steam Cloud 검토 |
| HUD 중복 생성 | 공통 HUD는 재빌드 시 생성 자식 UI를 먼저 제거 |

## 5. 업적/달성도 매핑

업적은 미니게임 내부 반응 도감과 1:1로 전부 연결하지 않는다.

권장:

- 핵심 업적: 각 미니게임 5~8개
- 전체 컬렉션 업적: 미니게임 누적 달성도 기반
- 고난도 업적: S+ 또는 특수 반응 조건 기반

고양이 게임 후보:

| 업적 ID | 조건 |
|---|---|
| `CAT_FIRST_PURR` | 첫 골골송 발견 |
| `CAT_REACTION_COLLECTOR_10` | 고양이 반응 10개 해금 |
| `CAT_BELLY_SURVIVOR` | 배 0.6초 성공 |
| `CAT_FIRST_S_RANK` | S 랭크 최초 달성 |
| `CAT_FIRST_S_PLUS` | S+ 랭크 최초 달성 |

## 6. 구현 상태

현재 구현:

- `IMiniGameProgressSource`
- `MiniGameProgressSnapshot`
- `MiniGameProgressHudView`
- `CatPettingProgressSource`
- `AchievementProgressService`
- `IAchievementPlatformClient`
- `NullAchievementPlatformClient`
- `GameProfileService`
- 프로필 ID 기반 `CatProgressStore` 키 분리
- 업적 런타임 중복 요청 방지
- 업적/스탯 pending 큐
- 플랫폼 준비 완료 후 pending flush

아직 미구현:

- Steamworks.NET 패키지 연결
- 실제 Steam API 클라이언트
- Steam App ID별 업적 ID 확정
- Steamworks 파트너 페이지 업적 등록
- 클라우드 저장 연동
- Steam 초기화 부트스트랩 씬
- PlayerPrefs 대체 저장소 또는 Steam Cloud 저장 정책
- 실제 Steam 준비 콜백에서 `AchievementProgressService.NotifyClientReady()` 호출

## 7. TQA 체크포인트

1. 공통 HUD가 각 미니게임의 숨겨진 핵심 수치를 노출하지 않는가?
2. 고양이 게임에서 기분값/만족도/현재 부위명이 HUD에 나오지 않는가?
3. HUD가 고양이, 손 커서, 주요 반응을 가리지 않는가?
4. Steam 미연결 환경에서도 게임이 정상 동작하는가?
5. 업적 요청이 플랫폼 어댑터를 통해서만 발생하는가?
6. Steam 사용자 ID가 결과 화면이나 플레이 화면에 불필요하게 노출되지 않는가?
7. WebGL 빌드에서 Steam API 코드가 직접 참조되어 컴파일 오류를 만들지 않는가?
8. Steam 클라이언트가 준비되기 전 발생한 업적/스탯 요청이 손실되지 않는가?
9. Steam 준비 완료 후 pending 요청이 중복 없이 한 번만 flush되는가?
10. 고양이 진행도 저장 키가 현재 프로필 ID로 분리되는가?
