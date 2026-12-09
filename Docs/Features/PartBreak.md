# Part Break (보스 부위 파괴)

## 개요
보스 몸을 부위(머리·몸통·왼팔)로 나눠 **맞은 부위마다 내구도**를 따로 깎는다. 내구도는 보스 최대 체력의 비율로 정해진다.
부위가 하나도 안 부서진 동안(갑옷 상태)은 **체력이 절반 아래로 내려가지 않아** 부위 파괴가 처치 조건이 된다. 체력이 하한에 닿으면 내레이션이 부위를 부수라고 알려 주고, 안 부서진 부위의 아웃라인이 깜빡인다.
부위가 부서지면 투구·망토가 사라지고(왼팔은 방패만 떨어뜨리고 팔은 남음), 폭발 이펙트·히트스톱·"○○ 파괴!" 글자·소리가 나며, 보스가 주저앉아 그로기에 빠진다. 왼팔이 부서지면 방패도 잃는다. 귀환·리스폰 시 모든 부위가 복구된다.
피해는 기존 전투 흐름(`Health`)을 그대로 쓰고, 부위 시스템은 `IDamageMultiplier`(배율)·`IHealthFloor`(체력 하한)·`Health.Damaged`(내구도) 세 지점에만 연결된다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [Enemy/PartBreak/BreakablePart.cs](../../Assets/Project/Scripts/Enemy/PartBreak/BreakablePart.cs) | 부위 하나의 정의(이름, 히트박스 콜라이더, 파괴 시 숨길 렌더러, 힌트 렌더러, 내구도 비율, 평소/파괴 배율, 방패 상실 여부)와 실행 중 내구도. `ApplyDamage`(이번 피해로 막 파괴되면 true), `ResetState(최대 체력)`, `CurrentMultiplier`, `GetCenter`(히트박스 중심) |
| [Enemy/PartBreak/BreakablePartManager.cs](../../Assets/Project/Scripts/Enemy/PartBreak/BreakablePartManager.cs) | 콜라이더 → 부위 사전, `IDamageMultiplier`(맞은 부위 배율), `IHealthFloor`(갑옷 상태 체력 하한), `Health.Damaged`로 내구도 감소, 가드 파괴 시 방패 부위 피해, `PartBroken`·`ArmorBlocked` 이벤트, `CombatReset` 시 전 부위 복구, 부위 피해 로그(에디터/개발 빌드) |
| [Enemy/PartBreak/BrokenPartVisual.cs](../../Assets/Project/Scripts/Enemy/PartBreak/BrokenPartVisual.cs) | `PartBroken`: 부위 렌더러 숨김, `CombatReset`: 다시 표시 |
| [Enemy/PartBreak/PartBreakShieldLoss.cs](../../Assets/Project/Scripts/Enemy/PartBreak/PartBreakShieldLoss.cs) | 방패 상실 부위가 부서지면 `EnemyLoadout.RemoveShield`, `CombatReset` 시 `RestoreShield` |
| [Enemy/PartBreak/PartBreakEffect.cs](../../Assets/Project/Scripts/Enemy/PartBreak/PartBreakEffect.cs) | `PartBroken`: 부위 중심에서 폭발 이펙트(`EffectPool`) + 보스 히트스톱 |
| [Enemy/PartBreak/PartBreakNarration.cs](../../Assets/Project/Scripts/Enemy/PartBreak/PartBreakNarration.cs) | `ArmorBlocked`·첫 `PartBroken` 시 안내 내레이션 (전투당 1회씩) |
| [Enemy/PartBreak/BrokenPartOutline.cs](../../Assets/Project/Scripts/Enemy/PartBreak/BrokenPartOutline.cs) | 힌트 아웃라인: `ArmorBlocked`부터 안 부서진 부위의 힌트 렌더러를 깜빡임, 첫 파괴·`CombatReset` 시 끔 |
| [Enemy/PartBreak/PartBreakGroggy.cs](../../Assets/Project/Scripts/Enemy/PartBreak/PartBreakGroggy.cs) | `PartBroken`: `EnemyController.StartGroggy`로 그로기 요청 |
| [Enemy/States/EnemyGroggyState.cs](../../Assets/Project/Scripts/Enemy/States/EnemyGroggyState.cs) | 주저앉기(Down) → 시간 종료 → 일어서기(Recover) → 전투 복귀, 맞아도 경직 없음 |
| [Core/Interfaces/IHealthFloor.cs](../../Assets/Project/Scripts/Core/Interfaces/IHealthFloor.cs) | 체력 하한 (`IsActive`, `GetMinHealth`), Health가 체력을 깎을 때 적용 ([Core](Core.md)) |
| [Core/Interfaces/IDamageMultiplier.cs](../../Assets/Project/Scripts/Core/Interfaces/IDamageMultiplier.cs) | 피해 배율 (`GetMultiplier`), Health가 방어력 계산 전에 호출 ([Core](Core.md)) |
| [Combat/HitColliderUtility.cs](../../Assets/Project/Scripts/Combat/HitColliderUtility.cs) | 근접·범위 판정에서 대상별로 공격 기준점에 가장 가까운 콜라이더 선택 ([Combat](Combat.md)) |
| [Materials/Effects/PartBreakOutline.mat](../../Assets/Project/Materials/Effects/PartBreakOutline.mat) | `WeaponOutline` 셰이더 복제 머티리얼 (두께 `_Width` 0.02m, 맥동 없음) |
| [Art/Prefabs/Effects/PartBreakExplosion.prefab](../../Assets/Project/Art/Prefabs/Effects/PartBreakExplosion.prefab) | 파괴 폭발 이펙트 (Looping 끈 Variant) |

