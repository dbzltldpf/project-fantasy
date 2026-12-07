# Settings

## 개요
플레이어가 바꾸는 게임 설정. **프레임 제한**·**화면 모드**(드롭다운)와 **볼륨**(전체·배경음·효과음 슬라이더)이며 일시정지 메뉴에서 바꾼다. 프레임 제한은 모니터 주사율(VSync, 기본)·30·60·120·144·제한 없음, 화면 모드는 전체화면·프레임 없는 창모드(기본)·창모드(1280x720). 선택값은 `PlayerPrefs`에 저장되어 다음 실행 때도 유지된다. 테스트 패널(DevPanel) 밖에 있어 제출 빌드에서도 보인다.

## 구성 스크립트
| 파일 | 책임 |
|---|---|
| [Settings/Data/FrameRateSettingsData.cs](../../Assets/Project/Scripts/Settings/Data/FrameRateSettingsData.cs) | 프레임 제한 선택지 SO (`Options`: 표시 이름·VSync 사용·목표 프레임, `DefaultIndex`) |
| [Settings/FrameRateSettings.cs](../../Assets/Project/Scripts/Settings/FrameRateSettings.cs) | 시작 시 저장값 복원·적용, 드롭다운 선택 시 적용·저장(`Select`), 현재 선택(`CurrentIndex`) |
| [Settings/Data/DisplayModeSettingsData.cs](../../Assets/Project/Scripts/Settings/Data/DisplayModeSettingsData.cs) | 화면 모드 선택지 SO (`Options`: 표시 이름·`FullScreenMode`·창 크기, `DefaultIndex`) |
| [Settings/DisplayModeSettings.cs](../../Assets/Project/Scripts/Settings/DisplayModeSettings.cs) | 시작 시 저장값 복원·적용, 드롭다운 선택 시 적용·저장, 현재 선택(`CurrentIndex`) |
| [UI/Settings/SettingsDropdownView.cs](../../Assets/Project/Scripts/UI/Settings/SettingsDropdownView.cs) | 설정 드롭다운 공용 View: 선택지 표시(`SetOptions`), 선택 알림(`Selected`). 적용·저장은 모름 (설정마다 하나씩) |
| [Settings/VolumeSettings.cs](../../Assets/Project/Scripts/Settings/VolumeSettings.cs) | 믹서 채널 하나의 볼륨: 시작 시 저장값 복원·적용, 슬라이더 변경 시 적용·저장 (채널마다 컴포넌트 하나, 총 3개) |
| [UI/Settings/SettingsSliderView.cs](../../Assets/Project/Scripts/UI/Settings/SettingsSliderView.cs) | 설정 슬라이더 공용 View: 값(0~1)·퍼센트 글자 표시(`SetValue`), 변경 알림(`Changed`). 적용·저장은 모름 |

## 동작 흐름
```
Awake  → PlayerPrefs "Settings.FrameRate" 읽기 (없거나 범위 밖이면 DefaultIndex) → Apply
Start  → 선택지 Label 목록 → SettingsDropdownView.SetOptions(목록, CurrentIndex)  (알림 없이 값만 맞춤)
선택   → TMP_Dropdown.onValueChanged → Selected → FrameRateSettings.Select(index) → Apply → PlayerPrefs 저장

Apply(index)
  → UseVSync 켬: QualitySettings.vSyncCount = 1, Application.targetFrameRate = -1 (모니터 주사율)
  → UseVSync 끔: vSyncCount = 0, targetFrameRate = TargetFrameRate (-1 = 제한 없음)

화면 모드 (DisplayModeSettings, PlayerPrefs "Settings.DisplayMode", Awake·Start·선택 흐름은 위와 같음)
Apply(index)
  → Windowed: Screen.SetResolution(창 너비, 창 높이, Windowed)
  → 그 외: Screen.SetResolution(모니터 해상도, ExclusiveFullScreen / FullScreenWindow)

볼륨 (VolumeSettings, 채널별)
Start  → PlayerPrefs 읽기 (없으면 defaultVolume) → Apply → SettingsSliderView.SetValue (알림 없이 값만 맞춤)
드래그 → Slider.onValueChanged → 퍼센트 글자 갱신 → Changed → Select → Apply → PlayerPrefs.SetFloat
Apply(volume) → dB = Log10(max(0.0001, volume)) × 20 → AudioMixer.SetFloat(노출 파라미터, dB)   (100% = 0 dB, 0% = -80 dB 무음)
```
- `AudioMixer.SetFloat`는 `Awake`에서 무시되므로 볼륨만 `Start`에서 복원한다.
- 드래그 중에는 값이 계속 바뀌므로 `PlayerPrefs.Save`를 부르지 않는다 (종료할 때 Unity가 저장).
- PC에서는 VSync가 켜져 있으면 `targetFrameRate`를 무시하므로, 숫자 제한을 쓸 때는 VSync를 끈다.
- 적용은 `Awake`(첫 프레임 전), 드롭다운 연결은 `Start`(View의 `Awake` 이후)에서 한다.
- 처음 값을 맞출 때 `SetValueWithoutNotify`를 써서 불필요한 저장이 일어나지 않게 한다.
- `Apply`는 저장하지 않으므로 외부에서는 `Select`만 호출한다.

