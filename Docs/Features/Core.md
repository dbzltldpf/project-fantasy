# Core

## 개요
플레이어·적 등 여러 기능이 공유하는 범용 코드. 특정 기능에 종속되지 않는다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [IState.cs](../../Assets/Project/Scripts/Core/StateMachine/IState.cs) | 상태 인터페이스 (`Enter` / `Tick` / `Exit`) |
| [StateMachine.cs](../../Assets/Project/Scripts/Core/StateMachine/StateMachine.cs) | 제네릭 상태 머신, 상태 전이만 담당 |
| [IDamageable.cs](../../Assets/Project/Scripts/Core/Interfaces/IDamageable.cs) | 피해를 받을 수 있는 대상 (`IsAlive`, `TakeDamage` → `DamageResult`) |
| [IDamageBlocker.cs](../../Assets/Project/Scripts/Core/Interfaces/IDamageBlocker.cs) | 피해 적용 전 방어 여부 판정 (`TryBlock`), Health가 호출 |
| [IDamageReducer.cs](../../Assets/Project/Scripts/Core/Interfaces/IDamageReducer.cs) | 피해 적용 직전 피해량 감소 (`Reduce`, 방어력 등), Health가 호출 |
| [IDamageMultiplier.cs](../../Assets/Project/Scripts/Core/Interfaces/IDamageMultiplier.cs) | 피해 배율 (`GetMultiplier`, 보스 부위 등), Health가 방어력 계산 전에 호출 |
| [IHealthFloor.cs](../../Assets/Project/Scripts/Core/Interfaces/IHealthFloor.cs) | 체력 하한 (`IsActive`일 때 `GetMinHealth(최대 체력)` 아래로 안 내려감, 보스 갑옷 상태), Health가 체력을 깎을 때 적용 |
| [IDamageFilter.cs](../../Assets/Project/Scripts/Core/Interfaces/IDamageFilter.cs) | 피해를 받을지 결정 (`CanReceive`, false면 무시 + `Rejected`), Health가 방어 판정 전에 호출 (적 진영 구역·무기 제한) |
| [DamageType.cs](../../Assets/Project/Scripts/Core/Types/DamageType.cs) | `Physical` / `Magic` (방어력 종류 구분) |
| [DamageResult.cs](../../Assets/Project/Scripts/Core/Types/DamageResult.cs) | `Applied` / `Blocked` / `Ignored`(사망·무적·0 피해) / `Rejected`(피해 필터 거부, "무효") (투사체가 박힐지 튕길지, 히트스톱 여부 등 공격 측 반응 결정) |
| [DamageInfo.cs](../../Assets/Project/Scripts/Core/Types/DamageInfo.cs) | 피해 정보 값 타입 (양, 타격 지점, 방향, 가해자, 종류, 맞은 콜라이더 `HitCollider`, 경직 횟수 `StaggerLimit`), `WithAmount` |
| [TransformExtensions.cs](../../Assets/Project/Scripts/Utils/TransformExtensions.cs) | `FindDeepChild` 하위 계층 이름 탐색 (초기화 전용) |
| [IKillRewardReceiver.cs](../../Assets/Project/Scripts/Core/Interfaces/IKillRewardReceiver.cs) | 처치 보상 수신 (`KillReward`가 호출, 플레이어는 숙련 경험치) |
| [PrefabPool.cs](../../Assets/Project/Scripts/Utils/PrefabPool.cs) | 프리팹별 컴포넌트 풀 `PrefabPool<T>` (투사체·데미지 숫자 공용, 외부 파괴 인스턴스 건너뜀, `SetRoot`로 부모 지정) |
| [PoolContainers.cs](../../Assets/Project/Scripts/Utils/PoolContainers.cs) / [PoolContainerMap.cs](../../Assets/Project/Scripts/Utils/PoolContainerMap.cs) | 풀 인스턴스 정리 폴더 `Pools/분류/프리팹 이름` 생성·캐시 |
| [RendererExtensions.cs](../../Assets/Project/Scripts/Utils/RendererExtensions.cs) | `ApplySharedMaterial` (모델 전체 머티리얼 교체) |
| [FloatRange.cs](../../Assets/Project/Scripts/Utils/FloatRange.cs) / [Editor/FloatRangeDrawer.cs](../../Assets/Project/Scripts/Utils/Editor/FloatRangeDrawer.cs) | 실수 랜덤 범위 (인스펙터 Min / Max 한 줄 표시) |
| [AnimatorPoseHold.cs](../../Assets/Project/Scripts/Utils/AnimatorPoseHold.cs) / [AnimatorExtensions.cs](../../Assets/Project/Scripts/Utils/AnimatorExtensions.cs) | 상태가 지정 시점에 도달하면 Speed 파라미터로 자세 고정 (플레이어·적 공용) / `HasFloatParameter` |
| [SubclassSelectorAttribute.cs](../../Assets/Project/Scripts/Utils/SubclassSelectorAttribute.cs) / [Editor/SubclassSelectorDrawer.cs](../../Assets/Project/Scripts/Utils/Editor/SubclassSelectorDrawer.cs) | `[SerializeReference]` 필드에 파생 타입 선택 드롭다운 (소모품 효과 등) |