연동: [UI](UI.md) `DamageNumberEmitter`("○○ 파괴!"), [Audio](Audio.md) `PartBreakSoundEmitter`(파괴음)·`HealthSoundEmitter`(갑옷 상태 피격음), [Narration](Narration.md).

## 동작 흐름
### 맞은 부위 찾기
```
근접(MeleeAttacker) : 칼날 샘플 지점에 가장 가까운 콜라이더
범위 마법(SpellCaster): 범위 중심에 가장 가까운 콜라이더      → DamageInfo.HitCollider
투사체(Projectile)  : 레이캐스트에 맞은 콜라이더 그대로
```
- 보스는 루트 캡슐 없이 **뼈 아래 히트박스**(Head, Chest, LowerArm_L/R, LowerLeg_L/R)로만 맞는다. 사망 시 `EnemyController`가 자식 콜라이더까지 끈다.
- 정강이 히트박스는 세로 캡슐 + 앞쪽 가로 캡슐 2개로 덮는다 (발 앞쪽을 때려도 맞게).
- 부위가 아닌 히트박스(오른팔·다리)는 체력만 깎는다.

### 피해 적용
```
Health.TakeDamage
 ├─ IDamageBlocker.TryBlock → 막힘
 ├─ IDamageMultiplier.GetMultiplier → 맞은 부위의 배율 (파괴 전 normal / 파괴 후 broken, 부위 아님 = 1)
 ├─ IDamageReducer.Reduce → 방어력
 ├─ IHealthFloor: 갑옷 상태(IsActive)면 체력이 GetMinHealth 아래로 내려가지 않음
 └─ Damaged(최종 피해)
      └─ BreakablePartManager.HandleDamaged
           ├─ DamageHitPart
           │    ├─ 가드 파괴와 같은 프레임 → 무시 (방패 부위가 이미 받음)
           │    ├─ HitCollider 없음 / 부위 아님 → 무시
           │    └─ DamagePart → ApplyDamage(최종 피해), 막 파괴됨 → brokenCount++ → PartBroken(부위)   ← 파괴 순간 1회만
           └─ NotifyArmorBlockedOnce: 갑옷 상태이고 체력이 하한 이하 → ArmorBlocked   ← 전투당 1회

ShieldGuard.GuardBroken(양손검 가드 파괴) → removesShield 부위에 같은 피해 (방패를 깨면 왼팔도 깎임)
```
- 내구도는 **배율·방어력이 적용된 최종 피해**만큼 깎인다. 하한에 막혀 체력이 안 깎여도 `Damaged`는 그대로 나가므로 부위 내구도는 계속 깎인다.
- 최대 내구도 = `최대 체력 × 비율`(반올림, 최소 1). 체력은 `EnemyController.Awake`에서 정해지므로 `ResetState`에서 계산한다.
- 현재 `Warrior_Boss` 최대 체력 600, 하한 비율 0.5(300) → 머리 48 · 몸통 90 · 왼팔(표시 이름 "방패") 60 (비율 0.08 / 0.15 / 0.1, 파괴 배율 1.5)
- 배율은 매 타격마다 `IsBroken`을 새로 확인하므로 파괴 직후부터 자동으로 바뀐다.
- `ArmorBlocked` 알림은 `DamageHitPart` 뒤에서 확인한다. 부위가 아닌 곳을 맞아도 하한에 닿으면 알린다.

