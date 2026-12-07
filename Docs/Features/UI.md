# UI

## 개요
조준점, 월드 공간 데미지 숫자·적 체력바, 인벤토리 창·숙련도 창·퀵슬롯 바·플레이어 상태바·HUD. 게임플레이 코드는 UI를 직접 참조하지 않고 이벤트(Presenter/Emitter)로 연결한다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [CrosshairView.cs](../../Assets/Project/Scripts/UI/CrosshairView.cs) | 화면 중앙 조준점: 평소엔 점(`defaultRoot`), 조준 모드엔 조준점(`aimRoot`) 전환(`SetAiming`), 조준점 아래 게이지(`SetDraw`: 활 당김·마법 쿨타임 공용, 채움 비율, 가득 차면 색 변경) |
| [DamageNumberEmitter.cs](../../Assets/Project/Scripts/UI/DamageNumbers/DamageNumberEmitter.cs) | `Health.Damaged`·`Rejected`, `ShieldGuard.GuardBroken`, `BreakablePartManager.PartBroken` 구독 → 스포너에 숫자·무효·가드 파괴·부위 파괴 표시 요청 (허수아비·적 공용, 모두 맞은 지점 기준) |
| [DamageNumberSpawner.cs](../../Assets/Project/Scripts/UI/DamageNumbers/DamageNumberSpawner.cs) | 씬 단위 데미지 숫자 생성·풀링, 겹침 방지 랜덤 오프셋, 글자 표시 공용 `SpawnText`(무효·가드 파괴·부위 파괴, 수명 배율) |
| [DamageNumber.cs](../../Assets/Project/Scripts/UI/DamageNumbers/DamageNumber.cs) | 떠오르며 사라지는 TextMeshPro 숫자·글자(`ShowText`, 수명 배율만큼 길게·천천히), 카메라 방향 빌보드, `SetText`로 GC 없음 |
| [Inventory/](../../Assets/Project/Scripts/UI/Inventory/) | 인벤토리 창, 아이템 칸, 우클릭 메뉴, 드래그 고스트, 능력치 비교 문구 ([Inventory](Inventory.md)) |
| [HUD/](../../Assets/Project/Scripts/UI/HUD/) | 상태바(`StatusBarView`: 체력·자원 공용, 수치, 낮으면 깜빡임), 퀵슬롯 바, 화살 수, 줍기 안내, 안내 문구(여러 줄 동시 표시), 목표 표시(`ObjectiveView`, [Objective](Objective.md)) |
| [Mastery/](../../Assets/Project/Scripts/UI/Mastery/) | 숙련도 창(K)·줄 ([Mastery](Mastery.md)) |
| [Title/TitleView.cs](../../Assets/Project/Scripts/UI/Title/TitleView.cs) / [Ending/EndingView.cs](../../Assets/Project/Scripts/UI/Ending/EndingView.cs) | 타이틀(시작·종료), 엔딩(플레이 시간·쓰러진 횟수·타이틀로) 패널 ([Flow](Flow.md)) |
| [HUD/NarrationView.cs](../../Assets/Project/Scripts/UI/HUD/NarrationView.cs) | 내레이션 자막 표시·숨김 (재생 순서·시간은 `NarrationPlayer`, [Narration](Narration.md)) |
| [Pause/PauseMenuView.cs](../../Assets/Project/Scripts/UI/Pause/PauseMenuView.cs) | 일시정지 패널 표시/숨김(`Show`·`Hide`·`IsOpen`), 테스트 패널 표시 여부(`showDevPanel`). 일시정지 로직은 `PausePresenter` ([Player](Player.md)). 조작표(`ControlsPanel`)는 Root 아래 UI만 (코드 없음) |
| [Settings/SettingsDropdownView.cs](../../Assets/Project/Scripts/UI/Settings/SettingsDropdownView.cs) | 일시정지 메뉴의 설정 드롭다운(프레임 제한·화면 모드) 표시·선택 알림 (적용·저장은 `FrameRateSettings`·`DisplayModeSettings`, [Settings](Settings.md)) |
| [Settings/SettingsSliderView.cs](../../Assets/Project/Scripts/UI/Settings/SettingsSliderView.cs) | 일시정지 메뉴의 볼륨 슬라이더·퍼센트 표시, 변경 알림 (적용·저장은 `VolumeSettings`, [Settings](Settings.md)) |
| [Dev/DevPanelView.cs](../../Assets/Project/Scripts/UI/Dev/DevPanelView.cs) | 테스트 버튼 클릭 → `CommandChosen` 알림, 배속 글자 ([Dev](Dev.md)) |
| [Enemy/EnemyHealthBarView.cs](../../Assets/Project/Scripts/UI/Enemy/EnemyHealthBarView.cs) | 적 머리 위 월드 공간 체력바 표시·빌보드 (표시 규칙은 `EnemyHealthBarPresenter`, [Enemy](Enemy.md)) |
| [Common/BarFill.cs](../../Assets/Project/Scripts/UI/Common/BarFill.cs) | 3조각 바 채움: `SetRatio`(양 끝 유지, 숙련 경험치) / `SetMaskedRatio`(마스크로 잘림, 체력·자원) |
| [Editor/InventoryUIBuilder.cs](../../Assets/Project/Scripts/UI/Editor/InventoryUIBuilder.cs) | 인벤토리 UI 계층 일괄 생성 메뉴 |
| [Editor/MasteryUIBuilder.cs](../../Assets/Project/Scripts/UI/Editor/MasteryUIBuilder.cs) | 숙련도 창 생성 메뉴 (Kenney 3조각 경험치 바, 줄 프리팹은 없을 때만 생성) |
| [Editor/PlayerStatusUIBuilder.cs](../../Assets/Project/Scripts/UI/Editor/PlayerStatusUIBuilder.cs) | `Tools → ProjectFantasy → Create Player Status UI`: 하단 중앙(퀵슬롯 위) 상태바, PlayerHudPresenter 연결 |
| [Editor/EnemyHealthBarBuilder.cs](../../Assets/Project/Scripts/UI/Editor/EnemyHealthBarBuilder.cs) | `Tools → ProjectFantasy → Create Enemy Health Bar Prefab` |
| [Editor/UIPresenterSetup.cs](../../Assets/Project/Scripts/UI/Editor/UIPresenterSetup.cs) | `Tools → ProjectFantasy → Gather UI Presenters`: Presenter를 Canvas 아래 `UI Presenters` 한 곳으로 모음 (UI 빌더가 먼저 호출, 다시 생성해도 연결 유지) |
| [Editor/UIBuilderUtility.cs](../../Assets/Project/Scripts/UI/Editor/UIBuilderUtility.cs) | UI 빌더 공용 생성·배치 함수, Kenney 3조각 바(`CreateCappedBar`)·체력 바(`CreateMaskedBar`: 어두운 배경 + 마스크 채움) |

