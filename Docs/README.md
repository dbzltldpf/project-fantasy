# Project Fantasy 기능 문서

젤다의 전설(3D 오픈월드)을 레퍼런스로 한 액션 어드벤처. 기능이 추가/변경될 때마다 해당 문서와 아래 변경 이력을 함께 갱신한다.

## 목차
| 문서 | 내용 |
|---|---|
| [Core](Features/Core.md) | 상태 머신, 피해/방어 인터페이스, 유틸 등 공용 코드 |
| [Player](Features/Player.md) | 플레이어 입력·이동·회피·애니메이션·상태(FSM)·가드 |
| [Combat](Features/Combat.md) | 체력·방어, 액션 타임라인(프레임 이벤트), 칼날 궤적 판정, 히트스톱, 콤보/피격 데이터, 이펙트 풀링, 처치 보상 |
| [Weapon](Features/Weapon.md) | 무기·보조 장비 데이터, 손 소켓 장착, 티어(외형 아우라·테두리 발광)·등급·능력치, 보조 장비 규칙, 애니메이션 마스크 임포트 |
| [Mastery](Features/Mastery.md) | 무기 종류별 숙련도(알비온식), 처치 경험치, 티어 장착 조건, 숙련 보너스, 숙련도 창(K) |
| [Enemy](Features/Enemy.md) | 적 4종(근접 Minion·Warrior, 사격 Rogue, 시전 Mage), 전투 방식 드롭다운: 감지·추격·공격·막기·반격·귀환, 무기별 경직 규칙, 적별 허용 무기(무기 제한), 플레이어 기준 이동 속도, 진영 구역, 스폰·리스폰, 드랍, 머리 위 체력바, 애니메이터 생성 |
| [Part Break](Features/PartBreak.md) | 보스 부위 파괴: 맞은 부위 판별, 체력 비율 내구도·피해 배율, 갑옷 상태 체력 하한(반피), 부위 모델 제거·방패 상실, 파괴 이펙트·히트스톱·글자, 안내 내레이션·힌트 아웃라인, 그로기(앉기), 귀환·리스폰 시 복구 |
| [Inventory](Features/Inventory.md) | 아이템·장비 개체, 가방·퀵슬롯, 줍기·버리기·사용, 실시간 인벤토리 창, 등급·랜덤 능력치 |
| [Ranged Combat](Features/RangedCombat.md) | 활·석궁 조준·발사·장전, 화살 수량, 포물선 투사체·경로 미리보기 |
| [Magic](Features/Magic.md) | Wand 직선 마법탄, Staff 지면 범위 마법, 쿨타임, 마법서 배율 |
| [Objective](Features/Objective.md) | 스토리 목표 진행, 처치·도착 목표(`IsMatch`), 진행도 집계, HUD 목표 표시·단계 완료 연출 |
| [World](Features/World.md) | 장소 SO·도착 트리거·전역 알림, 열고 닫히는 게이트(불투명 벽 / 반투명 문), 적 진영 울타리(Splines 배치) |
| [Stage](Features/Stage.md) | 맵·게이트 재사용 5스테이지 진행: 스테이지 목록에서 목표 자동 생성, 클리어 시 게이트 개방, 진입 시 순간이동·다음 적 그룹, 사망 시 현재 스테이지 재시작 |
| [Flow](Features/Flow.md) | 한 씬 타이틀·엔딩 화면 전환, 엔딩 내레이션, 플레이 기록(시간·쓰러진 횟수), 화면별 입력 차단 |
| [Narration](Features/Narration.md) | 자막형 내레이션(화자 없음, 시간 정지 없음), 스테이지 인트로, 보스전 안내, 엔딩 |
| [Settings](Features/Settings.md) | 플레이어 설정: 프레임 제한·화면 모드·볼륨(전체·배경음·효과음), 일시정지 메뉴에서 변경, PlayerPrefs 저장 |
| [Dev](Features/Dev.md) | 테스트 패널(일시정지 메뉴 안): 이전·다음 스테이지·무적·적 전멸·적 강타·즉사·배속·타이틀로 |
| [Camera](Features/Camera.md) | 3인칭 오빗 카메라, 휠 줌, 조준 숄더뷰 |
| [Audio](Features/Audio.md) | 효과음·BGM: SoundData·SoundPlayer(풀), 이벤트 구독 Emitter(피격·공격·부위 파괴·플레이어 행동·게이트·창), 액션 타임라인 소리 트랙, MainMixer |
| [UI](Features/UI.md) | 조준점, 데미지 숫자, 인벤토리·숙련도 창, 퀵슬롯 바·플레이어 상태바·HUD, 적 체력바, 일시정지 메뉴 |
| [인스펙터 설정 가이드](InspectorGuide.md) | 에셋·컴포넌트별 필드 역할과 넣을 값, 새 무기 만들기 체크리스트 |
| [Git 워크플로우](GitWorkflow.md) | 브랜치·커밋 규칙, `/feature-start` `/push` `/feature-finish` |