### 파괴 연출
```
PartBroken(부위)
 ├─ BrokenPartVisual    : 부위 렌더러 끄기 (투구·망토가 사라짐, 왼팔은 렌더러 없음)
 ├─ PartBreakShieldLoss : removesShield면 방패 모델 숨김 + 막기 끔
 ├─ PartBreakEffect     : 부위 중심에 PartBreakExplosion(OneShot) + HitStop 0.15초
 ├─ DamageNumberEmitter : "○○ 파괴!" 글자 (수명 2.5배, [UI](UI.md))
 ├─ PartBreakSoundEmitter: 부위 중심에서 파괴음 ([Audio](Audio.md))
 ├─ PartBreakNarration  : 첫 파괴만 "부위가 부서졌다!" 내레이션
 ├─ BrokenPartOutline   : 힌트 깜빡임 끔
 └─ PartBreakGroggy     : 그로기
```
- 부위 중심은 `BreakablePart.GetCenter`(첫 히트박스 bounds 중심, 없으면 보스 위치)로 이펙트·글자·소리가 같은 곳에서 난다.
- 각 연출은 `PartBroken`을 구독하는 별도 컴포넌트라 하나를 빼도 나머지는 그대로 동작한다.

### 힌트 아웃라인 (BrokenPartOutline)
```
Awake        : 부위마다 HintRenderers에 아웃라인 머티리얼 슬롯 추가(1회) → 슬롯 인덱스 저장 → 검정(보이지 않음)
ArmorBlocked : isHinting = true
Update       : isHinting일 때만, 안 부서진 부위 아웃라인을 검정 ↔ hintColor로 PingPong
PartBroken / CombatReset : isHinting = false → 전 부위 검정
```
- **파괴 렌더러와 힌트 렌더러를 나눈다.** 부서져 사라지는 건 투구·망토뿐이지만, 맞혀야 하는 곳(콜라이더)은 머리·몸통·왼팔이라 힌트는 머리+투구, 몸통+망토, 왼팔에 그린다. 힌트 렌더러를 비우면 파괴 렌더러를 쓴다.
- 아웃라인 셰이더는 가산 혼합이라 **검정 = 보이지 않음**, 밝기(HDR 색)로 강약을 준다. 알파는 쓰지 않는다.
- 색은 `MaterialPropertyBlock` + 슬롯 인덱스로 아웃라인 슬롯에만 적용 (머티리얼 복사본 생성 없음).

### 안내 내레이션 (PartBreakNarration)
| 시점 | 에셋 | 문구 |
|---|---|---|
| 스테이지 인트로 | `Boss` | "드디어 대장이다." / "몸통·머리·왼팔 중 한 곳이라도 부숴야 끝까지 몰아붙일 수 있다." / "망토, 투구, 방패 든 왼팔을 노려라!" |
| 체력이 하한에 막힘 | `Boss_ArmorBlocked` | "더는 안 먹힌다! 몸통·머리·왼팔 중 하나를 부숴라!" |
| 첫 부위 파괴 | `Boss_ArmorBroken` | "부위가 부서졌다! 이제 끝까지 몰아붙여라!" |
- 목표 문구(`Kill_Boss_1`)도 "부위를 부숴 해골 대장 처치"로 조건을 보여 준다.