## 동작 흐름
### StateMachine\<TState\>
- `Initialize(start)` → 시작 상태 `Enter`
- `ChangeState(next)` → 현재 상태 `Exit` → 다음 상태 `Enter` → `StateChanged` 이벤트
- **같은 상태로 전이하면 재진입**(Exit → Enter)한다. 연속 피격 시 HitState 재시작에 사용.
- `Tick` 도중 `ChangeState`를 호출한 상태는 **바로 `return`** 해야 이후 코드가 실행되지 않는다.

### DamageInfo
- `readonly struct` → GC 할당 없이 전달. `in` 파라미터로 복사 비용 최소화.
- `StaggerLimit`: 근접 무기가 적을 연속 경직시킬 수 있는 횟수. 기본값 `NoStaggerLimit`(0) = 제한 없음 (화살·마법). 생성자 마지막 선택 인자라 기존 호출은 그대로 동작.
- `WithAmount`는 피해량만 바꾸고 나머지 필드(`StaggerLimit` 포함)를 모두 복사한다. 필드를 추가하면 여기도 함께 갱신.

## 주의사항 / 확장 포인트
- 적 AI도 `StateMachine<EnemyStateBase>` 형태로 그대로 재사용한다.
- 복잡한 판단이 필요한 적(보스 등)은 판단 계층만 BT/유틸리티 AI로 두고, 실행은 FSM 상태가 맡는 하이브리드를 권장.
- 상속이 필요 없는 클래스는 `sealed`가 기본 (설계 의도 명시 + devirtualization).

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-09-30 | 최초 작성 (StateMachine, IState, IDamageable, DamageInfo) |
| 2026-10-01 | `IDamageBlocker`, `Utils/TransformExtensions` 추가 |
| 2026-10-02 | `Utils/PrefabPool<T>` 추가 |
| 2026-10-06 | `IDamageReducer`, `DamageType`, `DamageInfo.Type`·`WithAmount`, `Utils/SubclassSelector` 추가 |
| 2026-10-07 | `IKillRewardReceiver`, `Utils/RendererExtensions`, 풀 부모 폴더(`PoolContainers`·`PoolContainerMap`, `PrefabPool.SetRoot`) 추가 |
| 2026-10-08 | `DamageResult`(`IDamageable.TakeDamage` 반환), `Utils/FloatRange`·`AnimatorPoseHold`·`AnimatorExtensions` 추가 |
| 2026-11-05 | `IDamageMultiplier`, `DamageInfo.HitCollider` 추가 |
| 2026-11-17 | `IDamageFilter` 추가 |
| 2026-11-10 | `DamageInfo.StaggerLimit`·`NoStaggerLimit` 추가 |
| 2026-11-30 | `DamageResult.Rejected` 추가 (무효를 무적·사망과 구분) |
| 2026-12-04 | `IHealthFloor` 추가 (체력 하한, 보스 갑옷 상태) |