## 스크립트 폴더 구조
기능별 폴더가 기본이며, 여러 기능이 공유하는 범용 코드만 `Core`/`Utils`에 둔다.
```
Assets/Project/Scripts/
├─ Core/          StateMachine/, Interfaces/, Types/
├─ Player/        PlayerController, Input, Motor, Animator, Loadout, RangedWeapon, AmmoVisual, MagicCaster, ItemHandler, Interactor, MasteryRewarder, Presenters(Aim/Menu/Hud/Pause), States/, Data/
├─ Combat/        Health, ShieldGuard, MeleeAttacker, HitColliderUtility, WeaponTrace, HitStop, RangedAttacker, TrainingDummy, KillReward, Action/(Events/, Editor/), Projectile/, Effects/(Editor/), Data/
├─ Weapon/        WeaponType, EquipHand, EquipmentVisual, IWeaponWielder, Data/, Editor/
├─ Items/         ItemInstance, WorldItem, ItemNotice, Data/, Effects/, Grade/, Stats/, Tier/, Loot/, Editor/
├─ InventorySystem/  Inventory, ItemStack, QuickSlots, IItemActions, EquipRequirement, Data/
├─ Mastery/       MasteryType, MasteryMapping, WeaponMastery, Data/
├─ Magic/         SpellCaster, GroundTargeting, Data/
├─ CameraSystem/  ThirdPersonCamera, Data/
├─ UI/            CrosshairView, Common/, DamageNumbers/, Inventory/, HUD/(Narration 포함), Mastery/, Enemy/, Pause/, Settings/, Dev/, Title/, Ending/, Editor/
├─ Objective/     ObjectiveData(Kill/Reach), ObjectiveTracker, ObjectivePresenter
├─ World/         LocationData, LocationEvents, LocationTrigger, AreaGate
├─ Stage/         StageDirector
├─ Dev/           DevCommand, DevCommands
├─ Narration/     NarrationPlayer, Data/
├─ Flow/          GameFlowPresenter, PlayRecord
├─ Settings/      FrameRateSettings, DisplayModeSettings, VolumeSettings, Data/
├─ Audio/         SoundData, SoundPlayer, Health·Attack·PartBreak·Player·Gate·WindowSoundEmitter
├─ Enemy/         EnemyController, EnemyEvents, Navigator, Perception, Animator, Loadout, Loot, Spawner, Territory, HealthBarPresenter, Combat/, PartBreak/, States/, Data/, Editor/
└─ Utils/         TransformExtensions, RendererExtensions, AnimatorExtensions, AnimatorPoseHold, FloatRange, PrefabPool, PoolContainers, PoolContainerMap, SubclassSelectorAttribute, Editor/
```
오디오 믹서는 `Assets/Project/Audio/MainMixer`, 소리 데이터는 `Data/Audio/`. 셰이더는 `Assets/Project/Shaders/` (`WeaponOutline`, 보스 부위 아웃라인은 같은 셰이더의 `Materials/Effects/PartBreakOutline`).

