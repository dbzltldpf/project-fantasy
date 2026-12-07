# Dev

## 개요
통플레이 테스트용 도구. ESC 일시정지 메뉴 안의 테스트 패널 버튼으로 이전·다음 스테이지 이동, 플레이어 무적, 현재 스테이지 적 전멸·강타, 플레이어 즉사, 배속 순환, 타이틀로 나가기(씬 다시 로드)를 실행한다. 제출 빌드에서도 켜 둔다. 받은 사람이 원하는 장면을 바로 확인할 수 있게 일부러 넣은 것이며, 사용법은 [README](../../README.md#테스트-메뉴)에 있다.

버튼(View)은 명령 이름만 알리고, 실행은 `DevCommands`가 Stage·Combat·Player를 호출해 처리한다. 다른 기능은 Dev를 모른다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [Dev/DevCommand.cs](../../Assets/Project/Scripts/Dev/DevCommand.cs) | 명령 종류 enum (`PreviousStage`, `NextStage`, `ToggleInvincible`, `KillStageEnemies`, `HeavyHitStageEnemies`, `KillPlayer`, `CycleGameSpeed`, `Exit`) |
| [Dev/DevCommands.cs](../../Assets/Project/Scripts/Dev/DevCommands.cs) | `CommandChosen` 구독 → 명령 실행, 실행 후 일시정지 해제 (배속·종료 제외) |
| [UI/Dev/DevPanelView.cs](../../Assets/Project/Scripts/UI/Dev/DevPanelView.cs) | 버튼 7개 클릭 → `CommandChosen(DevCommand)` 알림, 배속 글자 표시(`SetSpeedLabel`) |

연동: [Stage](Stage.md) `StageDirector.GoToStage`·`CurrentStageIndex`·`StageCount`·`CurrentGroup`, [Combat](Combat.md) `Health.Kill`·`IsTestInvincible`, [Player](Player.md) `PausePresenter.Resume`·`GameSpeed`, [Flow](Flow.md) `GameFlowPresenter.RestartToTitle`.

## 동작 흐름
```
버튼 클릭 → DevPanelView.CommandChosen(명령) → DevCommands.HandleCommand
  PreviousStage    → 첫 스테이지가 아니면 StageDirector.GoToStage(현재 - 1)
  NextStage        → 마지막 스테이지가 아니면 StageDirector.GoToStage(현재 + 1)
  ToggleInvincible → 플레이어 Health.IsTestInvincible 반전
  KillStageEnemies → CurrentGroup 아래 켜진 Health 전부 Kill
  HeavyHitStageEnemies → CurrentGroup 아래 켜진 Health에 최대 체력만큼 TakeDamage (공격자 없음)
  KillPlayer       → 플레이어 Health.Kill (무적 무시) (사망 → 스테이지 재시작)
  CycleGameSpeed   → x1 → x2 → x0.5 순환, PausePresenter.GameSpeed 변경, 배속 글자 갱신
  Exit             → GameFlowPresenter.RestartToTitle (씬 다시 로드) → Resume 없이 종료
  → (배속·종료 제외) PausePresenter.Resume
```
- 전멸·즉사는 `Health.Kill`을 쓴다. 막기·방어력·무적을 거치지 않고 `Died`를 그대로 발생시켜 처치 목표·재시작이 평소처럼 진행된다.
- 강타는 `Kill`이 아니라 실제 피해(`TakeDamage`)라 배율·방어력·**체력 하한**을 그대로 거친다. 보스는 부위가 안 부서졌으면 반피에서 멈춰 갑옷 안내·힌트 아웃라인을 바로 확인할 수 있다 ([Part Break](PartBreak.md)). 공격자(`Instigator`)가 없으므로 진영 구역·무기 제한 필터는 통과한다.
- 테스트 무적(`IsTestInvincible`)은 회피 무적(`SetInvincible`)과 값을 나눈다. 같은 값을 쓰면 회피가 끝나거나 부활(`RestoreFull`)할 때 풀린다.
- 배속은 일시정지 중에 `Time.timeScale`을 바꾸지 않고 `GameSpeed`만 바꾼다. 재개할 때 반영된다.
- 종료는 `Resume`을 부르지 않는다. `LoadScene`은 프레임 끝에 로드되므로 그 사이 `Resume`이 `Time.timeScale`을 배속 값으로 되돌려 새 씬에 남는다.
- `GetComponentsInChildren`은 꺼진 오브젝트를 건너뛰므로 리스폰 대기 중인 적은 대상에서 빠진다.

## 데이터 파라미터
| 대상 | 필드 | 의미 |
|---|---|---|
| DevCommands | devPanelView / stageDirector / pausePresenter / playerHealth / gameFlowPresenter | 버튼 패널 / 스테이지 이동 / 일시정지 해제·배속 / 무적·즉사 대상 / 타이틀 복귀 |
| DevCommands | SpeedSteps (코드 상수) | 배속 순서 1 → 2 → 0.5 |
| DevPanelView | previousStage / nextStage / toggleInvincible / killStageEnemies / heavyHitStageEnemies / killPlayer / cycleGameSpeed / exit | 각 버튼 (OnClick은 비움, 코드에서 연결) |
| DevPanelView | speedLabel | 배속 버튼 글자 (초기 `배속 x1`) |

## 에디터 설정
1. 일시정지 패널(`PauseMenuWindow`의 Root) 아래 `DevPanel` + `DevPanelView`, 자식으로 `Button - TextMeshPro` 8개
2. `DevPanelView`에 버튼 8개와 배속 버튼 텍스트 연결
3. 빈 오브젝트 `DevCommands` + `DevCommands` → DevPanel / Stage / PausePresenter / 플레이어 Health / GameFlow 연결
4. `PauseMenuView` → Dev Panel 연결, Show Dev Panel 켬

## 주의사항 / 확장 포인트
- 테스트 버튼을 숨기려면 `PauseMenuView`의 `Show Dev Panel`을 끈다 (Development Build 여부와 무관).
- 명령 추가: enum 값 추가 → `DevPanelView`에 버튼 필드·연결 한 줄 → `DevCommands` switch에 메서드 하나.

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-11-19 | 최초 작성: 일시정지 메뉴 안 테스트 패널(다음 스테이지·무적·적 전멸·즉사·배속) |
| 2026-11-25 | 이전 스테이지, 종료(타이틀로, 씬 다시 로드) 버튼 |
| 2026-12-04 | 적 강타 버튼(`HeavyHitStageEnemies`: 최대 체력만큼 실제 피해, 보스 반피 하한 테스트) |
| 2026-12-07 | 테스트 무적을 회피 무적과 분리(`Health.IsTestInvincible`), 제출 빌드에서도 테스트 패널 유지 |