## 데이터 파라미터
| 대상 | 필드 | 의미 |
|---|---|---|
| FrameRateSettingsData | options (label / useVSync / targetFrameRate) | 드롭다운 순서대로: 표시 이름 / 켜면 모니터 주사율(목표 프레임 무시) / VSync를 끈 경우 목표 프레임(-1 = 제한 없음) |
| FrameRateSettingsData | defaultIndex | 저장값이 없을 때 선택지 (0 = 모니터 주사율) |
| FrameRateSettings | settingsData / dropdownView | 선택지 데이터 / 일시정지 메뉴의 드롭다운 |
| DisplayModeSettingsData | options (label / mode / windowWidth / windowHeight) | 표시 이름 / 화면 모드 / Windowed일 때 창 크기 (다른 모드는 모니터 해상도) |
| DisplayModeSettingsData | defaultIndex | 저장값이 없을 때 선택지 (1 = 프레임 없는 창모드) |
| DisplayModeSettings | settingsData / dropdownView | 선택지 데이터 / 화면 모드 드롭다운 |
| SettingsDropdownView | dropdown | 선택지를 표시할 TMP 드롭다운 |
| VolumeSettings | mixer / exposedParameter | 볼륨을 바꿀 믹서 / 믹서에 노출한 볼륨 파라미터 이름 |
| VolumeSettings | prefsKey / defaultVolume | 저장 키 / 저장값이 없을 때 볼륨 (0~1, 기본 1) |
| VolumeSettings | sliderView | 채널의 슬라이더 UI |
| SettingsSliderView | slider / valueLabel | 값 슬라이더 (0~1) / 퍼센트 글자 |

볼륨 채널:
| 줄 | Exposed Parameter | Prefs Key |
|---|---|---|
| Master (전체) | `MasterVolume` | `Settings.MasterVolume` |
| BGM (배경음) | `BGMVolume` | `Settings.BGMVolume` |
| SFX (효과음) | `SFXVolume` | `Settings.SFXVolume` |

현재 선택지 (`Data/Settings/FrameRateSettingsData`):
| # | Label | Use VSync | Target Frame Rate |
|---|---|---|---|
| 0 | 모니터 주사율 | 켬 | -1 |
| 1 | 30 | 끔 | 30 |
| 2 | 60 | 끔 | 60 |
| 3 | 120 | 끔 | 120 |
| 4 | 144 | 끔 | 144 |
| 5 | 제한 없음 | 끔 | -1 |

현재 선택지 (`Data/Settings/DisplayModeSettingsData`):
| # | Label | Mode | 창 크기 |
|---|---|---|---|
| 0 | 전체화면 | Exclusive Full Screen | — |
| 1 | 프레임 없는 창모드 | Full Screen Window | — |
| 2 | 창모드 | Windowed | 1280 x 720 |

## 에디터 설정
1. `Data/Settings`에서 `Create → ProjectFantasy → Settings → Frame Rate Settings Data` → 위 표대로 입력, Default Index 0
2. 일시정지 패널 Root 아래(DevPanel 밖)에 `UI → Dropdown - TextMeshPro` + `SettingsDropdownView`(오브젝트 `Frame`) → Dropdown 연결, 옆에 "프레임 제한" 라벨
3. **항상 켜진** 빈 오브젝트 `FrameSettings` + `FrameRateSettings` → Settings Data·Dropdown View 연결
   - 꺼진 일시정지 패널 아래에 두면 메뉴를 처음 열 때까지 `Awake`가 돌지 않아 저장값이 시작 시 적용되지 않는다.