## 네임스페이스
`ProjectFantasy.Core` · `ProjectFantasy.Player` · `ProjectFantasy.Combat` · `ProjectFantasy.Weapon` · `ProjectFantasy.Items` · `ProjectFantasy.InventorySystem` · `ProjectFantasy.Mastery` · `ProjectFantasy.Enemy` · `ProjectFantasy.Objective` · `ProjectFantasy.World` · `ProjectFantasy.Stage` · `ProjectFantasy.Dev` · `ProjectFantasy.Narration` · `ProjectFantasy.Flow` · `ProjectFantasy.Settings` · `ProjectFantasy.Audio` · `ProjectFantasy.Magic` · `ProjectFantasy.CameraSystem` · `ProjectFantasy.UI` · `ProjectFantasy.Utils`
(에디터 전용: `CombatEditor` · `WeaponEditor` · `ItemsEditor` · `EnemyEditor` · `UIEditor` · `UtilsEditor`)

## 변경 이력
| 날짜 | 문서 | 내용 |
|---|---|---|
| 2026-09-30 | Core, Player, Combat, Camera | 1단계: 이동·점프·3단 콤보·피격/사망·3인칭 카메라 구현 |
| 2026-09-30 | Player | 기본 걷기 / 달리기 버튼 시 달리기로 변경, 애니메이터 상태 누락 검증 추가 |
| 2026-09-30 | GitWorkflow | Git 브랜치/커밋 규칙 및 자동화 커맨드 추가 |
| 2026-09-30 | GitWorkflow | 브랜치 번호 제거(`feature/기능명`), 릴리즈는 SemVer 태그로 구분 |
| 2026-10-01 | Weapon, Combat, Player, Core | 2단계: 무기 장착·교체, 무기 종류별 콤보/대기 모션, 방패 가드, 데미지 배율, 콤보 입력 예약 |
| 2026-10-01 | Weapon | Wand/Staff/Bow/Crossbow 추가, 쥐는 손·보조 손 점유, 보조 장비(방패/마법서) 규칙, WeaponSocketMask 임포트 절차 |
| 2026-10-02 | RangedCombat, Magic, UI, Camera, Combat, Player, Weapon, Core | 3단계: 원거리 전투(조준·발사·장전·투사체·경로 미리보기), 마법(직선 마법탄·지면 범위), 숄더뷰, 조준점, 데미지 숫자, 훈련용 허수아비, 이펙트 풀링, 클립 Root 설정 |
| 2026-10-02 | Combat, Player, Weapon | 액션 타임라인 Phase 1: 프레임 단위 ActionData·이벤트, 칼날 궤적 판정, 히트스톱, 재생 속도 배율, 초 단위 AttackStep 제거 |
| 2026-10-02 | Combat, Weapon | 액션 타임라인 Phase 2: Action Timeline 에디터 창(트랙 드래그 편집, 프레임 스크럽, Scene 뷰 자세·칼날 궤적 미리보기) |
| 2026-10-06 | Inventory, Weapon, Player, Combat, RangedCombat, Magic, Camera, UI, Core, InspectorGuide | 인벤토리(가방·퀵슬롯·줍기·사용·실시간 창), 장비 개체·등급·랜덤 능력치, 방패 방어력, 보조 장비 규칙, 휠 줌, 인스펙터 정리(무기 인스펙터·툴팁·입력 에셋·애니메이션 데이터), 인스펙터 가이드 |
| 2026-10-07 | Mastery, Weapon, Inventory, Player, Combat, RangedCombat, Magic, UI, Core, InspectorGuide | 무기 숙련도(종류별 레벨·처치 경험치·티어 장착 조건·보너스·숙련도 창 K·테스트 옵션), 장비 티어 T1~T5(접두어·배율·불씨 아우라·테두리 발광), 처치 보상, UI Presenters 분리, 풀 부모 폴더(`Pools/…`) |
| 2026-10-07 | Enemy, Combat, Inventory, UI, Player, Magic, InspectorGuide | 근접 적 2종(감지·추격·공격·막기·반격·귀환·리스폰), 드랍 표, 적 머리 위 체력바·플레이어 상태바, 애니메이터·체력바·상태바 생성 메뉴, 레이어 마스크 설정 원칙 |
| 2026-10-07 | Weapon, Inventory, Mastery, InspectorGuide | 티어를 0부터로 변경 (T0~T4, 기존 데이터 값 이전) |
| 2026-10-08 | Enemy, Combat, Core, RangedCombat, Magic, Player, InspectorGuide | 원거리·마법 적(Rogue·Mage), 적 전투 방식 전략 패턴, 중력 보정 사격, 근접 콤보 무작위 횟수, 조준 자세 고정 공용화, 방패에 막힌 화살 미부착(`DamageResult`), 범위 값 Min/Max, 이펙트 색 변환 도구 |
| 2026-11-05 | PartBreak, Enemy, Combat, Core, InspectorGuide | 보스 부위 파괴: 맞은 콜라이더 전달·대상별 가장 가까운 콜라이더 선택, 부위 피해 배율(`IDamageMultiplier`), 부위 내구도·파괴 이벤트·피해 로그, 귀환·리스폰 시 부위 복구(`CombatReset`), 파괴 부위 아웃라인 번쩍임 |
| 2026-11-06 | PartBreak, Enemy, InspectorGuide | 부위 파괴 그로기, 부위 내구도를 최대 체력 비율로 변경 |
| 2026-11-10 | Enemy, Combat, Weapon, Core, InspectorGuide | 무기별 경직 규칙(근접은 무기별 횟수 후 면역, 화살·마법은 항상 경직, 경직 후 반격 지연), 칼날 판정 두께만 늘리기(양 끝 당김), 경직 0.7초·넉백 거리 축소 |
| 2026-11-11 | PartBreak | 보스 최대 체력 120 → 600 |
| 2026-11-13 | Player, Combat, InspectorGuide | 회피: 4방향 회피·회피 중 무적(`Health` 강제 무적)·쿨타임, 가드·조준 중 회피 후 우클릭 유지 시 복귀 |
| 2026-11-11 | Objective, Enemy, UI, InspectorGuide | 목표 시스템: 목표 단계·챕터 SO, 적 처치 전역 알림(`EnemyEvents`), 트래커·프레젠터, HUD 목표 표시, 단계 완료 색 연출 후 다음 목표 |
| 2026-11-17 | Enemy, Player, InspectorGuide | 적 귀환 속도 분리·귀환 중 무적·즉시 가속, 달리기 모션 속도 동기화, 적 속도를 플레이어 이동 데이터 기준으로 계산, 플레이어 속도 표기 수정 |
| 2026-11-17 | Player, Enemy, InspectorGuide | 달리기 모션 전환 속도를 걷기~달리기 속도 비율로 자동 계산, 걷기·달리기 재생 속도를 이동 속도에 맞춤(`LocomotionSpeed`, 플레이어 조준 걷기 포함) |
| 2026-11-17 | Enemy, Combat, Core, UI, InspectorGuide | 적 진영 구역(`EnemyTerritory`): 구역 안 대상만 감지·이탈 시 귀환·구역 밖 공격 무효(`IDamageFilter`, "무효" 표시), 발견 지점으로 귀환 후 원래 방향으로 돌아섬 |
| 2026-11-18 | World, Objective, RangedCombat, UI, InspectorGuide | 트리거·이벤트: 장소 도착 알림(`LocationTrigger`·`LocationEvents`), 목표 추상화(처치·도착 목표, `IsMatch`), 목표 완료 시 구역 개방(`AreaGate`·`ObjectiveGateOpener`), 목표별 진행도 표시 여부, 박히지 않는 표면(`NonStickSurface`) |
| 2026-11-18 | Enemy, Weapon, Player, Combat, Core, InspectorGuide | 적 무기 제한: 적마다 허용 무기(`allowedWeapons`, 비우면 모두), 다른 무기 공격 "무효"(`IWeaponWielder`), 적 4종 무기 지정, 목표 문구에 무기 표기 |
| 2026-11-19 | Stage, World, Objective, Enemy, Player, Camera, InspectorGuide | 스테이지 진행: 맵·게이트 재사용 5스테이지(`StageDirector`), 목표 목록 자동 생성(`ObjectiveTracker.Begin`, `ObjectiveSequence` 제거), 게이트 닫기·반투명 열림 문·반복 진입 알림, 순간이동(`PlayerMotor.Teleport`·`SnapToTarget`), 스포너 리스폰 여부, Warrior 반격 제거·보스 반격 0.3 |
| 2026-11-19 | Combat, Player, InspectorGuide | 공격 후딜레이 캔슬 구간(`CancelWindowEvent`): 회피 최우선·이동은 이어 갈 콤보가 없을 때, 방향키 유지 연타 시 콤보 유지, 플레이어 공격 액션 8개에 구간 추가 |
| 2026-11-19 | Stage, Player, Enemy, Objective, InspectorGuide | 사망 시 스테이지 재시작: 대기 후 PlayerSpawn에서 부활(`PlayerController.Revive`), 미클리어 스테이지면 적 초기화(`EnemySpawner.ResetEnemies`)·목표 진행 초기화(`RestartStep`) |
| 2026-11-19 | Dev, Stage, Player, UI, Combat, Objective, InspectorGuide | 테스트 도구: ESC 일시정지 메뉴(`PausePresenter`·`PauseMenuView`), 테스트 패널(`DevPanelView`·`DevCommands`: 다음 스테이지·무적·적 전멸·즉사·배속), `StageDirector.GoToStage`, `ObjectiveTracker.Begin` 시작 인덱스, `Health.Kill`, 일시정지 중 Tab·K 무시 |
| 2026-11-19 | Narration, Stage, UI, InspectorGuide | 자막형 내레이션(`NarrationData`·`NarrationPlayer`·`NarrationView`), 스테이지 인트로 5종, 게이트 진입을 `GoToStage`로 통합 |
| 2026-11-19 | Flow, Stage, UI, InspectorGuide | 타이틀·엔딩: 한 씬 화면 전환(`GameFlowPresenter`), 플레이 기록(`PlayRecord`), 자동 시작 제거, 보스 클리어 후 게이트 진입 시 엔딩(`AllStagesCleared`) |
| 2026-11-23 | Settings, UI, Combat, Enemy, Magic, Narration, InspectorGuide | 빌드·통플레이 튜닝: 프레임 제한 설정(`FrameRateSettings`, 일시정지 메뉴 드롭다운), 양손검 가드 파괴(`ShieldGuard`), 적 드랍 제거·시작 화살 60, Warrior 방어력 10, Staff 범위 마법 빠르게, 인트로 문구 정리, 렌더링 Forward·PC VSync·라이트 베이크·빌드 씬 Main |
| 2026-11-25 | Settings, UI, Dev, Flow, RangedCombat, Player, Combat, Weapon, InspectorGuide | 빌드 전 다듬기: 화면 모드 설정(창모드 1280x720·Alt+Enter 차단·Canvas Scaler), 기본 조준점, 근접 공격 카메라 방향, 석궁 장전 취소(이동·회피·무기 교체)·데미지 상향, 활 당기기(게이지·속도·데미지), 착탄 마커, 조준 머리 디더 페이드, 화살 뼈 박힘, 플레이어 피격 경직 0.45, 테스트 패널 이전 스테이지·타이틀로(씬 다시 로드) |
| 2026-11-25 | Weapon, Player, Inventory, UI, Narration, Flow, InspectorGuide | 플레이 안내: 맨손 마법서 장착 허용, 장비 설명 문구, 일시정지 메뉴 조작표, 인벤토리 키 I, 방패·마법책 인트로 안내, 한글 폰트 아틀라스 2048 |
| 2026-11-27 | Audio(신규), Combat, RangedCombat, Magic, Enemy, World, Player, InspectorGuide | 사운드: SoundData·SoundPlayer(풀)·MainMixer(SFX/BGM), 피격·막기·가드 파괴·사망·휘두르기(SoundEvent)·발사·명중·시전·부위 파괴·활 당기기·장전 완료·장비 교체·줍기·게이트·인벤토리 소리, BGM 루프, Mage 공격 간격 완화 |
| 2026-11-30 | Core, Combat, RangedCombat, Enemy, Magic, Player, UI, Audio, InspectorGuide | 피드백: 마법 쿨타임 게이지·거부음, "가드 파괴" 글자·맞은 지점 소리, 무효(`DamageResult.Rejected`) 시 화살 튕김·히트스톱 생략·"툭" 소리 통일 |
| 2026-12-04 | PartBreak, Narration, Flow, World, Enemy, Combat, Core, RangedCombat, Camera, UI, Audio, Dev, InspectorGuide | 보스 부위 파괴 강조·엔딩: 갑옷 상태 체력 하한(`IHealthFloor`, 반피)·부위 모델 제거·방패 상실·파괴 이펙트·히트스톱·"○○ 파괴!" 글자·갑옷 피격음, 안내 내레이션·힌트 아웃라인, 그로기 앉기, 데미지 숫자 맞은 지점·Overlay 머티리얼, 근접 화살 발사 보정(조준선 위 발사), 엔딩 내레이션(`NarrationPlayer.Finished`), 적 진영 울타리(Splines)·NavMesh Build Height Mesh, 테스트 패널 적 강타, 보스 정강이 히트박스 보강 |
| 2026-12-07 | Settings, Audio, UI, InspectorGuide | 볼륨 설정: 일시정지 메뉴 슬라이더(전체·배경음·효과음, `VolumeSettings`·`SettingsSliderView`), 믹서 볼륨 노출, BGM 균형을 `Music` 소스 볼륨으로 이동 |
| 2026-12-07 | World, Stage, Enemy, InspectorGuide | 진영 울타리 개선: 점프로 넘을 수 없는 높은 모델로 교체, 클리어 시 게이트 쪽 출구 개방(`Stage.exitFence`), 입구·출구 정렬, NavMesh 다시 Bake |
| 2026-12-07 | Enemy, InspectorGuide | 점프·울타리 밀착 시 추적이 끊기던 진영 구역 확대, 적이 멈추기 직전 회전 오류 수정 |
| 2026-12-07 | Camera, RangedCombat, InspectorGuide | 조준 시야 개선: 조준 카메라를 뒤·오른쪽으로 이동(머리가 조준점을 가리지 않게), 활·양손 석궁 발사 지점 조정, 벽 앞에서 줌할 때 카메라가 앞으로 튀던 문제 수정 |
| 2026-12-07 | README, Dev, Mastery, Settings, InspectorGuide | 제출 준비: 게임 이름·아이콘, README(실행·테스트 메뉴·조작법), 테스트 무적 유지(`Health.IsTestInvincible`), 숙련도 성장 속도 조정, 첫 실행 해상도 수정 |
| 2026-12-08 | Combat, Player, Weapon, Enemy, InspectorGuide | 한손검 콤보 개선: 새 대각선 베기 추가, 베는 방향이 번갈아 이어지도록 순서 변경, 이동 키를 누르고 공격하면 콤보가 빨라지던 문제 수정 |
| 2026-12-09 | PartBreak, InspectorGuide | 보스 왼팔 파괴 시 팔은 남기고 방패만 떨어뜨림 (박힌 화살이 떠 보이던 문제 해결, 부서진 팔에 1.5배 피해 유지) |