### 그로기
```
PartBroken → PartBreakGroggy → EnemyController.StartGroggy(시간)
 ├─ 사망 / 이미 그로기 → 무시 (시간이 늘어나거나 다시 시작하지 않음)
 └─ EnemyGroggyState
      Down    : 공격·이동 정지, Sit_Floor_Idle로 groggyCrossFade(0.25초) 블렌딩 → 시간 동안 앉아 있음
      Recover : Idle로 groggyRecoverCrossFade(0.4초) 블렌딩(일어서기) → 끝나면 전투 복귀
```
- 그로기 중에는 피해만 받고 경직되지 않는다 (`EnemyController.HandleDamaged`가 `SpawnState`와 같이 제외). 그래서 `Damaged` 구독 순서와 관계없이 파괴 타격 후 상태는 그로기다.
- `EnemyController`는 부위 파괴를 모르고, 시간만 받는 `StartGroggy`를 공개한다.
- 앉기·일어서기는 별도 클립 없이 크로스페이드 시간으로 표현한다.

### 초기화 (귀환·리스폰)
- `EnemyController.ResetCombat` 끝에서 `CombatReset` 이벤트 → 매니저는 전 부위 `ResetState`·파괴 수·하한 알림 초기화, 모델 다시 표시, 방패 복구, 힌트 끔, 파괴 내레이션 다시 가능.
- `ResetCombat`은 스폰·리스폰(`Spawn`)과 귀환(`EnemyReturnState`) 두 경로에서 호출되므로 둘 다 부위가 복구된다.
- 모든 스폰 경로(씬 배치 `Start`, 스포너 `Instantiate`, 리스폰 `SetActive(true)`)가 구독(`OnEnable`) 이후 `Spawn`을 호출하므로 별도 초기화가 필요 없다.

## 에디터 설정
1. 보스 프리팹 루트(= `Health`·`EnemyController`가 있는 오브젝트)에 `BreakablePartManager`, `BrokenPartVisual`, `PartBreakShieldLoss`, `PartBreakEffect`, `PartBreakNarration`, `BrokenPartOutline`, `PartBreakGroggy` 추가 (`PartBreakEffect`는 `HitStop` 필요).
2. 뼈 아래에 부위별 히트박스 콜라이더 배치 (루트 캡슐은 제거).
3. `BreakablePartManager` → **Breakable Parts**에 부위마다 이름·콜라이더·렌더러·힌트 렌더러·내구도 비율·배율·방패 상실 지정.
   - 렌더러는 부서져 사라질 메시 (KayKit Skeleton: 투구·망토, 왼팔은 비움), 힌트 렌더러는 맞혀야 할 메시 (`Head`+투구, `Body`+망토, `ArmLeft`).
   - 한 콜라이더를 여러 부위에 넣으면 첫 부위만 쓰고 경고를 띄운다.
4. `BrokenPartOutline` → **Outline Material** = `PartBreakOutline`, 힌트 색(HDR)·깜빡임 속도 조정.
5. `PartBreakEffect` → **Break Effect Prefab** = `PartBreakExplosion` (원본 이펙트에서 Looping 끈 Variant).
6. `PartBreakNarration` → `Boss_ArmorBlocked`·`Boss_ArmorBroken` 연결 (Narration Player는 비우면 씬에서 탐색).