## 동작 흐름
```
조준: PlayerController.AimViewChanged → PlayerAimPresenter → CrosshairView.SetAiming / ThirdPersonCamera.SetAiming
게이지: PlayerAimPresenter.LateUpdate (조준 중만) → 활 당김 중이면 Draw 비율, 마법 쿨타임 중이면 ReadyRatio, 아니면 숨김 → CrosshairView.SetDraw
아이템: Inventory·QuickSlots·IItemActions 변경 → PlayerMenuPresenter / PlayerHudPresenter → InventoryWindow · QuickSlotBarView · AmmoCounterView · NoticeView
숙련: WeaponMastery.ExperienceGained·LevelChanged → MasteryWindow(해당 줄만) · PlayerHudPresenter → NoticeView
피해: Health.Damaged → DamageNumberEmitter → DamageNumberSpawner.Spawn(피해량, 타격 지점) → DamageNumber (수명 후 풀 반환)
무효: Health.Rejected → DamageNumberEmitter → DamageNumberSpawner.SpawnImmune(타격 지점) → DamageNumber.ShowText("무효")
가드 파괴: ShieldGuard.GuardBroken → DamageNumberEmitter → DamageNumberSpawner.SpawnGuardBreak(타격 지점) → ShowText("가드 파괴")
부위 파괴: BreakablePartManager.PartBroken → DamageNumberEmitter → DamageNumberSpawner.SpawnPartBreak(부위 이름, 부위 중심) → ShowText("○○ 파괴!", 수명 2.5배)
목표: ObjectiveTracker.StepCompleted·Changed → ObjectivePresenter → ObjectiveView (단계 완료 연출 후 다음 목표)
화면 전환: TitleView·EndingView 버튼 / StageDirector.AllStagesCleared → GameFlowPresenter ([Flow](Flow.md))
내레이션: StageDirector.GoToStage · PartBreakNarration · GameFlowPresenter(엔딩) → NarrationPlayer.Play → NarrationView.Show / Hide ([Narration](Narration.md))
일시정지: PlayerInputHandler.PausePressed → PausePresenter → PauseMenuView.Show / Hide
테스트: DevPanelView.CommandChosen → DevCommands ([Dev](Dev.md))
설정: SettingsDropdownView.Selected → FrameRateSettings / DisplayModeSettings (드롭다운별) ([Settings](Settings.md))
      SettingsSliderView.Changed → VolumeSettings (채널별)
체력: Health.HealthChanged → PlayerHudPresenter → StatusBarView (플레이어) / EnemyHealthBarPresenter → EnemyHealthBarView (적)
```

