# World

## 개요
월드에서 일어나는 진행용 장치. 장소(`LocationData`)에 플레이어가 들어오면 전역 알림을 보내고, 게이트(`AreaGate`)는 막는 벽과 통과 가능한 반투명 문을 바꿔 켜서 열고 닫는다. 콜라이더와 기본 도형만으로 구성한다. 적 진영은 울타리로 둘러싼다.

World는 목표·스테이지를 모른다. 목표가 장소 알림을 듣고([Objective](Objective.md) `ReachObjectiveData`), 게이트를 언제 열고 닫을지는 [Stage](Stage.md) `StageDirector`가 정한다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [World/LocationData.cs](../../Assets/Project/Scripts/World/LocationData.cs) | 장소 하나 SO: 표시 이름 |
| [World/LocationEvents.cs](../../Assets/Project/Scripts/World/LocationEvents.cs) | 장소 전역 알림 `Reached(LocationData)` (`EnemyEvents`와 같은 형태) |
| [World/LocationTrigger.cs](../../Assets/Project/Scripts/World/LocationTrigger.cs) | 트리거 콜라이더에 대상 레이어가 들어오면 `RaiseReached` (기본 1회, `triggerOnce` 끄면 매번) |
| [World/AreaGate.cs](../../Assets/Project/Scripts/World/AreaGate.cs) | `Open()`/`Close()`/`IsOpen`: 닫힘 = 막는 벽(`blocker`) 켬, 열림 = 반투명 문(`openVisual`) 켬, 시작 시 닫힘으로 맞춤 |

## 동작 흐름
```
LocationTrigger.OnTriggerEnter
  → (triggerOnce면 이미 알렸을 때 무시) → 레이어 비트 검사(targetLayers & (1 << layer))
  → LocationEvents.RaiseReached(LocationData)
     → ObjectiveTracker: 현재 목표가 그 장소의 도착 목표면 진행 ([Objective](Objective.md))
     → StageDirector: 게이트 장소이고 열려 있으면 다음 스테이지로 ([Stage](Stage.md))

AreaGate.SetOpen(open): isOpen 갱신 → blocker.SetActive(!open) → openVisual.SetActive(open)
```
- 머티리얼을 코드로 바꾸지 않고 상태별 오브젝트를 켜고 꺼서 콜라이더와 겉모습을 함께 바꾼다.
- 게이트 트리거는 벽 바로 뒤에 둔다. 닫혀 있으면 벽에 막혀 닿지 않는다.

## 데이터 파라미터
| 대상 | 필드 | 기본값 | 의미 |
|---|---|---|---|
| LocationData | displayName | — | 장소 표시 이름 |
| LocationTrigger | locationData / targetLayers | — | 도착을 알릴 장소 / 도착으로 인정할 레이어 (`Player`) |
| LocationTrigger | triggerOnce | true | 처음 한 번만 알림 (게이트 트리거는 끔) |
| AreaGate | blocker | — | 닫혔을 때 길을 막는 벽 |
| AreaGate | openVisual | — | 열렸을 때 보이는 통과 가능한 문 (콜라이더 없음) |

## 에디터 설정
1. `Create → ProjectFantasy/World/Location Data`로 장소 에셋 생성 (`Data/World/`, 예: `LocationGate`)
2. 게이트 구성
```
GateField          ← AreaGate
 ├ Blocker         ← Cube, BoxCollider, NonStickSurface, 머티리얼 Gate_Closed(불투명), Layer Default
 ├ OpenVisual      ← Cube, 콜라이더 없음, 머티리얼 Gate(반투명)
 └ TriggerGate     ← BoxCollider(Is Trigger) + LocationTrigger(LocationGate, Player, Trigger Once 끔), Layer Ignore Raycast
```

## 적 진영 울타리
적 진영 구역([Enemy](Enemy.md) `EnemyTerritory`)의 경계를 눈에 보이게 하고, 입구로만 드나들게 막는 울타리. 클리어하면 게이트 쪽 출구가 열린다. 코드 없이 Splines 패키지(`com.unity.splines`)로 배치한 뒤 굳힌다.

| 진영 | 울타리 | 프리팹 |
|---|---|---|
| Minion · Rogue · Warrior · Mage | `MinionFence` · `RogueFence` · `WarriorFence` · `MageFence` | `Fence_Wood` |
| Boss | `BossFence` | `Fence_Stone` (보스 구역 구분) |

### 프리팹 구조
```
Prefabs/Environment/Fence_Wood      ← 빈 루트 + BoxCollider (모델 크기와 같게)
 └ Art/Prefabs/Environment/rpgpp_lt_fence_wood_02a   ← 모델만
```
| 프리팹 | 모델 | 모델 자식 | 루트 BoxCollider |
|---|---|---|---|
| `Fence_Wood` | `rpgpp_lt_fence_wood_02a` (RPGPP_LT) | Position (0.16, 0, -1.08), Rotation Y 90 | Size (0.33, 2.17, 2.17), Center (0, 1.085, 0) |
| `Fence_Stone` | `wall_straight` (KayKit MedievalHexagon) | Rotation Y 90, Scale 1.6 | Size (1.28, 1.76, 3.2), Center (0, 0.88, 0) |

