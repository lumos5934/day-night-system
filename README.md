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

씬에 `EnvironmentManager`를 배치하고, 낮/밤 전환에 관여할 `EnvironmentLight` 들을 배열에 등록합니다.

```
[SerializeField] private EnvironmentLight[] _environmentLights;
```

<br>

`EnvironmentLight`는 `Light` 또는 `Light2D` 컴포넌트가 붙은 오브젝트에 함께 붙여서 사용합니다.

```csharp
public class EnvironmentLight : MonoBehaviour
```
<br>

`_dayStartHour`, `_nightStartHour`, `_transitionHour`, `_transitionCurve`로 낮/밤 시작 시각과 전환 구간, 전환 커브를 조절하고, `_timeFlowEnabled`와 `_realSecondsPerGameDay`로 시간 흐름 여부와 하루 길이를 조절합니다.

<br>
<br>


## 📖 API

### EnvironmentManager

**`CurrentHour`** : 현재 게임 내 시각(0~24)을 반환합니다. <br>
**`IsDayTime()`** : 현재 시각이 낮 구간인지 여부를 반환합니다. 전환 구간 중에도 `_nightStartHour` 기준으로만 판정합니다. <br>

<br>

### EnvironmentLight

**`Apply(float t)`** : 전환 값 `t`(0: 낮, 1: 밤)를 받아 `_dayColor`/`_nightColor`, `_dayIntensity`/`_nightIntensity`를 보간해 `Light`/`Light2D`에 적용합니다. 두 컴포넌트 중 존재하는 것에만 적용됩니다. <br>
