<p align="center"><img src="Assets/Project/Art/Textures/AppIcon.png" width="160" alt="뼈 때리는 모험 아이콘"></p>

# 뼈 때리는 모험 (Project Fantasy)

적마다 통하는 무기가 다른 3인칭 액션 게임입니다. 한손검, 활, 양손검, 지팡이를 차례로 익히며 해골 진영 네 곳을 돌파하고, 마지막에는 갑옷을 두른 대장의 부위를 부숴 쓰러뜨립니다.

- **엔진**: Unity 6000.3.9f1 (URP 17.3, Input System, AI Navigation)
- **플랫폼**: Windows (키보드·마우스)
- **설계 문서**: [Docs/README.md](Docs/README.md)

## 다운로드와 실행
1. [Releases](../../releases)에서 `Project_Fantasy_v0.1.0.zip`을 받습니다. (`Source code`는 게임이 아니라 소스 코드입니다.)
2. 압축을 풀고 `Project_Fantasy.exe`를 실행합니다.

| 실행할 때 뜰 수 있는 창 | 대처 |
|---|---|
| Windows의 PC 보호 | 서명이 없는 실행 파일이라 나타납니다. `추가 정보` → `실행`을 누릅니다. |

## 테스트 메뉴
원하는 장면을 바로 확인할 수 있도록, 개발할 때 쓰던 **테스트 메뉴를 일부러 넣어** 배포합니다. 쓰지 않으면 일반 플레이와 똑같습니다.

게임을 시작한 뒤 **ESC**를 누르면 일시정지 메뉴에 테스트 버튼이 함께 나옵니다. 배속을 뺀 버튼은 누르면 바로 실행되고 일시정지가 풀립니다.

| 버튼 | 동작 |
|---|---|
| 이전 스테이지 / 다음 스테이지 | 해당 스테이지의 시작 지점으로 이동합니다. 적과 목표가 초기화되고 체력이 가득 찹니다. |
| 무적 | 피해를 받지 않습니다. 다시 누를 때까지 유지됩니다. |
| 적 전멸 | 현재 스테이지의 적을 모두 처치합니다. 목표가 완료되어 출구와 게이트가 열립니다. |
| 적 강타 | 적에게 최대 체력만큼 피해를 줍니다. 방어력은 그대로 적용됩니다. |
| 즉사 | 플레이어가 쓰러집니다. 잠시 뒤 현재 스테이지를 다시 시작합니다. |
| 배속 | 1배 → 2배 → 0.5배 순서로 바뀝니다. ESC로 메뉴를 닫으면 적용됩니다. |
| 종료 | 타이틀 화면으로 돌아가고 진행 상황이 초기화됩니다. |

### 보고 싶은 장면으로 바로 가기
| 확인할 내용 | 방법 |
|---|---|
| 보스전 | `다음 스테이지`를 네 번 사용합니다. |
| 보스 부위 파괴 | 보스전에서 `적 강타`를 누릅니다. 부위를 부수기 전이면 보스 체력이 절반에서 멈추고, 노려야 할 부위가 강조됩니다. |
| 엔딩 | 보스전에서 `적 전멸`을 누르고, 열린 출구를 지나 게이트로 들어갑니다. |
| 사망과 재시작 | `즉사`를 누릅니다. |

## 조작법
게임 중 ESC 메뉴에서도 볼 수 있습니다.

| 키 | 동작 |
|---|---|
| WASD | 이동 |
| Left Shift (누르고 있기) | 달리기 |
| Space | 점프 |
| Left Ctrl | 회피 (회피 중 무적) |
| 마우스 왼쪽 | 공격 / 발사 / 마법 |
| 마우스 오른쪽 (누르고 있기) | 방패 가드, 활·석궁 조준, 지팡이 마법진 |
| 마우스 휠 | 카메라 거리 |
| E | 줍기 |
| 1 ~ 8 | 퀵슬롯 |
| I / K | 인벤토리 / 무기 숙련도 |
| ESC | 일시정지, 조작법, 설정(볼륨·화면 모드·프레임 제한) |

시작할 때 퀵슬롯은 1 회복약, 2 한손검, 3 양손검, 4 활, 5 한손 석궁, 6 양손 석궁, 7 완드, 8 지팡이입니다.

## 스테이지
각 진영의 적은 정해진 종류의 무기에만 피해를 입습니다. 다른 무기로 때리면 "무효"가 표시됩니다.

| 스테이지 | 적 | 통하는 무기 | 특징 |
|---|---|---|---|
| 1 | Minion | 한손검, 맨손 | 방패로 막기 익히기 |
| 2 | Rogue | 활, 석궁 | 멀리서 쏘는 적 |
| 3 | Warrior | 양손검 | 방패를 깨는 가드 파괴 |
| 4 | Mage | 지팡이, 완드 | 마법책을 함께 들면 마법 강화 |
| 5 | 대장 | 제한 없음 | 몸통·머리·왼팔 중 한 곳을 부숴야 처치 가능 |

