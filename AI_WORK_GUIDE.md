# AI_WORK_GUIDE.md

> 작업 시작 순서: 이 문서를 읽고 [RimWorldModBase 공통 개발 규칙](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD) 및 현재 작업에 맞는 공통 스킬을 확인한다. 공통 규칙을 이 파일에 복사하지 않는다.

## 프로젝트 개요

- 모드 이름: LWM's Deep Storage
- PackageId: `LWM.DeepStorage`
- 저장소: https://github.com/RimWorldLilly/RimWorld-LWM.DeepStorage
- 기본 브랜치: `master`
- 지원 대상: RimWorld 1.7 전용
- 런타임 의존성: Harmony 3.0
- 코드 네임스페이스: `LWM.DeepStorage`

## 구조

| 경로 | 역할 |
|---|---|
| `Source/` | C# 코드 및 SDK 스타일 프로젝트 |
| `Defs/` | 저장고 ThingDef, DesignationCategoryDef, StatDef |
| `Patches/` | 다른 모드 및 게임 Def 호환성용 XML 패치 |
| `Languages/` | 영어, 중국어(번체), 프랑스어, 독일어, 러시아어 |
| `Textures/` | 저장고 그래픽 |
| `About/` | 모드 메타데이터와 소개 이미지 |
| `Assemblies/` | 빌드 산출물 및 포함 라이브러리 |
| `Texture_Files/` | 원본 작업용 이미지 파일 |

## 핵심 코드

- `Source/ModInit.cs`: Def 로드 후 중복 Deep Storage CompProperties를 정리하고 설정을 초기화하며 Harmony 패치를 적용한다.
- `Source/ModSettings.cs`: 전역 모드 설정, 설정 저장 및 Deep Storage Def 초기화를 담당한다.
- `Source/ModSettings_Per_DSU.cs`: 개별 저장고 설정 창과 Def별 설정 직렬화를 담당한다.
- `Source/DefChangeTracker.cs`: 저장고별 변경 값과 기본값을 저장하고 복원한다.
- `Source/CompDeepStorage.cs`: 저장고 단위의 적재, 용량, 필터 및 UI 동작을 담당한다.
- `Source/MapComponentDS.cs`: 지도별 저장고 캐시와 건설 청사진/프레임 임시 설정을 관리한다.
- `Source/Patch_ScribeExtractor_DefFromNode_ThingDef.cs`: 개별 저장고 ThingFilter 설정을 읽을 때만 누락된 ThingDef 참조를 무시한다.

## 설정 역직렬화 보호

관련 호출 순서는 반드시 유지한다.

1. `ModInit`에서 Harmony 인스턴스를 만든다.
2. `Patch_ScribeExtractor_DefFromNode_ThingDef.Install(harmony)`를 호출한다.
3. 그 다음에 `Settings.DefsLoaded()`를 호출한다.
4. 일반 Harmony 패치는 설정 초기화 뒤 `harmony.PatchAll()`로 적용한다.

기존 오류의 호출 경로는 `Settings.DefsLoaded -> ModSettings.ExposeData -> Dialog_DS_Settings.ExposeDSUSettings -> DefChangeTracker.ExposeSettingDeep<ThingFilter> -> ThingFilter.ExposeData`이다. 저장된 필터에 현재 로드되지 않은 ThingDef가 있으면 RimWorld의 `ScribeExtractor.DefFromNode<ThingDef>`가 오류를 기록한다. 새 보호 코드는 ThingFilter 설정을 읽는 동안에만 해당 generic 메서드에 개입하고, 허용 목록의 null 항목을 제거한다. 다른 Def 역직렬화에 대한 오류 처리는 변경하지 않는다.

이 코드는 설정 전체를 초기화하지 않는다. 유효한 필터 항목과 나머지 설정은 유지한다. 누락된 항목은 경고 로그에 기록된다.

## 최근 소스 저장소 포팅 주의

`RimWorldLilly/LWM.DeepStorage`의 첫 커밋(`f1eb675caeffd2823cdca71bb94a23188e94487a`)은 원본 C# 프로젝트가 아니라 DLL 역컴파일 산출물이다. 반복자 구현이 `<...>d__N` 형태의 생성 타입을 직접 생성하는 코드로 남아 있고, `rect..ctor` 같은 컴파일 불가능한 구문도 포함한다. 반복자 상태 머신 구현 자체도 저장소에 포함되어 있지 않다.

따라서 그 저장소의 C# 파일을 일괄 복사해 기존 소스를 덮어쓰면 빌드가 실패하거나 동작을 잃을 수 있다. 새 소스는 API 및 동작 비교 자료로 사용하고, 원본 소스가 복원되거나 각 메서드의 동작이 독립적으로 재구성·테스트되기 전에는 생성 코드가 남은 파일을 교체하지 않는다. 현재 이 저장소는 이전 원본 소스의 기능을 보존하면서 프로젝트 구조와 빌드 설정을 RimWorld 1.7 기준으로 전환한다. 최신 역컴파일 코드에서 명확하게 확인된 변경은 별도 검증 후 단계적으로 포팅한다.

## 빌드와 테스트

- 로컬 빌드: 모드 루트에서 `Build.bat`
- 프로젝트: `Source/LWM.DeepStorage.csproj`
- 대상 프레임워크: `net10.0`
- 게임 참조: RimWorld 루트의 `Assembly-CSharp.dll`, `UnityStubs.dll`
- Harmony 참조: Workshop `2009463077/1.7/Assemblies/0Harmony.dll`
- 추가 포함 참조: `Assemblies/IHoldMultipleThings.dll`
- GitHub Actions: `.github/workflows/build.yml`

빌드 성공 여부와 실제 게임 런타임 테스트 여부를 분리해서 보고한다. 로컬 테스트를 하지 않았다면 완료했다고 표현하지 않는다.

## 알려진 테스트 시나리오

1. 해당 저장장비를 정의한 모드를 활성화한 상태에서 기존 Deep Storage 설정을 로드한다.
2. 해당 장비 모드를 비활성화하되 Deep Storage의 개별 저장고 설정은 유지한 채 게임을 시작한다.
3. 로그에 `Could not load reference to Verse.ThingDef` 오류가 발생하지 않는지 확인한다.
4. 같은 저장고의 유효한 허용 품목 필터가 유지되는지 확인한다.
5. 다른 설정 로드 오류는 계속 정상적으로 보고되는지 확인한다.

## 변경 시 주의

- `PackageId`와 Harmony ID는 유지한다.
- 설정 키 이름(`DSU_<defName>_<key>`)을 임의로 변경하지 않는다.
- 저장고 필터 복구 범위를 다른 저장 데이터로 확대하지 않는다.
- 사용자에게 노출되는 기능을 추가/삭제하면 README와 CHANGELOG를 같은 작업에서 갱신한다.
- About description, 언어별 README, `modVersion` 및 CHANGELOG는 RimWorldModBase 문서·릴리스 기준을 따른다.