## 데이터 파라미터
| 컴포넌트 | 필드 | 기본값 | 의미 |
|---|---|---|---|
| DamageNumber | lifetime / riseSpeed | 0.8 / 1.5 | 표시 시간 / 상승 속도 |
| DamageNumber | alphaOverLifetime / scaleOverLifetime | 1→0 / 1 | 수명 비율별 투명도·크기 커브 |
| DamageNumberSpawner | damageColor | 흰색 | 숫자 색 |
| DamageNumberSpawner | immuneText / immuneColor | `무효` / 회색 | 피해 거부(적 진영 구역 밖 공격) 시 글자·색 |
| DamageNumberSpawner | guardBreakText / guardBreakColor | `가드 파괴` / 주황 | 양손검으로 가드를 깼을 때 글자·색 |
| DamageNumberSpawner | partBreakFormat / partBreakColor / partBreakLifetimeScale | `{0} 파괴!` / 빨강 / 2.5 | 부위 파괴 글자 형식({0} = 부위 이름)·색·수명 배율 (수명이 길어진 만큼 상승 속도는 나눠 같은 높이까지만 오름) |
| DamageNumberSpawner | textRaise | 0.3 | 글자를 같은 타격의 데미지 숫자보다 위로 올리는 높이 (m) |
| DamageNumberSpawner | spawnOffset / randomHorizontalRadius | (0, 0.3, 0) / 0.3 | 타격 지점 기준 위치, 겹침 방지 반경 |
| DamageNumberSpawner | poolRoot | 비움 | 숫자 부모 (비우면 `Pools/DamageNumbers/프리팹 이름`) |
| StatusBarView | warningThreshold / blinkSpeed / minBlinkAlpha | 0.3 / 2 / 0.35 | 깜빡임 시작 비율 / 속도 / 가장 흐린 알파 |
| StatusBarView | valueFormat | `{0} / {1}` | 수치 문구 |
| EnemyHealthBarPresenter | hideDelay | 4 | 전투 종료 후 유지 시간 |
| DamageNumberEmitter | spawner | 자동 탐색 | 비우면 씬에서 최초 1회 탐색 |
| CrosshairView | drawingColor / fullColor | 연노랑 / 노랑 | 당기는 중 / 가득 당김 게이지 색 |

## 에디터 설정
1. `Window → TextMeshPro → Import TMP Essential Resources` (최초 1회)
2. **데미지 숫자 프리팹**(`DamageText`): TextMeshPro(3D, UI 아님) + `DamageNumber` → 씬 오브젝트 `DamageNumberSpawner`에 연결
   - 폰트 Black Han Sans, TMP 컴포넌트의 **Material Preset**을 `BlackHanSans-Regular Atlas Material - Overlay`(셰이더 `TextMeshPro/Distance Field Overlay`)로 지정 → 줌 상태에서도 적 몸에 가려지지 않음. MeshRenderer 머티리얼을 바꾸면 TMP가 덮어써서 적용되지 않는다.