4. 프로젝트 기본값: `Quality → PC → VSync Count = Every V Blank` (설정 스크립트가 돌기 전에도 주사율에 맞춤)
5. 화면 모드: `Create → ProjectFantasy → Settings → DisplayMode Settings Data` → 위 표대로, Default Index 1. 일시정지 패널에 드롭다운을 하나 더(`Window` + `SettingsDropdownView`, 프레임 드롭다운과 별개) 두고 `FrameSettings`에 `DisplayModeSettings` 추가 → Settings Data·Dropdown View 연결
6. `Player Settings → Resolution and Presentation`: Default Is Native Resolution 켬 (끄면 첫 실행이 기본 해상도로 고정될 수 있음), Resizable Window 켬, **Allow Fullscreen Switch 끔** (Alt+Enter 전환 차단)
7. Canvas Scaler: Scale With Screen Size, 1920 x 1080, Match 0.5 (창모드에서 하단 퀵슬롯이 잘리지 않게)
8. 볼륨 믹서: `MainMixer`의 Master·BGM·SFX 그룹 Volume 우클릭 → Expose → Exposed Parameters에서 위 표의 이름으로 변경
9. 볼륨 UI: 일시정지 패널 Root 아래 `VolumePanel`(Image, Vertical Layout Group, Content Size Fitter 가로·세로 Preferred) → 줄 3개(`Master`·`BGM`·`SFX`: Horizontal Layout Group + `SettingsSliderView`) → 이름 TMP·Slider(0~1)·값 TMP
   - Slider 루트에는 선호 크기가 없어 Layout Element로 너비·높이를 모두 준다 (안 주면 크기 0).
10. `FrameSettings`에 `VolumeSettings` 3개 → 채널 표대로 연결 (3번과 같은 이유로 패널 밖)

## 주의사항 / 확장 포인트
- 에디터 Game 창은 VSync가 기본으로 꺼져 있다. 해상도 드롭다운의 `VSync (Game view only)`를 켜야 "모니터 주사율"을 확인할 수 있다. 정확한 확인은 빌드에서 한다.
- 선택지를 줄이면 저장된 인덱스가 범위를 벗어날 수 있어 `Awake`에서 기본값으로 되돌린다.
- 드롭다운 View는 설정마다 하나씩 둔다. 두 설정이 한 View를 구독하면 한 번 선택에 둘 다 적용된다.
- `FrameRateDropdownView` → `SettingsDropdownView` 이름 변경은 GUID를 유지했다. 스크립트를 지우고 새로 만들면 씬 컴포넌트가 Missing Script가 된다.
- 화면 모드는 에디터 Game 창에 반영되지 않는다. 빌드에서 확인한다.
- 노출 파라미터 이름이 믹서와 다르면 볼륨이 바뀌지 않는다. 대소문자까지 맞춘다.
- 슬라이더가 믹서 그룹 볼륨을 덮어쓰므로 소리 균형은 믹서가 아니라 소스 볼륨에서 맞춘다 ([Audio](Audio.md)).
- 새 설정(감도 등)은 같은 구조(적용·저장 클래스 + View, 선택지가 있으면 데이터 SO)로 `Settings/`·`UI/Settings/`에 추가한다.

## 변경 이력
| 날짜 | 내용 |
|---|---|
| 2026-11-23 | 최초 작성: 프레임 제한 설정(모니터 주사율 기본, 30·60·120·144·제한 없음), 일시정지 메뉴 드롭다운, PlayerPrefs 저장 |
| 2026-11-25 | 화면 모드 설정(`DisplayModeSettings`: 전체화면·프레임 없는 창모드·창모드 1280x720), 드롭다운 View 공용화(`FrameRateDropdownView` → `SettingsDropdownView`), Alt+Enter 차단, Canvas Scaler 1920x1080 |
| 2026-12-07 | 볼륨 설정(`VolumeSettings`: 전체·배경음·효과음, 믹서 노출 파라미터), 슬라이더 공용 View(`SettingsSliderView`) |
| 2026-12-07 | 첫 실행부터 모니터 해상도로 시작 (Default Is Native Resolution 켬) |
