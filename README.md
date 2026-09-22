# DayNightSystem

DayNightSystem은 게임 내 시간 흐름과 낮/밤 전환을 관리하는 패키지 입니다. `EnvironmentManager`가 시간을 흐르게 하고 낮/밤 전환 값을 계산하면, 각 `EnvironmentLight`가 그 값을 받아 자신의 `Light`/`Light2D` 컴포넌트에 색상과 광량을 보간 적용합니다.

- [📦 Dependencies](#-dependencies)
- [🔧 Usage](#-usage)
- [📖 API](#-api)

<br>
<br>


## 📦 Dependencies
* **URP**


<br>
<br>


## 🔧 Usage

<img width="455" height="346" alt="image" src="https://github.com/user-attachments/assets/1489e888-58a1-400c-a1aa-b9d9bf70da2f" /> <br>
씬에 `EnvironmentManager`를 배치하고, 낮/밤 전환에 관여할 `EnvironmentLight` 들을 배열에 등록합니다.
```
[SerializeField] private EnvironmentLight[] _environmentLights;
```

<br>


<img width="457" height="319" alt="image" src="https://github.com/user-attachments/assets/45bb43a8-1d51-444a-8a90-ebffbea70ca4" /><br>

`EnvironmentLight`는 `Light` 또는 `Light2D` 컴포넌트가 붙은 오브젝트에 함께 붙여서 사용합니다.

```csharp
public class EnvironmentLight : MonoBehaviour
```

<br>
<br>


## 📖 API

### EnvironmentManager

**`CurrentHour`** : 현재 게임 내 시각(0-24)을 반환합니다. <br>
**`IsDayTime()`** : 현재 시각이 낮 구간인지 여부를 반환합니다. 전환 구간 중에도 `nightStartHour` 기준으로만 판정합니다. <br>
**`environmentLights`** : 낮/밤 전환에 관여할 EnvironmentLight 배열. <br> 
**`dayStartHour`** : 낮이 시작되는 시각(0-24). <br> 
**`nightStartHour`** : 밤이 시작되는 시각(0-24). <br> 
**`transitionHour`** : 낮↔밤 전환에 걸리는 시간(시간 단위). <br> 
**`transitionCurve`** : 전환 진행도(0-1)에 적용되는 보간 커브. <br> 
**`timeFlowEnabled`** : 시간 자동 흐름 여부. <br> 
**`realSecondsPerGameDay`** : 게임 내 하루(24시간)에 대응하는 실제 초. <br> 
**`currentHour`** : 현재 게임 내 시각의 초기값이자 저장 필드. <br>

<br>

### EnvironmentLight

**`Apply(float t)`** : 전환 값 t(0: 낮, 1: 밤)를 받아 dayColor/nightColor, dayIntensity/nightIntensity를 보간해 Light/Light2D에 적용합니다. 두 컴포넌트 중 존재하는 것에만 적용됩니다. <br> 
**`dayColor`** : 낮 상태의 색상. <br> 
**`nightColor`** : 밤 상태의 색상. <br> 
**`dayIntensity`** : 낮 상태의 광량. <br> 
**`nightIntensity`** : 밤 상태의 광량. <br>

<br>
