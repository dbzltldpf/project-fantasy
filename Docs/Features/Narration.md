# Narration

## 개요
화자 없이 화면 상단에 문구를 한 줄씩 띄우는 자막형 내레이션. 스테이지가 시작될 때 인트로 문구로 어떤 적을 어떤 무기로 상대할지 알려 주고, 보스전 안내와 엔딩 문구도 같은 방식으로 띄운다. 시간을 멈추지 않고 입력도 막지 않는다. 문구는 게임 시간 기준으로 넘어가므로 ESC 일시정지 중에는 함께 멈춘다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [Narration/Data/NarrationData.cs](../../Assets/Project/Scripts/Narration/Data/NarrationData.cs) | 내레이션 문구 묶음 SO (`Lines`, 순서대로 표시) |
| [Narration/NarrationPlayer.cs](../../Assets/Project/Scripts/Narration/NarrationPlayer.cs) | `Play(데이터)`: 줄마다 `lineDuration`초 표시 후 숨김, 재생 중 새 요청이 오면 이전 재생을 끊고 새로 시작, 끝까지 재생하면 `Finished` |
| [UI/HUD/NarrationView.cs](../../Assets/Project/Scripts/UI/HUD/NarrationView.cs) | 자막 패널 표시(`Show(문구)`)·숨김(`Hide`), 시작 시 숨김 |

연동: [Stage](Stage.md) `StageDirector.GoToStage`가 스테이지의 `intro`를, [Part Break](PartBreak.md) `PartBreakNarration`이 보스전 안내를, [Flow](Flow.md) `GameFlowPresenter`가 엔딩을 재생한다.

## 동작 흐름
```
StageDirector.GoToStage(N) → intro가 있으면 NarrationPlayer.Play(intro)
  → 재생 중인 코루틴이 있으면 정지
  → 줄마다: NarrationView.Show(줄) → lineDuration 대기 (WaitForSeconds 재사용)
  → 끝나면 NarrationView.Hide() → Finished
```
- `Finished`는 마지막 줄까지 재생했을 때만 나간다. 새 `Play`로 끊긴 재생은 알리지 않으므로, 끝을 기다리는 쪽은 자기 `Play` 직전에 구독한다 (엔딩).
- `WaitForSeconds`는 게임 시간 기준이라 `Time.timeScale` 0(일시정지)이면 멈췄다가 재개하면 이어진다. 배속도 그대로 적용된다.
- 재시작(`Retry`)은 `GoToStage`를 거치지 않아 인트로가 다시 나오지 않는다.

## 데이터 파라미터
| 대상 | 필드 | 기본값 | 의미 |
|---|---|---|---|
| NarrationData | lines | — | 한 줄씩 표시할 문구 (순서대로) |
| NarrationPlayer | narrationView | — | 자막 UI |
| NarrationPlayer | lineDuration | 3 | 한 줄 표시 시간 (초) |
| NarrationView | root / label | — | 자막 패널 루트 / 문구 TMP |

현재 내레이션 (`Data/Narration`):
| 에셋 | 재생 시점 |
|---|---|
| Minion | 스테이지 1 인트로 (한손검, 우클릭 방패 막기 안내) |
| Rogue | 스테이지 2 인트로 (활) |
| Warrior | 스테이지 3 인트로 (양손검) |
| Mage | 스테이지 4 인트로 (지팡이, 마법책 강화 안내) |
| Boss | 스테이지 5 인트로 (부위 파괴 조건·노릴 부위 안내) |
| Boss_ArmorBlocked | 보스 체력이 하한에 막혔을 때 (부위를 부수라는 안내) |
| Boss_ArmorBroken | 보스 첫 부위 파괴 (이제 쓰러뜨릴 수 있다는 안내) |
| Ending | 전체 클리어 후 엔딩 화면 전 ("대장이 쓰러졌다." / "모든 무기가 이제 손에 익었다." / "진짜 모험은, 지금부터다.") |

## 에디터 설정
1. `Data/Narration`에서 `Create → ProjectFantasy → Narration → Narration Data` → Lines 입력
2. Canvas 아래 `NarrationWindow`(+ `NarrationView`, 항상 켜 둠) → 자식 `Root`(반투명 Image, 상단 중앙) → 자식 `Label`(TMP, `MaruBuri-Regular SDF`, 가운데 정렬)
3. `NarrationView`는 Root가 아닌 부모에 붙인다 (Awake에서 Root를 끄므로)
4. 일시정지 패널보다 위쪽 계층(먼저 그려짐)에 두어 일시정지 메뉴가 자막을 덮게 한다
5. 빈 오브젝트 `NarrationPlayer` + `NarrationPlayer` → Narration View 연결
6. `StageDirector` → Narration Player 연결, Stages마다 Intro 연결

## 주의사항 / 확장 포인트
- 새 상황 문구도 `NarrationData`를 만들어 `Play`하면 된다. 재생 뒤에 이어질 동작이 있으면 `Finished`를 쓴다.
- 문구 길이에 따라 표시 시간을 바꾸려면 `NarrationPlayer`에서 줄 길이 기반으로 대기 시간을 계산한다 (지금은 고정).

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-11-19 | 최초 작성: 자막형 내레이션(데이터·재생기·자막 UI), 스테이지 인트로 5종 |
| 2026-11-23 | 인트로 문구 정리 (Warrior: 양손검으로 방패를 깰 수 있다는 안내) |
| 2026-11-25 | Minion 인트로에 방패 막기, Mage 인트로에 마법책 강화 안내 한 줄씩 |
| 2026-12-04 | `NarrationPlayer.Finished`, 보스 인트로에 부위 파괴 조건, 보스전 안내 2종(`Boss_ArmorBlocked`·`Boss_ArmorBroken`), 엔딩 내레이션(`Ending`) |
