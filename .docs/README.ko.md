# Unused Asset Finder

[English](../README.md) · [Русский](README.ru.md) · [日本語](README.ja.md) · [简体中文](README.zh-Hans.md) · **한국어** · [Deutsch](README.de.md) · [Español](README.es.md) · [Português](README.pt.md)

*이 문서는 기계 번역입니다. [영어판](../README.md)과 내용이 다르면 영어판이 옳습니다.*

> [!CAUTION]
> # ⚠️ 사용하기 전에 프로젝트를 백업하세요 ⚠️
>
> 이 도구는 프로젝트에서 파일을 옮깁니다. 이 도구로 무언가를 제거하기 **전에** 프로젝트 폴더 전체를 안전한 곳에 복사하거나 버전 관리에 커밋하세요.

> [!WARNING]
> **이 프로젝트는 AI(Claude)의 도움을 매우 많이 받아 작성되었습니다.** 작성자는 코드 품질을 보증하지 않으며, 이 도구는 순전히 작성자 자신의 필요를 위해 만든 것이므로 지원을 보장하지 않습니다.
>
> - **AI가 작성한 것은 코드와 글뿐입니다.** 이 프로젝트에는 모델, 텍스처, 이미지 등 생성된 에셋이 전혀 없습니다.
> - **도구 자체는 AI를 사용하지 않으며 어디로도 아무것도 보내지 않습니다.** 전부 사용자의 컴퓨터에서 실행되고 네트워크 요청을 하지 않습니다. 에셋이 컴퓨터 밖으로 나가지 않습니다.
> - **인터페이스 번역은 기계 번역**이며 원어민의 검수를 받지 않았습니다. 수정 제안을 환영합니다.
> - **파일은 바로 삭제되지 않습니다.** 기본적으로 제거한 것은 `Assets` 옆의 백업 폴더로 옮겨지며 *백업…* 메뉴에서 되돌릴 수 있습니다. 두 보고서는 아무것도 변경하지 않습니다. 그래도 사용에 따른 위험은 사용자가 부담하며, 프로젝트 백업을 보관하세요.
> - **무료이며 앞으로도 무료입니다.** 작성자는 이 도구로 절대 돈을 받지 않으며, 라이선스 때문에 다른 누구도 소스를 닫고 판매할 수 없습니다. [라이선스](#라이선스)를 참고하세요.
> - 이 안내문은 일부러 맨 위에 두었습니다. AI로 만든 프로젝트를 피하신다면, 이 도구를 쓰지 않기로 여기서 결정하시면 됩니다.

임포트한 에셋(Booth 패키지, 셰이더 라이브러리, 예전 버전의 아바타)이 쌓인 Unity 프로젝트를 정리하기 위한 에디터 도구입니다.

- **Unused Assets** — 아무것도 사용하지 않는 에셋 파일을 찾아 프로젝트 밖의 백업 폴더로 옮깁니다. 거기서 복원할 수 있습니다.
- **Duplicate Files** — 내용이 완전히 같은 파일을 나열합니다.
- **Texture Report** — 어떤 텍스처가 비디오 메모리와 디스크 공간을 가장 많이 차지하는지 보여 줍니다.

Unity **2022.3**(VRChat)과 **Unity 6**에서 동작합니다. VRChat SDK, VRCFury, Modular Avatar에 의존하지 않습니다. 이들의 컴포넌트도 다른 컴포넌트와 똑같이 읽습니다.

인터페이스 언어: English, Русский, 日本語, 简体中文, 한국어, Deutsch, Español, Português. 언어는 시스템 설정을 따릅니다. 각 창 위쪽의 팝업에서 바꿀 수 있습니다.

## 설치

**VRChat Creator Companion.** <https://pacmard.github.io/UnusedAssetFinder/> 를 열고 *Add to VRChat Creator Companion*을 누르거나, VCC에서 저장소를 직접 추가합니다(Settings → Packages → Add Repository).

```
https://pacmard.github.io/UnusedAssetFinder/index.json
```

그런 다음 *Manage Project*에서 프로젝트에 **Unused Asset Finder**를 추가합니다.

**Package Manager, git URL.** Window → Package Manager → **+** → *Add package from git URL…*

```
https://github.com/Pacmard/UnusedAssetFinder.git
```

**Unitypackage.** [최신 릴리스](https://github.com/Pacmard/UnusedAssetFinder/releases/latest)에서 `com.pacmard.unused-asset-finder-<버전>.unitypackage`를 내려받아 엽니다(또는 Assets → Import Package → Custom Package…). `Assets/UnusedAssetFinder`에 설치됩니다. 더 새로운 버전을 임포트하면 이전 버전을 대체합니다.

**수동.** `Editor` 폴더를 `Assets` 아래 아무 곳에나 복사합니다.

설치 방법은 하나만 사용하세요. 프로젝트에 도구가 두 벌 있으면 충돌합니다.

세 도구는 모두 `Tools → Unused Asset Finder` 아래에 있습니다.

## Unused Assets — 미사용 에셋

`Tools → Unused Asset Finder → Unused Assets`

프로젝트에서 아무것도 사용하지 않는 에셋 파일을 나열하고, 선택한 파일을 프로젝트 밖으로 옮깁니다.

다음 중 하나에서 도달할 수 있으면 에셋은 **사용 중**으로 간주됩니다.

- `Assets` 아래의 모든 씬 — 오브젝트, 컴포넌트(숨겨진 필드와 서드파티 컴포넌트 포함), 머티리얼과 이전에 쓰던 셰이더에서 남아 있는 텍스처, 셰이더 기본 텍스처, 애니메이터 컨트롤러, 동기화된 레이어, 오버라이드 컨트롤러, 머티리얼을 바꾸는 클립, ScriptableObject, 프리팹 인스턴스와 그 원본 프리팹, 베이크된 라이팅
- 프로젝트 설정 — 아이콘, 스플래시 로고, 커서, 렌더 파이프라인 에셋, 프리로드 에셋
- `Resources` 폴더 안의 에셋 또는 AssetBundle에 할당된 에셋
- 모든 프리팹. 씬에 배치되었는지와 관계없습니다(옵션, 기본으로 켜짐)
- 텍스트: 에셋의 GUID나 경로(`Assets/…`)를 담고 있는 필드. JSON처럼 더 긴 텍스트 안에 있는 경우도 포함합니다. Addressables와 많은 도구가 이런 방식으로 에셋을 참조합니다
- Addressables 설정(`Assets/AddressableAssetsData`): 모든 그룹의 모든 항목. 폴더 전체 항목도 포함합니다

기본적으로 머티리얼과 텍스처를 검사합니다. 모델, 메시, 애니메이션(클립, 컨트롤러, 아바타 마스크), 오디오, 프리팹은 설정에서 켤 수 있습니다.

**추적하지 않는 것:** 코드에서 만드는 참조(`Resources.Load("name")`, 실행 중에 조합되는 경로). 그런 폴더는 제외 목록에 넣으세요.

### 사용 방법

1. 절대 건드리면 안 되는 폴더(예: 셰이더 라이브러리)를 *제외 폴더*에 추가합니다.
2. **프로젝트 스캔**. 저장하지 않은 씬이 있으면 먼저 저장할지 묻습니다. 스캔은 모든 씬을 열고, 끝나면 열려 있던 씬을 되돌려 놓습니다.
3. 목록을 검토합니다. 유형별 또는 **폴더별**로 볼 수 있으며, 폴더별 보기에서는 각 폴더에서 얼마나 미사용인지 보여 줍니다('확인한 파일 전부 미사용 (214)'는 방치된 Booth 패키지에서 흔히 보이는 표시입니다). **큰 것부터**는 파일 크기순으로 정렬합니다.

   임포트한 의상에는 프리팹이 함께 들어 있고, 의상을 어떤 아바타에도 입히지 않았더라도 그 프리팹이 의상의 머티리얼과 텍스처를 "사용 중"으로 만듭니다. 스캔이 끝나면 창에 **어떤 씬에도 배치되지 않은 프리팹에서만 쓰이는** 파일 수와 디스크 공간이 표시됩니다. **이것도 표시**를 누르면 다시 스캔하지 않고 그 파일들을 목록에 추가합니다(이때 프리팹 옵션이 꺼집니다). 프리팹 자체는 남습니다. 프리팹이 사용하는 것을 삭제하면 머티리얼이 빠진 상태가 되므로, 더 이상 필요 없는 의상에만 사용하세요.
4. 없앨 것에 체크합니다. *모두 선택*은 **스크립트에서 사용할 수 있음** 그룹(`Resources`, `Editor`, `Gizmos`, `Editor Default Resources` 안의 에셋)을 건너뜁니다. 확실하다면 직접 체크하세요.
5. **선택 항목을 백업 폴더로 이동**.

어떤 것이 왜 목록에 *없는지* 궁금하다면 **왜 사용 중인가요?** 에 끌어다 놓으세요. 그것을 붙잡고 있는 참조 사슬이 표시됩니다.

**내보내기**는 목록을 클립보드에 복사하거나 CSV로 저장합니다.

### 안전

- 삭제한 파일은 폴더 구조와 `.meta` 파일과 함께 `Assets` 옆의 `UnusedAssets_Backup/<날짜>/`로 옮겨집니다. **백업…** 에는 백업과 크기가 나열됩니다. *복원*은 백업 하나를 되돌려 놓습니다. GUID가 유지되므로 모든 참조가 다시 동작합니다. 프로젝트가 버전 관리 중이라면 이 폴더를 `.gitignore`에 추가하세요. (대신 휴지통을 사용할 수도 있습니다.)
- 백업은 삭제할 때까지 디스크 공간을 차지합니다. **백업… → 영구 삭제…** 또는 *모든 백업 삭제*로 지울 수 있습니다. 백업이 1GB에 이르면 창에서 알려 줍니다.
- 씬을 스캔하지 못했을 때(손상된 파일, 해결되지 않은 병합 충돌), 스캔이 취소되었을 때, 스캔 이후 프로젝트가 변경되었을 때는 삭제가 비활성화됩니다.
- **스크립트가 없는** 컴포넌트는 읽을 수 없으므로, 그런 컴포넌트만 참조하는 것은 미사용으로 보입니다. 보통 프로젝트에 VRChat SDK / VRCFury / Modular Avatar가 설치되어 있지 않다는 뜻입니다. 도구가 경고를 표시하고 삭제 전에 명시적인 확인을 요구합니다.

### 디스크 공간 되찾기

Unity는 삭제한 에셋의 임포트 캐시를 에디터를 다시 시작할 때까지 `Library/Artifacts`에 보관합니다. **임포트 캐시 정리…** 는 캐시를 버리도록 에디터를 다시 시작하거나, (Windows에서는) 캐시 전체를 삭제하고 Unity가 프로젝트를 다시 임포트하게 합니다.

## Duplicate Files — 중복 파일

`Tools → Unused Asset Finder → Duplicate Files`

`Assets` 아래에서 내용이 바이트 단위로 완전히 같은 파일(예: 여러 패키지에 함께 들어 있는 같은 텍스처)을, 여분의 사본이 차지하는 공간과 함께 나열합니다. 사본마다 임포트 설정이 다른 묶음은 표시됩니다.

이것은 보고서이며 아무것도 변경하지 않습니다. 아무것도 사용하지 않는 사본은 *Unused Assets*에 나타나며 거기서 제거할 수 있습니다. 사용 중인 사본을 없애려면 먼저 그것을 사용하는 대상이 다른 사본을 가리키도록 바꾸세요.

## Texture Report — 텍스처 보고서

`Tools → Unused Asset Finder → Texture Report`

현재 빌드 플랫폼용으로 임포트된 상태에서 차지하는 비디오 메모리 순으로 텍스처를 나열하고, 크기, 포맷, 밉맵, 원본 이미지 크기를 보여 줍니다. 압축되지 않은 텍스처는 표시됩니다. *사용 중만*은 아무것도 사용하지 않는 텍스처를 숨깁니다(그런 텍스처는 *Unused Assets*에서 제거합니다).

이것은 보고서이며 아무것도 변경하지 않습니다. 비디오 메모리는 임포트된 크기와 포맷으로 추정한 값입니다.

## 알려진 문제

- Unity 6에서는 창이 라틴 문자가 아닌 언어의 텍스트를 그릴 때 `Assertion failed on expression: '!(o->TestHideFlag(Object::kDontSaveInEditor) …'`가 가끔 콘솔에 기록될 수 있습니다. 에디터 자체의 폰트 캐시에서 나오는 것이며 해롭지 않습니다.

## 개발

EditMode 테스트는 `Tests/Editor`에 있습니다. 실행하려면 패키지를 프로젝트에 추가하고 `Packages/manifest.json`의 `testables`에 적습니다.

```json
{
  "dependencies": { "com.unity.test-framework": "1.1.33" },
  "testables": ["com.pacmard.unused-asset-finder"]
}
```

테스트는 `Assets/__UnusedAssetFinderTests*`에 임시 데이터를 만들고 끝나면 제거합니다.

인터페이스 텍스트는 코드에 영어로 작성되어 있습니다(`L.T("…")`). 다른 언어는 `Editor/Localization/Translations*.cs`에 있습니다. 텍스트에 번역이 없으면 테스트가 실패합니다.

이 README의 번역은 `.docs`(Unity가 임포트하지 않는 폴더)에 있습니다. 기계 번역이므로 영어 README가 바뀌면 직접 갱신해야 합니다.

**릴리스.** `package.json`의 `version`을 올리고 푸시한 뒤, *Release* 워크플로를 실행하거나(Actions → Release → Run workflow) Releases 페이지에서 버전을 태그(`0.3.1` 또는 `v0.3.1`)로 하는 릴리스를 게시합니다. 어느 쪽이든 워크플로가 패키지 zip과 `.unitypackage`를 빌드해 릴리스에 첨부하고 GitHub Pages의 VCC 목록을 다시 게시합니다. Pages는 한 번 설정해야 합니다: Settings → Pages → Source: *GitHub Actions*(*Deploy from a branch*가 아님).

## 라이선스

Copyright (C) 2026 Pacmard

이 프로그램은 자유 소프트웨어입니다. Free Software Foundation이 발표한 [GNU General Public License](../LICENSE.txt) 버전 3 또는 (사용자의 선택에 따라) 그 이후 버전의 조건에 따라 재배포하거나 수정할 수 있습니다.

**GNU GPL 버전 3 제7조에 따른 추가 허용.** 효력이 있는 것은 이 허용의 영어 원문뿐입니다.

> **Additional permission under GNU GPL version 3 section 7.** If you modify this Program, or any covered work, by linking or combining it with the Unity Editor or the Unity Engine, or with the libraries and packages that Unity Technologies distributes with them (or modified versions of those), containing parts covered by the terms of their own licenses, the licensors of this Program grant you additional permission to convey the resulting work. This permission covers only those parts: the Program itself and every work based on it stay under the GNU General Public License.

요지: 이 프로그램을 Unity Editor, Unity Engine, 그리고 Unity Technologies가 이들과 함께 배포하는 라이브러리 및 패키지와 결합하고 그 결과물을 배포하는 것이 허용됩니다. 이 허용은 그 부분에만 적용됩니다. 프로그램 자체와 이를 기반으로 한 모든 저작물은 계속 GNU General Public License의 적용을 받습니다.

같은 Unity 프로젝트 안에 있지만 이 프로그램의 코드를 포함하지 않고 이 프로그램이 사용하지도 않는 다른 소프트웨어(VRChat SDK, 다른 도구, 사용자의 에셋)는 별개의 저작물이며, 이 라이선스가 적용되지 않습니다.

간단히 말해, 사용하고 수정하고 공유할 수 있지만, 이 프로그램이나 이를 기반으로 한 버전을 배포하는 사람은 무료든 유료든 같은 라이선스로 전체 소스 코드를 함께 제공해야 합니다.

**왜 Unlicense 같은 퍼블릭 도메인 라이선스가 아니라 GPL인가.** 퍼블릭 도메인 라이선스라면 누구든 이 코드를 가져가 소스를 닫고 그 결과물을 자기 제품으로 판매할 수 있습니다. GPL은 이를 막습니다. 공개되는 모든 포크는 같은 조건으로 오픈 소스로 남아야 하므로, 이 도구를 바탕으로 만든 것은 계속 모두가 이용할 수 있습니다.

**작성자는 이 도구로 절대 돈을 받지 않습니다.** 여기서 무료이며 앞으로도 무료입니다. 어딘가에서 판매되는 것을 본다면 그것은 작성자가 아닙니다. 그리고 그 판매자는 여전히 GPL에 따라 전체 소스 코드를 제공할 의무가 있습니다.

이 프로그램은 유용하기를 바라며 배포되지만 어떠한 보증도 없습니다. 상품성이나 특정 목적에의 적합성에 대한 묵시적 보증도 없습니다. 자세한 내용은 GNU General Public License를 참고하세요.