- 겉모습(`Art/Prefabs`)과 충돌(`Prefabs`)을 나눈다. 모델 자식으로 **피벗을 조각 중앙**에, 길이 방향을 Z축에 맞춰야 스플라인 선 위에 놓인다.
- 높이는 플레이어가 넘을 수 있는 높이(점프 1.2 + Step Offset 0.3 = 1.5)보다 높은 모델을 쓴다.
- 콜라이더를 모델보다 높이지 않는다. 화살이 허공에 박히고 보이지 않는 벽에 막힌다.

### 배치 순서
1. 울타리 오브젝트에 `Spline Container` → Draw Splines Tool로 테두리를 따라 클릭(Linear 점), **입구에서 시작해 입구에서 끝나게** 그리고 닫지 않는다.
2. `Spline Instantiate`: Items = 울타리 프리팹(Probability 100), Method `Linear Distance`, Spacing 나무 2.1 · 돌 3.15(Min = Max), Up Y, Forward Z.
3. `Bake Instances`로 일반 자식 오브젝트로 굳히고 `Spline Instantiate` 제거 (`Spline Container`는 모양 수정용으로 남김).
4. 울타리 Rotation Y -7.52: 시작점·입구·출구·게이트가 거의 일직선이 된다. 5곳 모두 같은 값이라 울타리 선이 겹친다.
5. 울타리 오브젝트를 자식 포함 Static(모델까지 적용되게 "change children") → 진영 5곳과 출구 조각을 **모두 켜고** NavMesh Bake.
- 나무 울타리 4곳은 하나를 완성해 복제한다.
- 영역 콜라이더보다 조금 바깥에 그려야 울타리 바로 안쪽에서도 추격이 유지된다.
- NavMesh 하나를 모든 스테이지가 같이 쓴다. 두께가 다른 나무·돌을 겹쳐 구우면 두꺼운 돌 기준으로 막히고, 나무 스테이지에서 적이 울타리에 약 0.5m 덜 붙는 정도라 따로 굽지 않는다.
- NavMeshSurface는 `Build Height Mesh`를 켜서 에이전트 높이를 실제 바닥에 맞춘다. 에이전트 Step Height·Max Slope는 기본값(0.5 / 45)을 유지한다.

### 출구
전투 중에는 막혀 있다가 클리어하면 게이트 쪽 조각 하나가 사라져, 입구로 되돌아가지 않고 게이트로 갈 수 있다. 켜고 끄는 건 [Stage](Stage.md) `StageDirector`(`exitFence`)가 한다.

| 울타리 | 출구 조각 |
|---|---|
| 나무 4곳 | `Instance-16` |
| `BossFence` | `Instance-11` |

- 울타리를 다시 Bake하면 조각이 새로 만들어져 `exitFence` 연결이 끊긴다. 다시 연결한다.

## 주의사항 / 확장 포인트
- Blocker를 `Ignore Raycast`에 두면 화살·마법탄·카메라 충돌·적 시야가 벽을 통과한다. 벽은 Default, 트리거는 Ignore Raycast로 레이어가 달라 오브젝트를 나눈다.
- 트리거 이벤트는 둘 중 하나에 Rigidbody 또는 CharacterController가 있어야 발생한다 (플레이어는 CharacterController).
- 런타임 스크립트에 `using UnityEditor`가 있으면 빌드에서만 컴파일 에러가 난다.

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-11-18 | 최초 작성: 장소 SO·도착 전역 알림·도착 트리거, 목표 완료 시 구역 개방(`AreaGate`) |
| 2026-11-19 | 게이트 닫기·`IsOpen`, 열림 상태 반투명 문(`openVisual`), 트리거 반복 알림(`triggerOnce`), 게이트 개방을 `StageDirector`가 담당 |
| 2026-11-27 | `AreaGate.Opened`·`Closed` 이벤트 (상태가 실제로 바뀔 때만, 게이트 소리 [Audio](Audio.md)) |
| 2026-12-04 | 적 진영 울타리: Splines 배치·Bake, 나무(`Fence_Wood`)·돌(`Fence_Stone`, 보스) 프리팹, 입구 외 통행 차단, NavMesh `Build Height Mesh` |
| 2026-12-07 | 울타리 모델 교체(점프로 넘을 수 없는 높이, 콜라이더 = 모델 크기), 입구·출구 정렬(Rotation Y -7.52), 클리어 시 게이트 쪽 출구 개방 |