## 주요 구현
| 기능 | 내용 | 문서 |
|---|---|---|
| 액션 타임라인 | 판정·소리·캔슬 구간을 프레임 단위로 편집하는 에디터 툴과 칼날 궤적 판정 | [Combat](Docs/Features/Combat.md) |
| 보스 부위 파괴 | 맞은 부위 판별, 부위별 내구도, 파괴에 따른 모델·방패 변화와 그로기 | [Part Break](Docs/Features/PartBreak.md) |
| 적 AI | 상태 머신 기반 감지·추격·공격·막기·귀환, 근접·사격·시전 전투 방식 교체 | [Enemy](Docs/Features/Enemy.md) |
| 원거리 전투 | 활 당기기, 포물선 궤적 미리보기, 가까운 적을 쏠 때의 발사 위치 보정 | [Ranged Combat](Docs/Features/RangedCombat.md) |
| 장비와 성장 | 등급·티어·랜덤 능력치, 무기 종류별 숙련도와 장착 조건 | [Weapon](Docs/Features/Weapon.md), [Mastery](Docs/Features/Mastery.md) |
| 스테이지 진행 | 맵 하나를 다시 쓰는 5스테이지, 목표 자동 생성, 사망 시 재시작 | [Stage](Docs/Features/Stage.md) |

## Unity에서 프로젝트 열기
게임만 해 보려면 필요 없는 과정입니다. 위의 빌드에는 모든 에셋이 들어 있습니다.

1. Git LFS를 설치한 뒤 저장소를 클론합니다.
2. Unity 6000.3.9f1로 열고 `Assets/Project/Scenes/Main.unity`를 엽니다.

Unity Asset Store 에셋은 원본을 재배포할 수 없어 저장소에 넣지 않았습니다. 그대로 열면 나무 울타리와 마법·타격 이펙트가 빠져 보입니다. 아래 에셋을 스토어에서 받아 해당 위치에 두면 대부분 복구됩니다.

| 에셋 | 위치 |
|---|---|
| RPG Poly Pack - Lite | `Assets/RPGPP_LT` |
| Magic effects pack (Hovl Studio) | `Assets/Hovl Studio` |

착탄 마커 등에 쓴 텍스처 3개(`Assets/Project/Art`의 `Circle2`, `Crystal1_Normal`, `Flare`)도 같은 이유로 빠져 있습니다.

## 서드파티 에셋

### 모델·애니메이션·이펙트
| 에셋 | 용도 | 제작자 | 라이선스 |
|---|---|---|---|
| KayKit (캐릭터, 스켈레톤, 무기, 애니메이션, Medieval Hexagon) | 플레이어, 적, 무기, 보스 진영 울타리, 게임 아이콘 | Kay Lousberg (www.kaylousberg.com) | CC0 (`Assets/ThirdParty/KayKit/` 각 팩의 License.txt) |
| RPG Poly Pack - Lite | 나무 울타리 | Gigel3d | Unity Asset Store EULA |
| Magic effects pack | 마법·타격 이펙트 | Hovl Studio | Unity Asset Store EULA |

### 폰트
| 폰트 | 용도 | 제작자 | 라이선스 | 출처 |
|---|---|---|---|---|
| Black Han Sans | 제목 | The Black Han Sans Project Authors (Zess Type) | [OFL 1.1](Assets/ThirdParty/Fonts/BlackHanSans/OFL.txt) | https://github.com/zesstype/Black-Han-Sans |
| Pretendard (Regular, Bold) | 본문, HUD | Kil Hyung-jin (orioncactus) | [OFL 1.1](Assets/ThirdParty/Fonts/Pretendard/LICENSE.txt) | https://github.com/orioncactus/pretendard |
| MaruBuri (Regular) | 대화창 | NAVER Corporation | [OFL 1.1](Assets/ThirdParty/Fonts/MaruBuri/LICENSE.txt) | https://help.naver.com/service/30016/contents/18088?osType=PC&lang=ko |

- 폰트 파일과 라이선스 원문은 `Assets/ThirdParty/Fonts/`에 함께 둔다. TMP 폰트 에셋은 Dynamic(실행 중 글리프 생성).

### UI
| 에셋 | 제작자 | 라이선스 | 출처 |
|---|---|---|---|
| UI pack: RPG extension | Kenney Vleugels | [CC0](Assets/ThirdParty/Kenney/UIPack/license.txt) (크레딧 권장) | https://www.kenney.nl |

### 오디오
| 에셋 | 용도 | 제작자 | 라이선스 | 출처 |
|---|---|---|---|---|
| Impact Sounds / RPG Audio / Sci-Fi Sounds | 효과음 | Kenney Vleugels | CC0 (`Assets/ThirdParty/Kenney/Sounds/` 각 팩의 License.txt) | https://www.kenney.nl |
| The Bard's Tale (Chiptune, Loop) | BGM | RandomMind | [CC0](Assets/ThirdParty/Music/RandomMind/License.txt) | https://opengameart.org/content/chiptune-medieval-the-bards-tale |
