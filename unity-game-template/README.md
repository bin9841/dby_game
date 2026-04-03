# Unity Game Template

이 템플릿은 새 Unity 게임 프로젝트를 빠르게 시작할 수 있도록 기본적인 폴더 구조와 샘플 스크립트를 제공합니다.  프로젝트의 명명 규칙과 폴더 구조를 정의하는 것은 협업과 유지보수에 중요하며, Unity 공식 가이드에서도 **폴더 구조를 문서화하고 일관되게 유지해야 한다**고 강조합니다【220514893275034†L134-L149】. 또한 폴더와 파일 이름에 공백을 사용하지 말고 CamelCase 와 같은 규칙을 적용하는 것이 좋습니다【220514893275034†L146-L148】.

## 사용 방법

1. **새 Unity 프로젝트 생성** – Unity Hub에서 2D 또는 3D 프로젝트를 생성합니다.
2. **이 템플릿 복사** – 이 `unity-game-template` 폴더를 프로젝트의 `Assets` 폴더 아래에 복사합니다. 이미 `Assets` 폴더가 있다면, 템플릿 내부의 `Assets` 폴더 내용을 기존 프로젝트에 병합하세요.
3. **필요한 대로 수정** – 샘플 스크립트와 폴더를 기반으로 여러분의 게임 로직과 아트를 추가해 주세요. 빈 폴더에는 `.keep` 파일이 있어 버전 관리 시스템에 포함됩니다【220514893275034†L200-L208】.

## 폴더 구조

```
unity-game-template/
└── Assets/
    ├── Art/            # 2D 스프라이트, 3D 모델, 텍스처 등
    ├── Audio/          # 음악, 사운드 효과
    ├── Materials/      # 머티리얼 및 셰이더
    ├── Prefabs/        # 프리팹 (빈 폴더 – `.keep` 파일 포함)
    ├── Scenes/         # 씬 파일들
    │   ├── MainMenu.unity (Placeholder)
    │   └── GameLevel.unity (Placeholder)
    └── Scripts/        # C# 스크립트
        ├── GameManager.cs
        ├── PlayerController.cs
        └── README.md   # 스크립트 설명
```

* 템플릿의 폴더들은 **자산 타입별로 분리**되어 있습니다. Unity의 베스트 프랙티스는 프로젝트를 이러한 자산 유형별 하위 폴더로 나누라고 권고합니다【220514893275034†L162-L170】.
* `Prefabs`, `Materials` 등 **빈 폴더**에는 `.keep` 파일이 포함되어 있어 Git과 같은 VCS가 폴더를 인식하도록 합니다【220514893275034†L200-L208】.

## 샘플 스크립트

템플릿에는 기본적인 게임 상태 관리와 플레이어 제어 로직을 위한 두 개의 스크립트가 포함되어 있습니다. 이 스크립트들은 Unity C# API를 사용하며, 더 복잡한 기능을 추가하기 위한 출발점입니다.

### GameManager.cs

`GameManager`는 게임의 **상태**를 관리하기 위한 싱글톤 클래스입니다. 상태를 `enum`으로 정의하고, `DontDestroyOnLoad` 메서드를 통해 씬 변경 시에도 객체가 파괴되지 않도록 합니다. Unity 공식 API에 따르면 `DontDestroyOnLoad`를 호출하면 **새 씬 로드시 객체를 파괴하지 않는다**고 명시되어 있습니다【333034375230076†L115-L123】. 또한 Unity에서 씬을 불러올 때는 `SceneManager.LoadScene`을 사용하며, 이는 지정된 이름이나 인덱스로 씬을 로드합니다【79130756193861†L114-L141】.

`GameManager`는 아래와 같은 기능을 포함합니다:

* `GameState` enum: 메인메뉴, 게임플레이, 일시정지, 게임오버 상태를 정의합니다【439114607077929†L106-L120】.
* 싱글톤 패턴 구현: `Instance` 정적 속성을 통해 어디에서나 접근할 수 있도록 하며, `DontDestroyOnLoad`를 호출하여 객체가 씬 간에 유지되도록 합니다【439114607077929†L132-L153】.
* `ChangeState` 메서드: 현재 상태를 새 상태로 변경하고, 상태에 따라 필요한 로직 또는 씬 전환을 수행합니다【439114607077929†L165-L185】.

### PlayerController.cs

`PlayerController`는 간단한 플레이어 이동 로직과 입력 처리를 담당합니다. 2D 물리 기반 게임을 가정하여 `Rigidbody2D` 컴포넌트에 힘을 적용하여 이동합니다. 이 스크립트는 방향키(`Horizontal`, `Vertical`) 입력을 읽고, 속도를 조절합니다. 게임에 맞게 3D로 확장하거나 점프, 애니메이션 등을 추가할 수 있습니다.

## 확장 방법

1. **여러 씬 구성** – `Scenes` 폴더에 실제 Unity 씬을 생성하고, `GameManager`의 `ChangeState` 로직에서 적절히 불러올 수 있도록 이름을 수정합니다. 예를 들어 메인 메뉴 씬을 `MainMenu`로 저장하면 `SceneManager.LoadScene("MainMenu")`로 전환할 수 있습니다【79130756193861†L139-L143】.
2. **프리팹 활용** – 오브젝트를 프리팹으로 만들어 `Prefabs` 폴더에 저장하면, 다른 씬에서도 재사용할 수 있습니다. Unity 가이드는 **프리팹을 사용하면 변경이 쉬워지고 협업 시 충돌을 줄일 수 있다**고 설명합니다【220514893275034†L258-L262】.
3. **네임스페이스 및 코드 헤더** – 팀 작업 시 네임스페이스로 스크립트를 분리하고, 스크립트 상단에 설명, 작성일 등을 기록하는 표준 헤더를 포함하면 코드를 이해하기 쉽습니다【220514893275034†L304-L316】.

## 참고 자료

* Unity 공식 가이드 – [프로젝트 구조 베스트 프랙티스](https://unity.com/how-to/organizing-your-project)
* Unity Scripting API – [SceneManager.LoadScene](https://docs.unity3d.com/ScriptReference/SceneManagement.SceneManager.LoadScene.html), [Object.DontDestroyOnLoad](https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html)

위 자료들은 폴더 구조와 코드 표준에 대한 추가 정보를 제공합니다.