| 컴포넌트 | 필드 | 기본값 | 하는 일 |
|---|---|---|---|
| BreakablePartManager | Log Part Damage | true | 부위 피해 로그 (`[보스] 머리 -12 (36/48) → 파괴!`, 에디터/개발 빌드) |
| BreakablePartManager | Armored Health Ratio | 0.5 | 부위가 하나도 안 부서졌을 때 체력 하한 (최대 체력 대비) |
| BreakablePartManager | Breakable Parts | — | 부위 목록 (Display Name, Colliders, Renderers, Hint Renderers, Durability Ratio, Normal / Broken Multiplier, Removes Shield) |
| BrokenPartOutline | Outline Material | — | 힌트 렌더러에 덧씌울 아웃라인 머티리얼 |
| BrokenPartOutline | Hint Color / Blink Speed | 빨강(HDR) / 2 | 힌트 아웃라인 색 / 초당 깜빡임 속도 |
| PartBreakEffect | Break Effect Prefab / Break Hit Stop Duration | — / 0.15 | 파괴 이펙트 / 파괴 순간 보스 애니메이션 정지 시간 (초) |
| PartBreakNarration | Armor Blocked / Armor Broken Narration | — | 하한에 막혔을 때 / 첫 파괴 시 내레이션 |
| PartBreakGroggy | Groggy Duration | 3 | 부위 파괴 시 그로기 시간 (초) |

## 주의사항 / 확장 포인트
- `WeaponOutline.mat`은 무기 티어 테두리와 공유하므로 보스용 값은 `PartBreakOutline.mat`에서만 바꾼다.
- 아웃라인 슬롯 인덱스는 `Awake`에서 저장한 값을 쓴다 (`sharedMaterials`는 호출마다 배열을 새로 할당).
- 부위 파괴에 반응하는 기능은 `PartBroken`을 구독하는 별도 컴포넌트로 추가한다 (매니저는 알리기만 함). 귀환·리스폰 시 되돌릴 상태가 있으면 `CombatReset`도 구독한다.
- `EffectPool.OneShot`은 파티클이 끝나야 풀로 돌아가므로 이펙트는 Looping을 끈 Variant를 쓴다.
- 테스트 패널 "적 강타"로 하한·내레이션·힌트를 빠르게 확인할 수 있다 ([Dev](Dev.md)).
- 애니메이션 상태를 추가하면 `GetBaseStates`를 쓰는 적 컨트롤러를 모두 `Create Enemy Animator`로 다시 생성한다.
- 예정: 부위 파괴 추가 보상.

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-11-05 | 최초 작성: 맞은 콜라이더 전달(`DamageInfo.HitCollider`), 부위 피해 배율(`IDamageMultiplier`), 부위 내구도·파괴 이벤트(`PartBroken`)·피해 로그, 귀환·리스폰 시 복구(`EnemyController.CombatReset`), 파괴 부위 아웃라인 번쩍임(`BrokenPartOutline`) |
| 2026-11-06 | 부위 파괴 그로기(`PartBreakGroggy`, `EnemyGroggyState`, `StartGroggy`), 내구도를 최대 체력 비율로 변경(`durabilityRatio`) |
| 2026-11-11 | `Warrior_Boss` 최대 체력 120 → 600 (부위 파괴를 충분히 체감하도록) |
| 2026-12-04 | 부위 파괴 강조: 부위 3개(머리·몸통·왼팔)로 정리, 갑옷 상태 체력 하한(`IHealthFloor`, 반피), 부위 모델 제거(`BrokenPartVisual`), 왼팔 파괴 시 방패 상실(`PartBreakShieldLoss`)·가드 파괴 시 방패 부위 피해, 폭발 이펙트·히트스톱(`PartBreakEffect`), "○○ 파괴!" 글자, 안내 내레이션(`ArmorBlocked`·`PartBreakNarration`), 아웃라인을 파괴 번쩍임 → 힌트 깜빡임으로 변경(`hintRenderers`), 그로기 앉기·일어서기, 정강이 히트박스 보강 |
| 2026-12-09 | 왼팔 파괴 시 팔은 남기고 방패만 떨어뜨림 (팔 렌더러를 파괴 렌더러에서 힌트 렌더러로 옮김, 표시 이름 "방패"): 숨긴 팔의 뼈에 박힌 화살이 떠 보이던 문제 해결, 부서진 팔을 계속 맞혀 1.5배 피해 |