3. **조준점**: Canvas(Screen Space Overlay) 중앙 `CrosshairView` → 자식 Default Root(작은 점)·Aim Root(조준점)·Draw Gauge(Image Type Filled, Radial 360) 연결 → `PlayerAimPresenter`에 연결
4. **피격 대상**: `Health` 오브젝트에 `DamageNumberEmitter` 추가 (허수아비는 [Combat](Combat.md)의 `TrainingDummy` 참고)
5. **플레이어 상태바**: Create Inventory UI 이후 `Tools → ProjectFantasy → Create Player Status UI` (다시 만들어도 Presenter 연결 유지)
6. **적 체력바**: `Tools → ProjectFantasy → Create Enemy Health Bar Prefab` → 적 프리팹 자식으로 배치
7. **조작표**: `PauseMenuWindow / Root` 아래 `ControlsPanel`(Image + Vertical Layout Group + Content Size Fitter 가로·세로 Preferred, 오른쪽 위 앵커) → 줄마다 `Row`(Horizontal Layout Group) + 키·동작 TMP(Layout Element Preferred Width 250). Root 밖에 두면 플레이 중에도 보인다.
8. **Canvas Scaler**: Scale With Screen Size, Reference 1920 x 1080, Match 0.5 (창모드 1280x720에서도 하단 HUD가 잘리지 않음)

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-10-02 | 최초 작성 (조준점, 데미지 숫자) |
| 2026-10-06 | 인벤토리 창·퀵슬롯 바·화살 수·줍기 안내·안내 문구, UI 빌더 메뉴, 한글 폰트(Pretendard 기본, Black Han Sans 제목, MaruBuri 대화) |
| 2026-10-07 | 숙련도 창(K)·UI 빌더, Presenter를 `UI Presenters` 오브젝트로 분리, 아이템 칸 티어 표시, 안내 문구 여러 줄, 데미지 숫자 풀 부모 폴더 |
| 2026-10-07 | 플레이어 상태바(하단 중앙, 체력 수치·저체력 깜빡임, 자원 줄 자리), 적 머리 위 체력바(어두운 배경 + 마스크 채움), `BarFill`·3조각 바 생성 공용화 |
| 2026-11-11 | HUD 목표 표시(`ObjectiveView`: 문구·진행도, 단계 완료 색 연출, 전체 완료 문구) |
| 2026-11-17 | 데미지 숫자 "무효" 글자 (`Health.Rejected`, 적 진영 구역 밖 공격) |
| 2026-11-18 | 목표 진행도 표시 여부(`ObjectiveView.Show`·`PlayCompleted`의 `showProgress`, 도착 목표는 숫자 숨김) |
| 2026-11-19 | 일시정지 메뉴(`PauseMenuView`, ESC로만 열고 닫음), 테스트 패널(`DevPanelView`) |
| 2026-11-19 | 내레이션 자막(`NarrationView`, 상단 중앙, MaruBuri) |
| 2026-11-19 | 타이틀(`TitleView`)·엔딩(`EndingView`) 패널 |
| 2026-11-23 | 일시정지 메뉴에 프레임 제한 드롭다운(`FrameRateDropdownView`, DevPanel 밖) |
| 2026-11-25 | 일시정지 메뉴 조작표(`ControlsPanel`, 레이아웃만), Pretendard-Regular 아틀라스 2048 (두 번째 아틀라스·SubMesh 방지) |
| 2026-11-25 | 기본 조준점(평소 점·조준 모드 조준점), 활 당김 게이지(`CrosshairView.SetDraw`), 설정 드롭다운 공용 View(`SettingsDropdownView`, 화면 모드 추가), Canvas Scaler 1920x1080 |
| 2026-11-30 | 조준점 게이지에 마법 쿨타임 표시, "가드 파괴" 글자(`SpawnGuardBreak`, 글자 표시 공용 `SpawnText`, `textRaise`) |
| 2026-12-04 | 데미지 숫자를 항상 맞은 지점에 표시, Black Han Sans + Overlay 머티리얼(가려짐 방지), "○○ 파괴!" 글자(`SpawnPartBreak`, 수명 배율 `partBreakLifetimeScale`) |
| 2026-12-07 | 일시정지 메뉴 볼륨 슬라이더(`VolumePanel`, `SettingsSliderView`) |
