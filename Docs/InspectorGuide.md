# 인스펙터 설정 가이드

에셋·컴포넌트별로 **필드가 하는 일**과 **넣어야 할 값**을 정리한다. 인스펙터에서 필드 이름에 마우스를 올리면 같은 설명이 툴팁으로 나온다.
값 단위: 거리 m, 속도 m/s, 시간 초, 각도 도. "기본값"은 새로 만들었을 때 들어가는 값이다.

## 목차
- [빠른 체크리스트](#빠른-체크리스트)
- 데이터(SO): [무기](#무기-weapondata) · [방패·마법서](#방패마법서) · [화살](#화살-ammodata) · [마법](#마법-spelldata) · [소모품](#소모품-consumabledata) · [등급표](#등급표-itemgradetable) · [티어표](#티어표-itemtiertable) · [숙련도](#숙련도-masterydata) · [인벤토리](#인벤토리-inventorydata) · [액션·콤보](#액션콤보) · [이동](#이동-playermovementdata) · [애니메이션](#애니메이션-playeranimationdata) · [카메라](#카메라-cameradata) · [피격 반응](#피격-반응-hitreactiondata) · [적](#적-enemydata) · [드랍 표](#드랍-표-droptable)
- [플레이어(Rogue) 컴포넌트](#플레이어rogue-컴포넌트) · [적 프리팹 컴포넌트](#적-프리팹-컴포넌트)
- [레이어 마스크 설정 원칙](#레이어-마스크-설정-원칙)
- [씬 오브젝트](#씬-오브젝트)

---

## 빠른 체크리스트

### 새 근접 무기 (검·도끼)
1. `Create → ProjectFantasy → Weapon → Weapon Data`
2. **기본 정보**: 이름, 설명 (아이콘은 선택)
3. **장착**: Weapon Type(OneHanded/TwoHanded), 양손이면 Occupies Off Hand ✔, Model Prefab
4. **능력치**: Grade Table 지정, Attack Power Range 입력 (예: 한손 10~15, 양손 16~24)
5. **근접**: Combo Data(같은 종류 무기 공유), Blade Base/Tip — 타임라인 창 Scene 미리보기의 노란 선이 칼날과 겹치게
6. **애니메이션**: Idle State Name
7. 인스펙터 상단 요약 줄과 경고가 없는지 확인 → 시작 아이템 또는 필드 `WorldItem`으로 배치

### 새 활·석궁
- Weapon Type: Bow(Grip Hand **Left**) / Crossbow. 원거리 섹션: Ammo, Can Aim(한손 석궁 ✖), Requires Reload(석궁 ✔), Launch Speed, Draw(활만, 석궁은 Draw Duration 0), 모션 이름·시간

### 새 Wand·Staff
- `Create → ProjectFantasy → Magic → Magic Weapon Data`, Staff는 Allows Shield ✖ (마법서만), Spell 지정, Magic Power Range 입력

---

## 무기 (WeaponData)
인스펙터는 **무기 종류에 맞는 섹션만** 보인다(활엔 근접 섹션 없음, Wand·Staff엔 공격력 대신 마법력). 맨 위 요약 줄: `종류 · 쥐는 손 · 보조 장비 · 능력치 범위 · 등급표`.

### 기본 정보
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Display Name | 게임 내 이름 | 비우면 에셋 이름 |
| Icon | 슬롯 아이콘 | 없으면 슬롯에 이름 표시 |
| Description | 상세 패널 설명 | 하는 일 + 쓰는 법 두 줄 이내 (예: 방패 "우클릭으로 막는다") |
| World Model Prefab | 필드에 놓였을 때 모델 | 비우면 Model Prefab 사용 |

### 장착
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Weapon Type | 공격 방식·섹션 결정 | Unarmed / OneHanded / TwoHanded / Wand / Staff / Bow / Crossbow |
| Grip Hand | 쥐는 손 | 활만 **Left**, 나머지 Right |
| Occupies Off Hand | 보조 손 사용 → 보조 장비 불가 | 양손검·양손 석궁 ✔ (활은 왼손이라 자동) |
| Allows Shield | 방패 허용 | Staff ✖, 나머지 ✔ |
| Model Prefab | 손에 쥐는 모델 | KayKit `Weapons/*` (맨손은 비움) |
| Grip Position / Rotation | 손 소켓 보정 | KayKit은 **0 유지** (어긋나면 먼저 클립 마스크 확인) |

**보조 장비 조합** (자동 판정): 한손검·한손 석궁 = 방패 / Wand = 방패·마법서 / Staff = 마법서 / 양손검·양손 석궁·활 = 불가

### 능력치
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Tier Table | 티어 접두어·배율·외형 | 공용 `ItemTierTable` (맨손은 비움) |
| Tier Materials | 티어별 모델 머티리얼 교체 (선택) | 보통 비움 (아우라·테두리로 구분), 순서 = T0, T1 … |
| Grade Table | 등급 추첨 표 | 공용 `ItemGradeTable` (맨손은 비움) |
| Attack Power Range | 공격력 범위 (검·활·석궁) | 아래 밸런스 표 |
| Magic Power Range | 마법력 범위 (Wand·Staff) | 아래 밸런스 표 |

최종값 = `범위에서 균등 랜덤 × 티어 배율 × 등급 배율` (반올림). 개체가 생길 때 1회만 굴린다. 범위는 **T0 기준**으로 입력한다.

#### 밸런스 기준 (일반 등급, 한손검 1타 평균 12 = 기준)
| 무기 | 범위 | 1회 피해 | 주기 | DPS | 역할 |
|---|---|---|---|---|---|
| 맨손 | 5~5 (등급 없음) | 5 | 콤보 1.7초 | ≈6 | 최소 대응 |
| 한손검 | 10~14 | 12 / 막타 18 | 콤보 2.3초 | ≈18 | 기준, 빠름, 방패 |
| 양손검 | 18~24 | 21 / 막타 31 | 콤보 4.7초 | ≈16 | 큰 한 방, 회전 베기 다수 타격 |
| 활 | 10~14 | 비조준 ≈8 / 가득 당김 18 (당김 배율 0.5~1.5) | 비조준 0.75초 / 가득 당김 1.6초 | ≈10 / ≈11 | 거리 유지, 화살 소모, 당길수록 멀리 |
| 한손 석궁 | 20~26 | 23 | 발사+장전 1.65초 | ≈14 | 방패와 함께 원거리 (장전 부담만큼 상향) |
| 양손 석궁 | 36~46 | 41 | 발사+장전 2.6초 | ≈16 | 한 발 저격 (장전 부담만큼 상향) |
| Wand | 마법력 10~14 | 12 | 쿨타임 1초 | ≈12 (마법서 ≈14) | 직선 단일 마법 |
| Staff | 마법력 14~18 | 24 (AreaSpell 배율 1.5) | 쿨타임 3초 | ≈8 × 대상 수 | 범위 공격 |

- 범위 폭은 평균 ±15% → 같은 등급 안의 편차는 있지만 등급을 뒤집지 않는다.
- 등급 배율 상한 1.5 → 전설 한손검(15~21)이 일반 양손검(18~24)을 넘지 않아 무기 종류별 역할 유지.
- 모션 길이(ActionData)·쿨타임을 바꾸면 DPS가 달라지므로 이 표를 함께 갱신.

### 근접 (맨손·한손·양손)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Combo Data | 콤보 (1타·2타…) | 무기 종류별 공유 에셋 (`1H/2H/UnarmedAttackComboData`) |
| Hit Offset / Hit Radius | 칼날이 없을 때 몸 기준 판정 구체 | 맨손 (0, 1, 1) / 0.8 |
| Blade Base / Blade Tip | 칼날 시작·끝 (모델 로컬) | Sword1H (0,1.39,0)~(0,0.3,0), Sword2H (0,0.65,0)~(0,1.88,0) |
| Blade Radius | 칼날 판정 두께 (양 끝은 자동으로 당겨져 길이는 그대로, 폭 = 2배) | 0.1~0.3 (Sword1H 0.3, Sword2H 0.1), 칼날 길이의 절반 이하 |
| Stagger Limit | 적을 연속 경직시킬 수 있는 횟수, 다 쓰면 면역 (0 = 제한 없음) | 맨손 4 / 한손검 3 / 양손검 3 (콤보 타수 이상 권장) |

### 원거리 (활·석궁)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Ammo | 소모 화살 | 활 `ArrowBow`, 석궁 `ArrowCrossBow` |
| Can Aim | 우클릭 조준 모드 | 한손 석궁 ✖ (우클릭 = 방패 가드) |
| Requires Reload | 발사 후 장전 | 석궁 ✔ |
| Muzzle Offset | 발사 지점 (캐릭터 로컬) | 조준 모드 경로선 시작점으로 확인 (Bow (0.6, 1.2, 0.8), CrossBow2H (0.5, 1.4, 0.6)) |
| Launch Speed | 발사 속도 | 활·석궁 50 |
| Draw Duration | 가득 당기는 시간 (0 = 당기기 없음) | 활 1, 석궁 0 |
| Min Draw Speed Multiplier | 덜 당겼을 때 화살 속도 배율 (낮을수록 사거리 차이 큼) | 활 0.3 |
| Min / Max Draw Damage Multiplier | 덜 당김 / 가득 당김 데미지 배율 | 0.5 / 1.5 |
| Windup State / Duration | 비조준 발사 전 당기기, 조준 후 발사 가능까지 시간 | 활 `Ranged_Bow_Draw` 0.15, 석궁은 비움 |
| Fire State / Release Time / Fire Duration | 발사 모션, 화살이 나가는 시점, 전체 시간 | 활 `Ranged_Bow_Release` 0.05 / 0.6 |
| Aim Idle State / Aim Hold Time | 조준 대기 자세, 자세 고정 시점(정규화) | 마지막 프레임이 조준 자세면 1, 올렸다 내리는 클립은 0.4~0.6 |
| Reload State / Duration | 장전 모션 (Requires Reload일 때만 보임) | 석궁 장전 클립 길이 |
| Loaded Ammo Position / Rotation | 장전된 볼트 위치 (석궁 모델 로컬) | 플레이 중 볼트가 홈에 맞게 |

### 마법 (Wand·Staff)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Spell | 좌클릭 기본 마법 | Wand = ProjectileSpell, Staff = AreaSpell |
| Muzzle Offset | 마법탄 발사 지점 | 기본 (0.3, 1.4, 0.6) |

### 애니메이션
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Idle State Name | 이 무기를 든 대기 모션 | 맨손 `Melee_Unarmed_Idle`, 한손 `Idle_A`, 양손 `Melee_2H_Idle`, 활 `Ranged_Bow_Idle` |

### 피해 공식
| 공격 | 피해 |
|---|---|
| 근접 | 공격력 × HitWindowEvent 배율 |
| 화살 | 공격력 |
| 마법 | 마법력 × Spell 배율 × (활성 마법서 배율) |
| 받는 쪽 방패 | `피해 × 100 / (100 + 방어력)` (마법은 마법 방어력), 최소 1 |

---

## 방패·마법서
| 에셋 | 필드 | 하는 일 | 넣을 값 |
|---|---|---|---|
| Shield | Guard Angle | 가드로 막는 정면 각도 | 120 |
| Shield | Block Knockback Speed / Block Stun Duration | 막았을 때 밀림·경직 | 2 / 0.3 |
| Shield | Defense Range / Magic Defense Range | 방어력 (장착 활성 중 항상 감소, 100 = 피해 절반) | 아래 표 |
| Spellbook | Magic Power Multiplier | 마법 피해 배율 (고정) | 1.2 |

| 방패 | 방어력 | 마법 방어력 | 평균 감소 (물리 / 마법) |
|---|---|---|---|
| 철 방패 (`Shield`) | 20~30 | 3~6 | 20% / 4% |
| 마법 방패 (`MagicShield`) | 8~12 | 20~30 | 9% / 20% |

공통: Model Prefab, Grade Table(방패), Display Name 등은 무기와 같다.

## 화살 (AmmoData)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Max Stack | 한 칸 최대 수 | 99 |
| Model Prefab | 시위에 건 화살·장전 볼트·필드 모델 | `arrow_bow` / `arrow_crossbow` |
| Projectile Prefab | 날아가는 화살 | `Prefabs/Combat/Player` 화살 |
| Gravity | 낙하 (클수록 빨리 떨어짐) | 활 화살 10 / 석궁 볼트 4 |
| Lifetime | 최대 비행 시간 | 5 |
| Stick Duration | 박힌 뒤 사라지는 시간 | 10 |
| Impact Effect Prefab | 명중 이펙트 | Looping 끈 Prefab Variant |
| Fire Sound / Impact Sound | 발사음 / 명중음 | 활 `Fire_Bow`·석궁 `Fire_CrossBow` / `Arrow_Impact` ([Audio](Features/Audio.md)) |

## 마법 (SpellData)
| 에셋 | 필드 | 하는 일 | 넣을 값 |
|---|---|---|---|
| 공통 | Cast State / Release Time / Cast Duration | 시전 모션, 발동 시점, 전체 시간 | `Ranged_Magic_Shoot` 0.3 / 0.8 |
| 공통 | Cooldown | 재사용 대기 | Wand(ProjectileSpell) 1, Staff(AreaSpell) 2 |
| 공통 | Damage Multiplier | 마법력 배율 | Wand 1, Staff 1.5 |
| Projectile | Projectile Prefab / Speed / Lifetime / Impact Effect | 직선 마법탄 | 30 / 3 |
| Area | Max Range | 마법진 사거리 | 15 |
| Area | Targeting Idle State / Hold Time | 조준 자세, 고정 시점 | `Ranged_Magic_Raise` 0.3 (짧을수록 시전 각이 빨리 나옴) |
| Area | Indicator Prefab / Scale | 바닥 마법진 | 반투명 이펙트 Variant |
| Area | Radius / Activation Delay / Area Effect | 범위, 지연, 발동 이펙트 | 4 / 0.3 |

## 소모품 (ConsumableData)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Max Stack | 한 칸 최대 수 | 20 |
| Use State Name | 사용 모션 | `Use_Item` |
| Effect Time | 효과 적용 시점 (그 전에 맞으면 소모 안 됨) | 0.6 |
| Duration | 사용 동작 전체 시간 | 1.2 (Effect Time 이상) |
| Move Speed | 사용 중 이동 속도 | 1 |
| Effects | 효과 목록 (드롭다운에서 종류 선택) | `HealEffect` Amount 30 |

## 등급표 (ItemGradeTable)
| 필드 | 하는 일 | 기본값 |
|---|---|---|
| Display Name / Color | 등급 이름·이름 색 | 일반 흰 / 희귀 파랑 / 영웅 보라 / 전설 주황 |
| Weight | 뽑힐 가중치 (확률 = 가중치 / 합) | 70 / 22 / 7 / 1 |
| Stat Multiplier | 능력치 배율 | 1.0 / 1.15 / 1.3 / 1.5 |

상자·보스 전용으로 다른 가중치 표를 만들어 무기에 지정할 수 있다.

## 티어표 (ItemTierTable)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Tiers | 티어 목록 (첫 줄 = T0) | 아래 표 |
| Aura Prefab / Outline Material | 공용 불씨 파티클 / 테두리 발광 머티리얼 | `Tools → ProjectFantasy → Create Weapon Tier Effects`가 생성·연결 |

티어 한 줄의 필드:

| 필드 | 하는 일 |
|---|---|
| Prefix / Stat Multiplier | 이름 접두어 / T0 범위에 곱하는 배율 |
| Use Aura / Aura Color / Aura Rate | 불씨 파티클 사용 / HDR 색(강도 높을수록 Bloom 번짐) / 초당 입자 수 |
| Use Outline / Outline Color / Outline Width | 테두리 발광 사용 / HDR 색 / 두께 m (0.004~0.012, 두꺼우면 모서리 끊김) |
| Apply Tint 이하 | 원본 텍스처에 색조 곱하기 (손잡이까지 물들어 기본 끔) |

| 티어 | 접두어 | 배율 | Aura Color / Rate | Outline Color / Width |
|---|---|---|---|---|
| T0 | 낡은 | 1.0 | 없음 | 없음 |
| T1 | 철 | 1.3 | (2, 2, 2, 0.9) / 10 | (1.5, 1.5, 1.5) / 0.004 |
| T2 | 강철 | 1.6 | (1, 1.8, 3, 0.95) / 15 | (0.8, 1.5, 2.5) / 0.006 |
| T3 | 미스릴 | 2.0 | (2, 1, 4, 1) / 25 | (1.6, 0.8, 3.2) / 0.008 |
| T4 | 용의 | 2.5 | (6, 2.4, 0.5, 1) / 40 | (5, 2, 0.4) / 0.01 |

- 빛 번짐이 안 보이면: 카메라 **HDR 켜짐**, URP Volume에 Bloom, Threshold가 색 강도보다 낮은지 확인.
- 배율 2.5에서도 T4 한손검(25~35)이 T3 양손검(36~48)보다 낮도록 무기 범위를 유지 → 상위 티어가 항상 역할을 뒤집지는 않음.

## 숙련도 (MasteryData)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Max Level | 최대 레벨 | 50 |
| Experience Base / Exponent | 다음 레벨 필요 경험치 = 기본값 × 레벨^지수 | 100 / 1.5 (Lv 1→2: 100, Lv 49→50: 34,300) |
| Tier Unlock Levels | 티어별 해금 레벨 (개수 = 최대 티어) | 1, 10, 20, 30, 40 |
| Bonus Per Level | 레벨당 보너스 (무기·마법서 피해, 방패 방어력) | 0.01 (1%) |
| Display Names | 창·알림 이름 (`MasteryType` 순서) | 맨손, 한손검, 양손검, 활, 한손 석궁, 양손 석궁, Wand, Staff, 방패, 마법서 |

처치 경험치는 대상의 `KillReward.experience`(기본 30)로 정한다.

## 인벤토리 (InventoryData)
| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Capacity | 가방 칸 수 | 30 (시작 시 1회만 읽음) |
| Quick Slot Count | 퀵슬롯 수 | 8 (키보드 1~8 바인딩 수와 맞출 것) |
| Starting Items | 시작 아이템·수량·티어 | 장비는 수량만큼 개체 생성(최하 등급), 티어는 숙련 Lv 1로 낄 수 있는 1 권장, **맨손은 넣지 않음**. 스테이지 진행은 드랍이 없으므로 화살은 넉넉히 (현재 60씩) |
| Starting Quick Slots | 퀵슬롯 순서 | 무기·소모품만 (같은 무기는 아직 등록 안 된 개체 순) |

## 액션·콤보
| 에셋 | 필드 | 하는 일 | 넣을 값 |
|---|---|---|---|
| AttackComboData | Actions | 콤보 순서 | ActionData 1타, 2타 … |
| ActionData | Clip / State Name | 기준 클립 / 애니메이터 상태 (비우면 클립 이름) | 공격 클립 |
| ActionData | Length Frames | 액션 종료 프레임 | 휘두른 뒤 복귀까지 (클립보다 짧게 가능) |
| ActionData | Playback Speed | 모션·판정 공통 배율 | 1 |
| ActionData | Cross Fade Duration | 전환 블렌드 | 0.1 |
| HitWindowEvent | 구간 / Damage Multiplier / Hit Stop | 타격 프레임, 배율, 멈춤 | 타임라인 창의 빨간 면이 대상 위치를 지나는 구간 / 1~1.5 / 0.06 |
| ComboWindowEvent | 구간 / Transition Frame | 입력 예약 구간, 다음 타로 넘어가는 프레임 | 타격 구간 이후 |
| CancelWindowEvent | 구간 | 회피·이동으로 후딜레이를 끊을 수 있는 구간 (플레이어 액션만) | 타격 구간 끝 프레임 ~ Length Frames |
| MoveEvent | 구간 / Speed | 앞으로 내딛기 | 제자리 클립은 0~2 |

편집은 **ActionData 인스펙터 → 타임라인 열기**에서 드래그로 한다 ([Combat](Features/Combat.md)).

## 이동 (PlayerMovementData)
| 필드 | 하는 일 | 기본값 |
|---|---|---|
| Walk / Run Speed | 걷기 / 달리기 버튼 속도 (적 배회·추격 속도의 기준이기도 함) | 5 / 8 |
| Guard / Aim Move Speed | 가드·조준 중 이동 속도 | 1.2 / 1.5 |
| Acceleration / Deceleration | 지상 가속·감속 | 30 / 40 |
| Air Acceleration | 공중 제어 | 8 |
| Rotation Speed | 회전 속도 (도/초) | 720 |
| Jump Height / Gravity | 점프 높이·중력 | 1.2 / 25 |
| Grounded Stick Force / Max Fall Speed | 경사 밀착·최대 낙하 | 2 / 50 |
| Coyote Time | 지면 이탈 후 점프 허용 | 0.15 |
| Dodge Speed / Duration / Cooldown | 회피 속도 / 시간(클립 길이와 맞춤) / 종료 후 쿨타임 (초) | 7 / 0.4 / 1 |

달리기 모션 전환 속도는 Walk~Run Speed 사이에서 자동 계산된다 (애니메이션 데이터의 Run Threshold Blend). 속도를 바꿔도 따로 맞출 필요 없음.

## 애니메이션 (PlayerAnimationData)
| 필드 | 하는 일 | 기본값 |
|---|---|---|
| Pose Speed / Action Speed / Locomotion Speed Parameter | 조준 자세 고정 / 공격 재생 속도 / 걷기·달리기 재생 속도용 Float 파라미터 | `PoseSpeed` / `ActionSpeed` / `LocomotionSpeed` |
| 상태 이름 17개 | 대기·걷기·달리기·공중·피격·사망·가드·막기·줍기·회피 4방향·조준 이동 | 애니메이터 상태 이름과 **정확히 일치** (누락 시 시작할 때 에러) |
| Idle Speed Threshold / Run Threshold Blend | 대기 → 걷기 분기 속도(m/s) / 걷기(0)~달리기(1) 속도 사이 달리기 모션 전환 지점 | 0.1 / 0.5 |
| Walk / Run Animation Speed | 재생 배율 1일 때 발이 맞는 이동 속도 (플레이 중 조정, 앞으로 미끄러지면 낮춤) | 2.5 / 4 |
| Locomotion / Action Cross Fade | 이동 / 동작 전환 시간 | 0.15 / 0.1 |

## 카메라 (CameraData)
현재 프로젝트 값: `CameraData`(기본) / `AimCameraData`(조준 숄더뷰)

| 필드 | 하는 일 | 기본 / 조준 |
|---|---|---|
| Mouse / Gamepad Sensitivity | 감도 | 0.1 / 0.06 (조준은 낮게), 패드 180 |
| Default / Min / Max Pitch | 시작·하한·상한 상하 각도 | 15 / -30 / 70 |
| Distance / Target Height | 거리·바라보는 높이 | 7 / 3 · 3.2 / 2 |
| Shoulder Offset | 오른쪽 어깨 오프셋 | 0 · 1 |
| Field Of View | 시야각 | 60 · 50 |
| Follow Smooth Time | 추적 지연 | 0.05 |
| Min / Max Zoom Distance | 휠 줌 범위 (기본 프로필만, 조준 중엔 고정) | 3 / 12 |
| Zoom Step / Zoom Speed | 휠 한 칸당 거리 / 따라가는 속도 | 1 / 15 |
| Collision Layers / Radius / Min Distance / Recover Speed | 벽 충돌 | Player·Projectile 제외 / 0.25 / 0.5 / 8 |
| Lock Cursor | 플레이 중 커서 숨김 | ✔ |

## 피격 반응 (HitReactionData)
| 필드 | 하는 일 | 기본값 |
|---|---|---|
| Stun Duration | 피격 경직 | 플레이어 0.45 / 적 0.7 (피격 모션 길이) |
| Knockback Speed / Deceleration | 넉백 속도·감속, 밀리는 거리 = 속도² ÷ (2 × 감속) | 2 / 12 (약 0.17m) |

플레이어는 `PlayerHitReactionData`, 적 5종은 `EnemyHitReactionData`를 쓴다. 적 값은 무기별 경직 면역 구간에도 쓰이므로 바꿀 때 함께 확인한다.

---

## 적 (EnemyData)
`Create → ProjectFantasy → Enemy → Enemy Data`. 공용 상태 이름은 `Enemy Animation Data` 한 개를 모든 적이 공유한다 (Run Threshold Blend 0.5, Walk / Run Animation Speed 2.5 / 4는 플레이어와 같은 의미). 범위 값(Min ~ Max)은 한 줄로 입력한다.

| 묶음 | 필드 | 하는 일 | Minion / Warrior / Rogue / Mage |
|---|---|---|---|
| Info | Max Health / Attack Power / Experience | 체력 / 공격력(× 액션·마법 피해 배율) / 처치 경험치 | 60·8·30 / 120·12·60 / 50·10·40 / 42·12·45 |
| Equipment | Weapon / Shield / Defense / Magic Defense | 무기·방패 데이터 재사용, 방어력은 고정값 (방패 막기는 양손검에 깨짐) | SkeletonAxe / SkeletonBlade + SkeletonShield·10·5 / SkeletonCrossBow2H / SkeletonStaff |
| Perception | Sight Range / Sight Angle | 감지 거리 / 각도 (360 = 등 뒤도 감지) | 10 / 360 |
| Perception | Lose Range / Provoked Duration / Leash Range | 추적 포기 거리 / 맞은 뒤 거리 무관 추적 시간 / 스폰 지점 귀환 거리 (진영 구역이 없을 때만) | 18 / 5 / 25 |
| Movement | **Player Speed Reference** | 적 속도의 기준 (비우면 에러) | `PlayerMovementData` |
| Movement | Patrol Speed Ratio / Chase Speed Blend | 배회 = 플레이어 걷기 × 비율 / 추격 = 플레이어 걷기(0)~달리기(1) 사이 지점 | 0.3 / 0.5 (보스 0.33) → 1.5 / 6.5 m/s |
| Movement | Return Speed / Turn Speed, Patrol Radius, Idle Time Range | 귀환 질주 속도 / 회전, 배회 | 16 / 540, 6, 2~5 |
| Combat | **Combat Style** | 전투 방식 드롭다운 (비우면 근접) | Melee / Melee / Shooter / Caster |
| Combat | Attack Angle / Attack Cooldown Range | 공격 시작 정면 각도 / 공격 후 쿨타임 | 40 / 1.2~2 · 1.2~2 · 0~0 · 1~1.5 |
| Combat | Stagger Immunity / Hit Reaction | 근접 경직 횟수(무기 `Stagger Limit`)를 다 쓴 뒤 추가 면역 시간 (면역 = Stun Duration + 이 값) / 경직·넉백 | 1, `EnemyHitReactionData` |
| Melee | Attack Range / Max Combo Actions | 근접 공격 거리 / 공격마다 1 ~ 이 값 중 무작위 타수 | 1.8 / 2 · 3 |
| Guard | Guard / Reactive Chance, Duration, Cooldown, Move Speed, Counter Chance / Action | 방패 막기·반격 (근접 + 방패) | Warrior: 0.35·0.5, 1.5, 4, 0.8, 0.5 / `CounterAction` |
| Spawn & Death | Spawn Duration / Corpse Duration / Drop Table | 등장 모션 / 시체 유지 / 드랍 (비우면 없음) | 1.5 / 3 / 스테이지 진행에서는 **None** (필드 사냥터용 표는 아래) |
| Restriction | Allowed Weapons | 피해를 줄 수 있는 무기 종류, 다른 무기는 "무효" (비우면 모든 무기) | Unarmed·OneHanded / TwoHanded / Bow·Crossbow / Wand·Staff (보스는 비움) |

### 전투 방식 (Combat Style) 값
| 방식 | 필드 | 하는 일 | 넣을 값 |
|---|---|---|---|
| Shooter·Caster 공통 | Attack Range | 이보다 멀면 접근, 안이면 제자리 공격 (물러나지 않음) | Rogue 14 / Mage 15 |
| Shooter·Caster 공통 | Target Height / Spread Angle | 조준 높이(대상 발 기준) / 탄 퍼짐(도) | 1.2 / 3 |
| Shooter | Aim Duration | 조준 클립이 끝난 뒤 자세 유지 시간 (피할 여유) | 0~0.5 |
| Caster | Cast Offset | 마법탄 발사 위치 (적 로컬) | (0, 1.5, 0.6) |
| Caster | Spells (Spell / Weight) | 사용할 마법과 선택 가중치 (쿨타임이 끝난 마법끼리) | 적 전용 마법탄 3, `EnemyAreaSpell` 1 |

- 사격 무기(`SkeletonCrossBow2H`)는 **Idle State Name = Idle_A**, Aim Hold Time 1 (석궁 조준 클립은 반복 없이 끝 자세로 멈춤).
- 적 전용 범위 마법은 **Activation Delay 1.2 이상** (마법진을 보고 피할 시간).
- 마법·무기를 바꾸면 `Create Enemy Animator`를 다시 실행.

## 드랍 표 (DropTable)
`Create → ProjectFantasy → Items → Drop Table`. 줄마다 독립 확률로 판정한다.

| 필드 | 하는 일 | 넣을 값 |
|---|---|---|
| Item / Chance | 아이템 / 확률 (0~1) | 예: 회복약 0.3 |
| Min / Max Count | 수량 범위 (장비는 개수만큼 개체) | **1 이상** (새 줄은 0으로 채워지니 꼭 입력, 0이면 1로 처리) |
| Min / Max Tier | 장비 티어 범위 | 1~2 등 |

| 적 | 드랍 |
|---|---|
| Minion | 회복약 0.3 (1), 화살 0.4 (5~10), Sword1H 0.05 (T0) |
| Warrior | 회복약 0.4 (1), Sword1H 0.1 (T0~1) |

## 플레이어(Rogue) 컴포넌트
레이어는 **Player**. 대부분은 비워 두면 자동 탐색되거나 기본값 그대로 쓴다. **굵게** 표시한 항목만 꼭 연결한다.

| 컴포넌트 | 필드 | 하는 일 | 넣을 값 |
|---|---|---|---|
| PlayerController | Camera Transform | 이동·조준 기준 | 비우면 Main Camera |
| PlayerController | **Hit Reaction Data** | 피격 경직·넉백 | `PlayerHitReactionData` |
| PlayerController | Min Aim Facing Distance | 조준점이 이보다 가까우면 카메라 정면을 봄 | 1.5 |
| PlayerController | Min Launch Aim Distance / Close Launch Back Offset | 조준점이 이보다 가까우면 조준선 위에서 발사 / 그때 조준점에서 물릴 거리 | 3 / 0.3 ([Ranged Combat](Features/RangedCombat.md)) |
| PlayerController | Trajectory Preview | 조준 경로선 | 씬의 LineRenderer (선택) |
| PlayerInputHandler | **Action Asset** | 입력 액션 (이름으로 탐색) | `InputSystem_Actions` |
| PlayerInputHandler | Input Buffer Time | 선입력 보관 시간 | 0.2 |
| PlayerMotor | **Movement Data** | 이동·점프·중력 | `PlayerMovementData` |
| PlayerAnimator | Animator / **Data** | 애니메이터 / 상태 이름·전환 | 자동 / `PlayerAnimationData` |
| PlayerLoadout | **Unarmed Weapon** | 맨손 데이터 | `Unarmed` |
| PlayerLoadout | Starting Weapon / Off Hand | 시작 장착 (가방의 첫 개체) | 예: Sword1H / Shield |
| Inventory | **Data** | 가방·퀵슬롯·시작 아이템 | `InventoryData` |
| PlayerInteractor | Radius / **Interactable Layers** / Scan Interval | 줍기 탐색 | 1.5 / **Interactable** / 0.1 |
| PlayerItemHandler | **World Item Prefab** | 버린 아이템 프리팹 | `Prefabs/WorldItem` |
| PlayerItemHandler | Drop Distance / Height | 버리는 위치 | 1 / 0.3 |
| PlayerItemHandler | Pick Up Grab Time / Duration | 가방에 들어가는 시점 / 줍기 전체 시간 | 0.4 / 0.9 |
| Health | Max Health / Invincible Duration | 체력·피격 후 무적 | 100 / 0.5 |
| MeleeAttacker | Hit Origin / **Target Layers** | 판정 기준 / 타격 대상 | 자신 / Everything − Player |
| RangedAttacker | Max Aim Distance | 허공 조준 시 거리 | 100 |
| RangedAttacker | **Aim Layers** / **Projectile Hit Layers** | 조준 레이 / 화살·마법탄 충돌 | 둘 다 Everything − Player·Projectile·Interactable (**Enemy 포함**) |
| RangedAttacker | Preview Time Step | 경로선 정밀도 | 0.03 |
| RangedAttacker | Projectile Root / Effect Root | 화살·명중 이펙트 부모 | 비움 (`Pools/Projectiles`, `Pools/Effects` 자동) |
| SpellCaster | **Area Damage Layers** / **Ground Layers** | 범위 피해 대상 / 마법진을 붙일 지면 | Everything − Player (**Enemy 포함**) / Default·Water |
| SpellCaster | Max Targeting Ray Distance / Ground Probe Height | 마법진 조준 레이 / 사거리 밖 보정 | 100 / 10 |
| SpellCaster | Effect Root | 마법진·마법 이펙트 부모 | 비움 (`Pools/Effects` 자동) |
| WeaponMastery | **Data** | 숙련 규칙 | `MasteryData` |
| WeaponMastery | Is Test Mode / Test Experience Multiplier / Start At Max Level | 테스트용 (에디터·개발 빌드만) | 끔 / 200 / 끔 |
| ShieldGuard | Facing Transform | 가드 정면 | 자신 |
| AimHeadFader | **Head Renderers** / **Fade Material** | 조준 중 디더 반투명으로 바꿀 머리 메시 | 머리·모자 렌더러 / `RogueAimFade` |
| HitStop | Animator | 멈출 애니메이터 | 자동 |
| EquipmentVisual | Right / Left Hand Slot | 손 소켓 | 자동 (`handslot.r/l`) |
| PlayerAmmoVisual · PlayerRangedWeapon · PlayerMagicCaster · PlayerMasteryRewarder · QuickSlots | — | 설정 없음 | — |
| HealthSoundEmitter | Hit / Heavy Hit / Block / Guard Break / Rejected / Death Sound | 맞을 때 소리 | `Hit_Player` / 비움 / `Block` / `GuardBreak` / 비움 / 비움 |
| AttackSoundEmitter · PlayerSoundEmitter | Sound Player / Draw·Reload·Equip·Pick Up·Reject Sound | 공격 소리(데이터에서) / 플레이어 행동 소리 | 비움(자동) / `Draw_Bow`·`Reload_CrossBow`·`Equip`·`PickUp`·`Rejected` |

## 적 프리팹 컴포넌트
레이어는 **Enemy**. 루트에 `EnemyController`를 붙이면 Navigator(NavMeshAgent)·Animator·Perception·Loadout(EquipmentVisual·MeleeAttacker·ShieldGuard)·Health·HitStop·KillReward가 자동 추가된다.

| 컴포넌트 | 필드 | 하는 일 | 넣을 값 |
|---|---|---|---|
| EnemyController | **Data** | 적 종류 (프리팹 복제 시 꼭 바꿀 것) | `Minion` / `Warrior` / `Rogue` / `Mage` |
| EnemyController | Territory | 진영 구역 (씬에 직접 둔 적만, 스포너가 만든 적은 스포너 값 사용) | 프리팹은 비움 |
| EnemyPerception | **Target Layers** / **Obstacle Layers** | 감지 대상 / 시야 가림 | Player / Default (캐릭터 제외) |
| EnemyPerception | Eye Height / Scan Interval | 가림 판정 높이 / 감지 간격 | 1.5 / 0.2 |
| MeleeAttacker | **Target Layers** | 타격 대상 | **Player** (다른 적을 때리지 않게) |
| NavMeshAgent | Radius / Height / Base Offset | 길찾기 크기 / 발 높이 보정 | 0.4 / 2 / 플레이 중 확인 후 조정 |
| CapsuleCollider (직접 추가) | Center / Height / Radius | 피격 판정 | (0, 1, 0) / 2 / 0.4 |
| RangedAttacker (Rogue·Mage, 직접 추가) | Aim / Projectile Hit Layers | 화살·마법탄 조준·충돌 | Everything − Enemy·Projectile·Interactable |
| SpellCaster (Mage, 직접 추가) | Area Damage / Ground Layers | 범위 마법 피해 대상 / 마법진 지면 | Everything − Enemy / Default |
| DamageNumberEmitter · EnemyLoot (직접 추가) | World Item Prefab (Loot) | 데미지 숫자 / 드랍 | `Prefabs/WorldItem` |
| 자식: Skeleton 모델 | Animator Controller | 상태 재생 | `Create Enemy Animator` 결과 |
| 자식: EnemyHealthBar | Hide Delay | 전투 종료 후 체력바 유지 | 4 |
| ProjectileStickBones (직접 추가) | Skinned Mesh | 화살이 박힐 뼈 탐색 (사망 모션을 따라감) | 비움 (자식 자동) |
| HealthSoundEmitter · AttackSoundEmitter (직접 추가) | Hit / Heavy Hit / Block / Guard Break / Rejected / Death / Armored Hit Sound | 맞을 때·공격 소리 | `Hit_Skeleton` / `Hit_Heavy` / `Block` / `GuardBreak` / `Rejected` / `Death_Skeleton` ([Audio](Features/Audio.md)) / 보스만 `ArmoredHit` |
| PartBreakSoundEmitter (보스, 직접 추가) | Break Sound | 부위 파괴음 | `PartBreak` |
| BreakablePartManager (보스, 직접 추가) | Armored Health Ratio / Breakable Parts | 부위가 안 부서졌을 때 체력 하한 / 부위별 이름·히트박스·파괴 렌더러·힌트 렌더러·내구도 비율·배율·방패 상실 | 0.5 / 머리·몸통·왼팔, 파괴 렌더러 = 투구·망토·왼팔, 힌트 렌더러 = 머리+투구·몸통+망토·왼팔, 왼팔만 Removes Shield ([Part Break](Features/PartBreak.md)) |
| PartBreakGroggy (보스, 직접 추가) | Groggy Duration | 부위 파괴 시 그로기 시간 | 3 |
| BrokenPartOutline (보스, 직접 추가) | Outline Material / Hint Color / Blink Speed | 갑옷에 막히면 안 부서진 부위 힌트 깜빡임 | `PartBreakOutline` / 밝은 HDR 빨강 / 2 |
| BrokenPartVisual · PartBreakShieldLoss (보스, 직접 추가) | — | 파괴 부위 모델 숨김 / 왼팔 파괴 시 방패 상실 | 필드 없음 |
| PartBreakEffect (보스, 직접 추가) | Break Effect Prefab / Break Hit Stop Duration / Effect Root | 파괴 폭발 이펙트·히트스톱 | `PartBreakExplosion` / 0.15 / 비움 |
| PartBreakNarration (보스, 직접 추가) | Armor Blocked / Armor Broken Narration / Narration Player | 보스전 안내 내레이션 | `Boss_ArmorBlocked` / `Boss_ArmorBroken` / 비움(자동 탐색) |

## 레이어 마스크 설정 원칙
공격·조준·감지 마스크는 **Everything을 고른 뒤 제외할 레이어만 해제**한다. 레이어를 하나씩 체크하면 나중에 추가한 레이어(예: Enemy)가 빠져 화살·마법이 통과한다.

| 레이어 | 용도 |
|---|---|
| Player | 플레이어 (플레이어 공격·조준에서 제외) |
| Projectile | 투사체 (조준·투사체 충돌에서 제외) |
| Interactable | 필드 아이템 트리거 (조준·투사체에서 제외) |
| Enemy | 적 (플레이어 공격 대상, 적 공격·감지에서는 제외) |

## 씬 오브젝트
| 오브젝트 | 컴포넌트 | 필드 | 넣을 값 |
|---|---|---|---|
| Main Camera | ThirdPersonCamera | **Target** / **Camera Data** / Aim Camera Data / **Look Action** / **Zoom Action** | Rogue / `CameraData` / `AimCameraData` / Player/Look / Player/Zoom |
| Main Camera | ThirdPersonCamera | Aim Blend Speed | 6 |
| Canvas / UI Presenters | PlayerAimPresenter · PlayerMenuPresenter · PlayerHudPresenter | 플레이어·카메라·UI 참조 (Menu는 Inventory Window·**Mastery Window**(필수)·**Pause Presenter**) | `Create Inventory UI` → `Create Mastery UI`가 자동 연결, Pause Presenter는 직접 연결 |
| PausePresenter | PausePresenter | **Input Handler** / **Third Person Camera** / **Pause Menu View** / **Inventory Window** / **Mastery Window** | 플레이어 / Main Camera / PauseMenuWindow / 인벤토리 창 / 숙련도 창 |
| PauseMenuWindow | PauseMenuView | **Root** / **Dev Panel** / Show Dev Panel | 일시정지 패널 / DevPanel / 켬 (**제출 빌드 전 끔**) |
| PauseMenuWindow / DevPanel | DevPanelView | **Previous Stage** / **Next Stage** / **Toggle Invincible** / **Kill Stage Enemies** / **Heavy Hit Stage Enemies** / **Kill Player** / **Cycle Game Speed** / **Speed Label** / **Exit** | 각 버튼 (OnClick 비움) / 배속 버튼 텍스트 (`배속 x1`) ([Dev](Features/Dev.md)) |
| DevCommands | DevCommands | **Dev Panel View** / **Stage Director** / **Pause Presenter** / **Player Health** / **Game Flow Presenter** | DevPanel / Stage / PausePresenter / 플레이어 / GameFlow |
| PauseMenuWindow / Root / ControlsPanel | Image · Vertical Layout Group · Content Size Fitter | Fit (가로·세로) / Pivot·Anchor / Pos | Preferred Size / 오른쪽 위 (1, 1) / (-40, -40), 줄은 `Row` + 키·동작 TMP ([UI](Features/UI.md)) |
| PauseMenuWindow / Root / Frame · Window | SettingsDropdownView | **Dropdown** | 각자 자기 TMP_Dropdown (DevPanel 밖, 제출 빌드에서도 표시) |
| FrameSettings (항상 켜짐) | FrameRateSettings | **Settings Data** / **Dropdown View** | `Data/Settings/FrameRateSettingsData` / Frame ([Settings](Features/Settings.md)) |
| FrameSettings (항상 켜짐) | DisplayModeSettings | **Settings Data** / **Dropdown View** | `Data/Settings/DisplayModeSettingsData` / Window |
| PauseMenuWindow / Root / VolumePanel / Master · BGM · SFX | SettingsSliderView | **Slider** / **Value Label** | 각 줄의 Slider (0~1) / 값 TMP |
| FrameSettings (항상 켜짐) | VolumeSettings ×3 | **Mixer** / **Exposed Parameter** / **Prefs Key** / Default Volume / **Slider View** | `MainMixer` / `MasterVolume` · `BGMVolume` · `SFXVolume` / `Settings.` + 파라미터 이름 / 1 / 같은 채널 줄 ([Settings](Features/Settings.md)) |
| Canvas / Crosshair | CrosshairView | **Aim Root** / **Default Root** / **Draw Gauge** / Drawing · Full Color | 조준점 / 작은 점 / Filled Radial Image / 연노랑 · 노랑 |
| 플레이어 / TrajectoryPreview | TrajectoryPreview | Max Points / **Impact Marker** / View Camera / Surface Offset / Screen Size | 64 / 자식 Quad / 비움(Main Camera) / 0.2 / 0.02 ([Ranged Combat](Features/RangedCombat.md)) |
| UI Presenters | PlayerHudPresenter | Experience / Level Up / Tier Unlock Format | 숙련 안내 문구, 기본값 (`{0}` 이름, `{1}` 값, `{2}` 티어) |
| 데미지 숫자 스포너 | DamageNumberSpawner | Pool Root | 비움 (`Pools/DamageNumbers` 자동) |
| 데미지 숫자 스포너 | DamageNumberSpawner | Immune Text / Immune Color | `무효` / 회색 (적 진영 구역 밖 공격) |
| 데미지 숫자 스포너 | DamageNumberSpawner | Guard Break Text / Guard Break Color / Text Raise | `가드 파괴` / 주황 / 0.3 (숫자와 겹치면 0.4~0.5) |
| 데미지 숫자 스포너 | DamageNumberSpawner | Part Break Format / Part Break Color / Part Break Lifetime Scale | `{0} 파괴!` / 빨강 / 2.5 |
| 필드 아이템 | WorldItem | Item / Count / Tier / Model Root | 아이템 / 수량 (장비는 1) / 티어 / 비움 |
| 허수아비 | Health · TrainingDummy · DamageNumberEmitter · KillReward | Invincible Duration / Virtual Health / Experience | 0 / 100 / 30 |
| 스폰 지점 | EnemySpawner | Enemy Prefab / Count / Spawn Radius / Respawn Delay | 적 프리팹 / 3 / 5 / 30 |
| 스폰 지점 | EnemySpawner | Respawn | 끔 (스테이지 캠프, Count = 목표 처치 수) / 켬 (필드 사냥터) |
| 스폰 지점 | EnemySpawner | Territory | 진영 구역 (비우면 Leash Range 원) |
| 진영 구역 | EnemyTerritory + MeshCollider(ProBuilder Poly Shape) 또는 BoxCollider | **Areas** / Convex·Is Trigger / Layer / Scale | 구역 콜라이더들 / 둘 다 켬 / `Ignore Raycast`, MeshRenderer 끔 / (1.04, 4, 1) (점프 높이보다 높게) ([Enemy](Features/Enemy.md) 에디터 설정 9) |
| NavMesh | NavMeshSurface | Use Geometry / Include Layers / Build Height Mesh | Physics Colliders / 지면만 (지형 MeshCollider는 Convex 끔) / 켬 (에이전트 Step Height 0.5·Max Slope 45 유지) |
| 적 진영 울타리 | Spline Container (+ Bake한 `Fence_Wood`·`Fence_Stone` 자식) | Static | 켬 (자식 포함) → NavMesh 다시 Bake ([World](Features/World.md)) |
| Canvas / Status UI | StatusBarView | Warning Threshold / Blink Speed / Value Format | 0.3 / 2 / `{0} / {1}` (`Create Player Status UI`로 생성) |
| ObjectiveTracker | ObjectiveTracker | — | 필드 없음, 목표 목록은 StageDirector가 넘김 ([Objective](Features/Objective.md)) |
| StageDirector | StageDirector | **Stages** (Group / Clear Objective / Intro / Exit Fence) / **Objective Tracker** / **Area Gate** / **Gate Objective** / **Player Spawn** / **Third Person Camera** / **Player Controller** / **Health** / **Narration Player** / Retry Delay | 캠프 그룹·처치 목표·내레이션·그 캠프 울타리의 출구 조각(나무 `Instance-16`, 보스 `Instance-11`) 순서대로 / 트래커 / GateField / `ReachGate` / PlayerSpawn / Main Camera / 플레이어 / 플레이어 / NarrationPlayer / 2 ([Stage](Features/Stage.md)) |
| GameFlow | GameFlowPresenter | **Input Handler** / **Third Person Camera** / **Stage Director** / **Title View** / **Play Record** / **Ending View** / Narration Player / Ending Narration | 플레이어 / Main Camera / Stage / TitleWindow / GameFlow / EndingWindow / NarrationPlayer / `Ending` ([Flow](Features/Flow.md)) |
| GameFlow | PlayRecord | **Player Health** | 플레이어 |
| Canvas / TitleWindow | TitleView | **Root** / **Start Button** / **Quit Button** | 타이틀 패널 / 시작 / 종료 |
| Canvas / EndingWindow | EndingView | **Root** / **Play Time Label** / **Death Count Label** / **Title Button** | 엔딩 패널 / 플레이 시간 TMP / 쓰러진 횟수 TMP / 타이틀로 |
| NarrationPlayer | NarrationPlayer | **Narration View** / Line Duration | NarrationWindow / 3 ([Narration](Features/Narration.md)) |
| Canvas / NarrationWindow | NarrationView | **Root** / **Label** | 반투명 띠(상단 중앙) / 문구 TMP (`MaruBuri-Regular SDF`) |
| Canvas / 목표 패널 | ObjectiveView | Root / **Label** / **Progress Label** / Completed | 패널 / 문구 TMP / 진행도 TMP / `완료` |
| ObjectivePresenter | ObjectivePresenter | **Objective Tracker** / **Objective View** | 씬의 트래커 / 목표 패널 |
| 게이트 (GateField) | AreaGate | **Blocker** / **Open Visual** | 자식 벽 / 자식 반투명 문 ([World](Features/World.md)) |
| GateField / Blocker | Cube(BoxCollider) · NonStickSurface | Material / Layer | `Gate_Closed`(불투명) / **Default** (Ignore Raycast면 화살·카메라·적 시야가 통과) |
| GateField / OpenVisual | Cube (콜라이더 제거) | Material | `Gate`(반투명) |
| GateField / TriggerGate | LocationTrigger + BoxCollider | **Location Data** / **Target Layers** / Trigger Once / Is Trigger / Layer | `LocationGate` / `Player` / 끔 / 켬 / `Ignore Raycast`, 벽 바로 뒤 |
| PlayerSpawn | Transform | 위치 / 회전 | 바닥에서 0.1 위 / Z축이 맵 안쪽 |
| SoundPlayer | SoundPlayer | Pool Size / **Output** / Min · Max Distance | 16 / `MainMixer` SFX / 2 · 30 ([Audio](Features/Audio.md)) |
| Music | AudioSource | Clip / **Output** / Volume / Play On Awake · Loop / Spatial Blend / Priority | `CHIPTUNE_Loop_The_Bards_Tale` / `MainMixer` BGM / 0.22 / 켬 · 켬 / 0 / 0 |
| GateField | GateSoundEmitter | Open / Close Sound | `Gate_Open` / `Gate_Close` |
| Canvas / 인벤토리 창 | WindowSoundEmitter | Open / Close Sound | `UI_Open` / `UI_Close` |
