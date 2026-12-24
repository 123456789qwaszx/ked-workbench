# WB01 부록 B · 테스트 이관 대장

[조사 본문](WB01-WORKSPACE.ko.md) · [검증 계획](WB02-WB08-PLAN.ko.md)

기본 구성과 두 K05 조건부 구성의 합집합이다. Fact 291개, Theory 57개, ClassicFact와 EditorFact 각 1개로 총 350개 메서드다. 데이터 행을 펼친 실행 건수가 아니다. 링크는 특성 시작 줄을 가리킨다.

WB 번호는 해당 단계에서 동작을 재현할 후보, 연동은 Launcher 원본을 유지하고 관련 입출력과 거절 조건을 양쪽에서 대조할 후보, 유지는 기존 저장소의 회귀 범위다. 분류 결과는 WB 39개, 연동 79개, 유지 232개다. 혼합 테스트는 필요한 단언만 분리한다. 실행 결과나 이전 완료 표시는 아니다.

## tests/Kl.App.Tests/AssetsTabTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [다른_작품에_기록하지_않고_열기_실패_뒤_다시_시도한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/AssetsTabTests.cs#L93) |
| 유지 | Fact | [인물과_표정을_복원하고_독립판에서_같은_파일을_고친다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/AssetsTabTests.cs#L137) |
| 유지 | Fact | [열_번_돌아오고_작품을_닫아도_감시와_키가_겹치지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/AssetsTabTests.cs#L200) |

## tests/Kl.App.Tests/CatalogTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [BundledTemplateCanBeRemovedAndAddedAgainWithoutLosingTheProject](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CatalogTests.cs#L13) |
| 유지 | Fact | [CatalogScreenshotsOpenWithoutPlayerOrProjectAndReturnToSelection](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CatalogTests.cs#L77) |
| 유지 | Fact | [TemplateCopyIsOnlySelectableAfterConfirmation](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CatalogTests.cs#L157) |
| 유지 | Fact | [CatalogCreatesIndependentProjectWithoutOpeningEditor](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CatalogTests.cs#L203) |

## tests/Kl.App.Tests/CompanionProjectTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Fact | [CompanionConfigurationRestoresManagerAndPreservesShortcut](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionProjectTests.cs#L37) |
| 연동 | Fact | [CompanionSampleIsChosenInLauncherAndRunsOnlyOnExplicitPlay](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionProjectTests.cs#L74) |
| 연동 | Fact | [CompanionRechecksSameProjectAfterTemplateOrRequiredFileChanges](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionProjectTests.cs#L109) |

## tests/Kl.App.Tests/CompanionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04–07 | Fact | [ToolbarCloseIconHasAccessibleNameAndClosesIdleBar](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionTests.cs#L11) |
| WB04–07 | Fact | [CompanionRestoresInsideRemainingWorkArea](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionTests.cs#L27) |
| WB04–07 | Fact | [CompanionStaysExpandedWithoutStartingEditors](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionTests.cs#L35) |
| WB04–07 | Fact | [ClosingToolbarKeepsDirectorSaveConnectionUntilWriterExits](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionTests.cs#L66) |
| 연동 | Fact | [WorkspaceCanSaveACopyWithoutOpeningAnEmbeddedTab](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/CompanionTests.cs#L95) |

## tests/Kl.App.Tests/EditorConflictTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB06 | Theory | [EditorConflictNamesToolAndAllowsRetry](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/EditorConflictTests.cs#L10) |

## tests/Kl.App.Tests/GameTabTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [묶음판에서_게임을_다시_켜지_않고_같은_편집_탭에_복귀한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/GameTabTests.cs#L11) |

## tests/Kl.App.Tests/MainWindowTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [일괄_업데이트는_설치한_툴만_비교하고_정리는_선택한_버전을_보호한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L18) |
| 유지 | Fact | [업데이트_하나가_실패해도_다른_툴을_설치하고_실패한_툴의_선택은_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L88) |
| 유지 | Fact | [카드는_상태에_맞는_글과_단추를_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L137) |
| 유지 | Fact | [받기를_누르면_깔리고_프로젝트_없이_열기는_인자_없이_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L197) |
| 유지 | Fact | [깔린_판이_둘이면_고르는_칸이_서고_지우기는_그_줄에서_한_번_더_묻는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L235) |
| 유지 | Fact | [짝이_다르면_목록_아래에_흐린_한_줄로_모인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L290) |
| 유지 | Fact | [처음이면_읽기와_쓰는_법은_tools_json의_주소를_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L329) |
| 유지 | Fact | [tools_json을_읽지_못하면_까닭만_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/MainWindowTests.cs#L365) |

## tests/Kl.App.Tests/ManagerTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Fact | [작품_선택과_가져올_곳은_작업_대상을_바꾸지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ManagerTests.cs#L12) |
| 연동 | Fact | [최초_설치는_취소할_수_있고_자동_설치는_기존_버전을_바꾸지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ManagerTests.cs#L61) |
| 연동 | Fact | [작업_공간_설정에서_도구_관리를_열고_프로젝트로_돌아온다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ManagerTests.cs#L107) |
| 연동 | Fact | [워크스페이스_리소스는_관리창_없이_설치하고_열_수_있다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ManagerTests.cs#L135) |
| 유지 | Fact | [파일은_보관함에_등록하지_않고_바로_복사한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ManagerTests.cs#L165) |
| 연동 | Fact | [관리창은_확인_후_직접_실행한_게임만_종료하고_프로젝트를_전환한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ManagerTests.cs#L195) |

## tests/Kl.App.Tests/PreviousInstallTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [이전_화면과_설치가_남아도_사용할_도구만_관리하고_로컬_자료를_보존한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/PreviousInstallTests.cs#L10) |

## tests/Kl.App.Tests/ProjectMenuTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [빈_상태에서_메뉴를_열고_견본이나_작품이_없어도_다시_시도할_수_있다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectMenuTests.cs#L13) |
| 유지 | Fact | [최근_작품의_사라진_경로를_구별하고_탭을_바꿔도_선택한_작품이_유지된다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectMenuTests.cs#L48) |

## tests/Kl.App.Tests/ProjectWindowTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [작품_내보내기는_포함_파일과_조건을_확인한_뒤에_가능하다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L38) |
| 유지 | Fact | [조합에서_Player를_바꾸면_마지막_선택만_저장된다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L112) |
| 연동 | Fact | [게임을_실행하는_동안_다른_판을_고르다_닫아도_선택과_세이브를_지킨다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L150) |
| 유지 | Fact | [작품별로_Player를_고정하고_기본값으로_돌린다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L187) |
| 유지 | Fact | [이전에_받은_원고와_재료를_보관함에서_골라_새_작품을_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L225) |
| 유지 | Fact | [배정_창에서_창고와_작품의_재료를_섞어_저장하고_다시_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L283) |
| 유지 | Fact | [프로젝트_없이_보관함에_그림을_가져오고_파일_오류를_수정한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L376) |
| 유지 | Fact | [보관함에서_단일_인물_가져오기를_취소하고_원고를_보관한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L423) |
| 유지 | Fact | [빈_보관함에서_폴더를_열어_에셋만_담으면_원고를_안내한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L479) |
| 유지 | Fact | [창고에서_원고와_재료를_찾고_다른_작품으로_복사한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L516) |
| 유지 | Fact | [폴더를_놓고_이야기로_찾고_고정하고_경로를_복사한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L582) |
| 유지 | Fact | [EmptyProjectListKeepsManagementLayoutWithOrWithoutPlayer](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L635) |
| 유지 | Fact | [목록은_찾기로_거르고_사라진_폴더는_흐리게_까닭과_다시_찾기를_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L710) |
| 연동 | Fact | [프로젝트를_열면_작업대에_이야기가_보이고_단추가_맡은_툴을_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L777) |
| 연동 | Fact | [작업할_이야기와_비교_재생을_구분하고_상단_버튼은_선택을_따른다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L875) |
| 연동 | Fact | [툴이_깔려_있지_않으면_단추가_까닭을_말한다_플레이어의_판이_낮으면_머리가_알린다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L978) |
| 유지 | Fact | [첫_견본에서_원본과_사본을_구분하고_지정한_이야기를_사본에서_재생한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1047) |
| 유지 | Fact | [견본을_열고_새_프로젝트를_만들고_목록에서_오간다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1086) |
| 유지 | Fact | [플레이어가_새_판이면_견본_줄이_새_견본을_알리고_받으면_옛것을_남긴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1150) |
| 연동 | Fact | [목록은_키보드로_탐색하고_제작_단축키는_처리하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1195) |
| 연동 | Fact | [원고와_저작본을_고르고_내보낸_대사로_연출을_시작한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1262) |
| 연동 | Fact | [이야기_이름이_길어도_실행_버튼_네_개가_한_줄에_들어간다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1337) |
| 유지 | Fact | [긴_목록에서_선택과_새로_고침은_스크롤_위치를_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1386) |
| 연동 | Fact | [좁은_창은_툴_줄의_작은_글을_숨기고_창의_자리와_크기를_기억한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1424) |
| 연동 | Fact | [안내서는_단축키의_표를_모두_적는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1483) |
| 연동 | Theory | [첫_이야기는_설치한_뒤_같은_작품에서_바로_열고_중복은_거부한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ProjectWindowTests.cs#L1494) |

## tests/Kl.App.Tests/ReadingWindowTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [응답이_없으면_수동_탐색만_제공하고_같은_줄의_다음_표시에_옛_입력을_쓰지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ReadingWindowTests.cs#L18) |

## tests/Kl.App.Tests/StarterWindowTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [새_작품은_취소할_수_있고_체크할_때만_첫_장면을_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/StarterWindowTests.cs#L11) |

## tests/Kl.App.Tests/StudioNavigationTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [길잡이는_폭과_높이에_맞추고_키보드로_접어도_선택과_초점을_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/StudioNavigationTests.cs#L15) |
| 유지 | Fact | [작은_작업대에서_도구와_목록을_전환해도_이야기를_바꾸지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/StudioNavigationTests.cs#L80) |

## tests/Kl.App.Tests/StudioPackagesTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [설치_폴더에_둔_DLL은_패키지로_열지_않고_재시도를_제공한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/StudioPackagesTests.cs#L11) |
| 유지 | Fact | [손상된_후보와_보관판은_개봉하지_않고_보존한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/StudioPackagesTests.cs#L40) |
| 유지 | Theory | [이야기_ID는_한_폴더만_가리킨다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/StudioPackagesTests.cs#L55) |

## tests/Kl.App.Tests/TabPositionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [탭_복귀는_화면과_위치를_유지하고_명시한_대상만_이동한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TabPositionTests.cs#L84) |
| 유지 | Fact | [같은_작품을_다시_열어도_이전_화면의_저장_이동_재생은_받지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TabPositionTests.cs#L126) |

## tests/Kl.App.Tests/TemplateStartupTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Theory | [SelectedWorkStartsAtHomeAndManageNeverLaunchesIt](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateStartupTests.cs#L11) |
| 연동 | Theory | [FirstTemplateOpensOnlyItsTitleOnceUnlessManaging](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateStartupTests.cs#L50) |
| 연동 | Fact | [ImportThenCloseOnlyUpdatesTheAvailableActions](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateStartupTests.cs#L105) |
| 연동 | Theory | [BothWindowsCountPlayableGamesEvenWithPlayerAndBrokenInstalls](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateStartupTests.cs#L139) |
| 연동 | Theory | [LostWorkspaceOffersRecoveryInBothWindows](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateStartupTests.cs#L199) |

## tests/Kl.App.Tests/TemplateWindowTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [TemplatesFromConfigurationImportAndOpenAnIndependentCopy](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateWindowTests.cs#L14) |
| 유지 | Fact | [TemplateSampleEntryNeedsNoLegacyPlayerAndNeverAutostarts](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateWindowTests.cs#L106) |
| 유지 | Fact | [TemplateRecoveryChecksPinnedManifestAndNeverResetsToLegacy](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateWindowTests.cs#L140) |
| 유지 | Fact | [TemplateVersionChangeRequiresConfirmationAndSampleKeepsTheCurrentWork](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/TemplateWindowTests.cs#L198) |

## tests/Kl.App.Tests/ToolbarGripTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04 | Fact | [ToolbarGripCoversEdgeWithoutOverlappingButtons](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ToolbarGripTests.cs#L11) |

## tests/Kl.App.Tests/ToolbarKeyTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04 | Fact | [ToolbarShortcutsRejectDuplicatesAndRecoverMalformedSettings](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ToolbarKeyTests.cs#L12) |
| WB04 | Fact | [ToolbarKeyRunsSameButtonOnceAndLeavesEditorKeysAlone](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ToolbarKeyTests.cs#L29) |

## tests/Kl.App.Tests/ToolbarSettingsTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04 | Fact | [ToolbarSettingsReplacesOverflowAndLayoutMenus](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ToolbarSettingsTests.cs#L15) |
| WB04 | Fact | [ToolbarSettingsStaysOpenForRepeatedApply](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/ToolbarSettingsTests.cs#L72) |

## tests/Kl.App.Tests/WorkspaceStartTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Theory | [LauncherWaitsForExplicitOpenAndReusesWorkspace](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/WorkspaceStartTests.cs#L10) |
| 연동 | Fact | [SelectingAnotherProjectDoesNotMoveTheRunningWorkspace](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/WorkspaceStartTests.cs#L54) |
| 연동 | Theory | [StartupWithoutProjectOpensOnlyLauncher](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/WorkspaceStartTests.cs#L107) |
| 연동 | Fact | [StartupHonorsExplicitClassicMode](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.App.Tests/WorkspaceStartTests.cs#L129) |

## tests/Kl.Core.Tests/CastingTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [창고의_같은_인물을_한번만_꺼내고_원고와_대사는_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L61) |
| 유지 | Fact | [초안은_화자가_바뀌는_줄과_장면_첫줄에만_쓴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L79) |
| 유지 | Theory | [수동으로_고친_연출과_게임_파일을_덮지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L101) |
| 유지 | Fact | [합성이_실패하면_패키지와_배정표와_출력을_모두_보류한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L116) |
| 유지 | Fact | [오래된_목록과_누락된_재료와_잘못된_명령_인자를_거부한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L128) |
| 유지 | Fact | [마지막_교체에_실패하면_먼저_옮긴_재료와_파일을_복원한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L144) |
| 유지 | Fact | [수동으로_초안을_모두_지운_장면도_보호한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L160) |
| 유지 | Fact | [분기에서_첫_배경을_누락할_수_있으면_적용하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L171) |
| 유지 | Fact | [손상된_배정표를_초기화하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L182) |
| 유지 | Theory | [원고_자동_갱신만_재현해서_인계한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L190) |
| 유지 | Fact | [이름을_맞바꿔도_고유한_캐릭터_키로_복원한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L227) |
| 유지 | Fact | [키가_겹치면_확인없이_배정을_버리지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L243) |
| 유지 | Fact | [배정만_저장과_초안_적용과_외부_편집을_구분한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L256) |
| 유지 | Theory | [동명_버전은_별도_복사하고_원본과_다른_배정을_보존한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L275) |
| 유지 | Fact | [잘못된_창고_이름을_알리고_손상된_선택은_설치하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L307) |
| 유지 | Fact | [원고_본문_누락과_이전_내보내기를_구분한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L320) |
| 유지 | Fact | [재시작_후_배정과_초안과_누락된_재료를_다시_확인한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L338) |
| 유지 | Fact | [일부_장면만_내보낸_원고는_미완성이다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L366) |
| 유지 | Fact | [출처_파일_오류가_있으면_기존_목록과_배정_대상을_보호한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L376) |
| 유지 | Fact | [이전_배정은_같은_초안을_재적용해도_유지하고_사라진_그림은_제안하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CastingTests.cs#L388) |

## tests/Kl.Core.Tests/ClassicPackageSmoke.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | ClassicFact | [InstalledClassicRoundTrip](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ClassicPackageSmoke.cs#L6) |

## tests/Kl.Core.Tests/CompanionLayoutTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04 | Theory | [SmallScreen](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionLayoutTests.cs#L7) |
| WB04 | Fact | [DualUsesClosestEdge](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionLayoutTests.cs#L28) |
| WB04 | Theory | [VerticalWorkspaceFitsGameAboveEditorAndRoundTrips](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionLayoutTests.cs#L38) |
| WB04 | Fact | [VerticalWorkspaceRefusesToOverlapWhenScreenIsTooSmall](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionLayoutTests.cs#L64) |
| WB04 | Theory | [ResetCentersInsideWorkArea](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionLayoutTests.cs#L72) |

## tests/Kl.Core.Tests/CompanionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04–07 | Fact | [CompanionStartsOnlyOneTitleAndNeverRestartsOnLock](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionTests.cs#L5) |
| WB04–07 | Fact | [CompanionDoesNotGuessMissingOrAmbiguousProjects](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionTests.cs#L21) |
| WB04–07 | Fact | [CompanionKeepsOneOwnedProcessPerRole](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/CompanionTests.cs#L39) |

## tests/Kl.Core.Tests/ConfigTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [tools_json을_차례대로_읽는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L5) |
| 유지 | Fact | [안내와_툴마다의_설명서는_없어도_되고_있으면_https_주소다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L16) |
| 유지 | Fact | [자리를_적을_실행_파일과_일을_맡은_툴은_없어도_되고_있으면_tools의_툴이다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L36) |
| 유지 | Theory | [쓸_수_없는_tools_json은_까닭과_함께_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L59) |
| 유지 | Fact | [이전_설정의_도구와_남은_참조를_제외하되_현행_설정은_검증한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L85) |
| 유지 | Fact | [별칭으로_등록한_이전_도구는_다른_역할이_함께_쓰는_경우에만_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L105) |
| 유지 | Fact | [저장소와_함께_나가는_tools_json을_읽는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L127) |
| 유지 | Fact | [런처_자신의_release_json_바탕은_약속을_지킨다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L160) |
| 유지 | Fact | [고른_판은_파일에_남고_없거나_깨진_파일은_빈_것이다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L174) |
| 유지 | Fact | [옛_런처가_쓴_state_json도_읽고_새_칸은_기본값이다_꼴의_이름은_그대로다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L194) |
| 유지 | Fact | [창의_자리와_크기를_기억하고_깨진_값은_버린다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L219) |
| 유지 | Fact | [쓸_수_있는_폴더인지_본다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ConfigTests.cs#L239) |

## tests/Kl.Core.Tests/ContentImportTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [그림을_보관하고_다시_선택해_등록해도_사본은_하나다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentImportTests.cs#L25) |
| 유지 | Fact | [원고는_목차의_본문만_담고_외부_경로와_누락을_거부한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentImportTests.cs#L47) |
| 유지 | Fact | [잘못된_형식과_이름_누락된_등록정보는_보관하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentImportTests.cs#L66) |
| 유지 | Fact | [소리는_원본을_유지하고_받은_패키지는_파일로도_재등록하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentImportTests.cs#L82) |

## tests/Kl.Core.Tests/ContentLibraryTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [직접_복사는_보관함과_현재_작품을_바꾸지_않고_덮어쓰기를_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L35) |
| 유지 | Fact | [직접_복사는_출처_파일_오류와_선택한_패키지의_변경을_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L54) |
| 유지 | Fact | [다른_런처에서_원고를_받아_목차에_있는_판만_꺼낸다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L76) |
| 유지 | Fact | [인물은_옷과_설정을_묶고_중복과_덮어쓰기를_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L97) |
| 유지 | Theory | [단일_파일도_독립적인_사본으로_적용한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L119) |
| 유지 | Theory | [허용하지_않은_경로의_외부_패키지를_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L137) |
| 유지 | Fact | [손상된_두번째_표정은_인물_전체를_취소하고_다른_목록을_보호한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L162) |
| 유지 | Fact | [빠진_판과_바깥_경로는_원고에_담지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L186) |
| 유지 | Fact | [목록을_연_후_파일이_바뀌어도_다른_재료를_꺼내지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L197) |
| 유지 | Fact | [링크와_이미_있는_게임_경로를_보호한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L209) |
| 유지 | Fact | [잘못된_본문은_창고에_등록하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ContentLibraryTests.cs#L227) |

## tests/Kl.Core.Tests/DialogueTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Fact | [DialogueSamplesShareStableKeysAndDetectBrokenPng](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DialogueTests.cs#L12) |
| 연동 | Fact | [DialogueSaveRestoresOnlyOneFieldCopiesIdsAndExportsReferencedImage](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DialogueTests.cs#L30) |
| 연동 | Theory | [DialogueReopensDamagedImageOnlyForReplacementOrReset](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DialogueTests.cs#L87) |
| 연동 | Fact | [DialoguePreviewSkipsCaptionsAndChoicesAndPrefersSpokenLines](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DialogueTests.cs#L124) |
| 연동 | Theory | [DialogueRefusesUnsafeSettingsWithoutWriting](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DialogueTests.cs#L144) |
| 연동 | Fact | [PreserveRetiredKeysButBlockUnknownDistributionAndProtectV0](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DialogueTests.cs#L161) |

## tests/Kl.Core.Tests/DistributionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [PortablePackageHasNoEditingFilesOrOtherStoriesAndLaunchesFromMovedFolder](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L62) |
| 유지 | Fact | [DifferentExportsHaveSeparateSaveIdentitiesAndCannotOverwrite](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L93) |
| 유지 | Theory | [BrokenBranchesBlockReview](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L105) |
| 유지 | Theory | [MissingStaticReferencesBlockReview](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L115) |
| 유지 | Fact | [CustomFileListStaysInsideTheBuildAndRejectsStaleReview](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L126) |
| 유지 | Fact | [UnreferencedAudioRequiresExplicitChoice](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L145) |
| 유지 | Theory | [KnownPlayerUsesItsOwnAnchorCommands](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L154) |
| 유지 | Fact | [StartupRejectsPathsOutsidePlayer](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L166) |
| 유지 | Fact | [CancellingDuringZipCleansTemporaryOutputAndAllowsRetry](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L180) |
| 유지 | Fact | [MissingWaveIsActionableAndLockedContentBlocksPublication](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L196) |
| 유지 | Fact | [OutputIoFailureAfterWritingAnEntryDoesNotExposePartialArchives](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L217) |
| 유지 | Fact | [RegistrationWarningIsSpecificToTheAffectedBuild](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/DistributionTests.cs#L227) |

## tests/Kl.Core.Tests/EditContractTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [SessionV1UsesFixedPathsAndRawLfDigests](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/EditContractTests.cs#L6) |

## tests/Kl.Core.Tests/ExternalEditorSmoke.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | EditorFact | [InstalledEditorReturnsSavedMargin](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ExternalEditorSmoke.cs#L5) |

## tests/Kl.Core.Tests/ExternalTemplateTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [ExternalDraftLocksAndChecksBeforeImport](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ExternalTemplateTests.cs#L14) |
| 유지 | Fact | [PracticeIsSeparateAndPreservesExistingRules](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ExternalTemplateTests.cs#L54) |

## tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [답에서_볼_것만_높은_판부터_고른다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L26) |
| 유지 | Fact | [새_목록을_받으면_ETag와_함께_답한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L38) |
| 유지 | Fact | [바뀌지_않았으면_받아_둔_것을_쓰라고_답한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L59) |
| 유지 | Fact | [횟수가_막히면_다시_물을_때를_알린다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L70) |
| 유지 | Fact | [닿지_못하거나_없으면_던지지_않고_상태로_답한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L86) |
| 유지 | Fact | [받기는_진행을_알리고_파일에_쓴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L101) |
| 유지 | Fact | [받다가_끊기면_까닭과_함께_던진다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/GitHubReleaseSourceTests.cs#L117) |

## tests/Kl.Core.Tests/KedProjectTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Fact | [프로젝트의_이름과_이야기와_몸짓_저작본을_읽는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L6) |
| 연동 | Fact | [이름을_적지_않았으면_폴더_이름이고_이야기가_없어도_프로젝트다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L44) |
| 연동 | Theory | [읽을_수_없는_프로젝트는_까닭을_말한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L58) |
| 연동 | Fact | [안쪽_폴더에서_위로_올라가며_프로젝트를_찾는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L81) |
| 연동 | Fact | [빈_프로젝트의_틀을_세운다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L94) |
| 연동 | Fact | [맞출_플레이어를_모르면_player_칸을_적지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L125) |
| 연동 | Fact | [이미_프로젝트이거나_프로젝트_안이거나_쓰던_폴더면_틀을_세우지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L136) |
| 연동 | Fact | [견본을_복사한다_PC마다의_파일과_임시_파일은_두고_간다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L158) |
| 연동 | Fact | [받을_자리가_이미_있거나_프로젝트_안이거나_견본이_없으면_복사하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/KedProjectTests.cs#L187) |

## tests/Kl.Core.Tests/LauncherSessionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [처음에는_모르고_새로_고치면_받을_판이_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L9) |
| 유지 | Fact | [받으면_깔리고_그_판이_골라지고_실행된다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L30) |
| 유지 | Fact | [새_판이_나오면_알리고_받으면_새_판이_골라진다_옛_판으로_돌아갈_수_있다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L53) |
| 유지 | Fact | [고른_판을_지우면_남은_가장_높은_판이_골라진다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L86) |
| 유지 | Fact | [깔리지_않은_판은_고를_수_없고_깔린_것이_없으면_실행하지_못한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L106) |
| 유지 | Fact | [고른_판끼리_짝이_다르면_양쪽_카드에_경고한다_판을_바꾸면_사라진다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L121) |
| 유지 | Fact | [한_툴이_닿지_않아도_다른_툴은_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L149) |
| 유지 | Fact | [확인했는데_낸_판이_없으면_모른다가_아니라_없다고_한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L164) |
| 유지 | Fact | [받아_둔_목록은_다시_켰을_때_묻기_전에도_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L181) |
| 유지 | Fact | [이_PC용이_없는_판은_받기를_보이지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L193) |
| 유지 | Fact | [런처_자신의_새_판을_안다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L207) |
| 유지 | Fact | [받을_판을_모르면_받지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L223) |
| 유지 | Fact | [깔면_고른_판의_실행_파일_자리를_PC에_적고_판을_고르거나_지우면_따라_옮긴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L234) |
| 유지 | Fact | [고른_판에_그_실행_파일이_없으면_자리를_적지_않고_카드가_알린다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L273) |
| 유지 | Fact | [켤_때는_없는_자리와_죽은_자리만_메운다_살아_있는_자리는_덮지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LauncherSessionTests.cs#L290) |

## tests/Kl.Core.Tests/LayoutBookTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB04 | Fact | [UnplugDoesNotMutateTheStoredLayout](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LayoutBookTests.cs#L5) |
| WB04 | Fact | [NamesAndProjectChoiceSurviveRestartWithoutPaths](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/LayoutBookTests.cs#L18) |

## tests/Kl.Core.Tests/MarketTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [외부_패키지와_작품_간_직접_복사도_창작자와_이용조건을_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L31) |
| 유지 | Fact | [이전_패키지를_직접_열면_출처를_확인하고_다른_보관함으로도_가져온다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L54) |
| 유지 | Fact | [CollectSurvivesRemovalAndPersistsSources](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L81) |
| 유지 | Fact | [RejectsChangedTermsOrPackage](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L100) |
| 유지 | Fact | [DamagedAssetLeavesNoPartialProject](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L112) |
| 유지 | Fact | [PreviewChecksThePictureBeforeAndAfterCollection](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L128) |
| 유지 | Fact | [RejectsMissingStoryDuplicateVersionNestedOrUnsafeName](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L143) |
| 유지 | Fact | [LaterImportsKeepOriginalTermsWhenListingDisappears](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/MarketTests.cs#L154) |

## tests/Kl.Core.Tests/PinCheckTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [같은_커밋이면_어긋나지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PinCheckTests.cs#L8) |
| 유지 | Fact | [같은_부품에_다른_커밋이면_양쪽_모두에_알린다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PinCheckTests.cs#L20) |
| 유지 | Fact | [부품이_다르면_견주지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PinCheckTests.cs#L40) |
| 유지 | Fact | [짝이_없는_툴은_견주지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PinCheckTests.cs#L52) |
| 유지 | Fact | [줄여_적은_커밋은_앞머리로_견준다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PinCheckTests.cs#L64) |
| 유지 | Fact | [부품과_저장소의_이름을_사람의_말로](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PinCheckTests.cs#L72) |

## tests/Kl.Core.Tests/PlayerLinkTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB05 | Fact | [꺼져_있으면_그_프로젝트와_이야기로_켠다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerLinkTests.cs#L15) |
| WB05 | Fact | [켜져_있으면_켜지_않고_요청_파일을_한_번에_바꿔_쓴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerLinkTests.cs#L32) |
| WB05 | Fact | [잠금_파일이_남아_있기만_하면_꺼져_있는_것이다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerLinkTests.cs#L57) |
| WB05 | Fact | [방금_켠_플레이어가_아직_잠금을_쥐지_않았으면_또_켜지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerLinkTests.cs#L71) |
| WB05 | Fact | [플레이어가_없거나_켜지_못하면_까닭을_말한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerLinkTests.cs#L94) |

## tests/Kl.Core.Tests/PlayerTemplateTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Fact | [OpensThePinnedPlayerAfterRestartWithoutAffectingOtherProjects](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerTemplateTests.cs#L41) |
| 연동 | Fact | [OfferContainsOnlyTheContractAndAssemblyRequiresTheSameLocalBuild](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerTemplateTests.cs#L69) |
| 연동 | Fact | [RejectsIncompatibleOrUntrustedDeclarations](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerTemplateTests.cs#L100) |
| 연동 | Fact | [PreventsStaleSwitchAndDoesNotSendToAnUnknownRunningPlayer](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerTemplateTests.cs#L118) |
| 연동 | Fact | [MalformedSelectionCanBeResetWithoutRunningIt](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/PlayerTemplateTests.cs#L138) |

## tests/Kl.Core.Tests/ProjectCopyTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Fact | [사본은_작품_데이터와_출처를_유지하고_실행_요청과_로컬_연결을_제외한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectCopyTests.cs#L5) |
| 연동 | Fact | [잘못된_이름과_기존_폴더와_작품_속_경로에는_사본을_만들지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectCopyTests.cs#L44) |
| 연동 | Fact | [손상된_선택_파일과_검증되지_않은_합성본은_공개하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectCopyTests.cs#L60) |
| 연동 | Theory | [독립_도구가_사본_밖에_쓸_수_있는_경로를_거부한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectCopyTests.cs#L78) |
| 연동 | Fact | [다른_폴더를_가리키는_링크를_따라_복사하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectCopyTests.cs#L96) |

## tests/Kl.Core.Tests/ProjectPlaybackTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Theory | [필수_파일을_잃은_실행본은_선택과_실행을_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L8) |
| 연동 | Fact | [게임과_인물과_미리보기와_배포는_작품의_실행본을_공유한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L56) |
| 연동 | Fact | [이전판에서_줄_미리보기를_일반_재생으로_대체하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L99) |
| 연동 | Fact | [실행본이_확인된_경우에만_요청을_보내고_실시간_충돌을_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L119) |
| 연동 | Fact | [기본판이_호환되지_않으면_선택을_확정하거나_실행하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L158) |
| 연동 | Fact | [다른_이야기에_같은_줄이_있거나_대상이_없으면_미리보기를_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L172) |
| 연동 | Fact | [외부판은_제품_버전이_같아도_편집_기능을_추정하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectPlaybackTests.cs#L186) |

## tests/Kl.Core.Tests/ProjectSessionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [고정한_작품은_최근_스무_개와_별개이며_현재_작품을_바꾸지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L14) |
| 유지 | Fact | [연_프로젝트를_기억하고_폴더에서_다시_읽는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L47) |
| 유지 | Fact | [프로젝트가_아닌_폴더는_기억하지_않고_까닭을_말한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L73) |
| 유지 | Fact | [마지막에_연_프로젝트가_맨_앞이고_잊을_수_있다_사라진_폴더는_까닭이_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L87) |
| 유지 | Fact | [목록의_줄은_기억하는_차례로_이름과_까닭을_말한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L113) |
| 유지 | Fact | [연_때를_적고_다시_켜도_읽으며_다시_찾기는_옛_자리를_뺀다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L139) |
| 유지 | Fact | [프로젝트는_스물까지_기억하고_넘치면_오래된_것부터_잊는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L166) |
| 유지 | Theory | [마지막으로_연_때를_사람의_말로](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L188) |
| 유지 | Fact | [찾기는_이름이나_자리에_든_글로_거른다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L203) |
| 유지 | Theory | [자리는_가운데를_줄인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L216) |
| 연동 | Fact | [비교_재생은_작업_대상을_바꾸지_않고_사라진_이야기는_대신_열지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L231) |
| 연동 | Fact | [옛_재생_기록에서_한번만_선택하고_프로젝트를_잊으면_함께_지운다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L281) |
| 연동 | Fact | [원고_선택_도중_파일이_사라지거나_바뀌면_다른_파일을_열지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L319) |
| 연동 | Fact | [툴_줄이_넘기는_것은_명세_6_2_그대로다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L349) |
| 연동 | Fact | [재생은_깐_플레이어를_그_프로젝트와_이야기로_켠다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L378) |
| 연동 | Fact | [런처로_깔지_않은_플레이어는_PC의_자리_파일에서_찾는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L399) |
| 연동 | Fact | [연_프로젝트가_없으면_재생하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L417) |
| 연동 | Fact | [일을_맡은_툴을_열_것의_경로와_함께_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L428) |
| 연동 | Fact | [맡은_툴이_적혀_있지_않은_일은_까닭을_말한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L453) |
| 유지 | Fact | [Player와_이전_묶음_표식만으로_첫_견본을_실행하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L474) |
| 유지 | Theory | [지정한_시작_이야기가_잘못되면_사본과_선택을_바꾸지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L490) |
| 유지 | Fact | [설치_원본은_폴더_열기와_이전_상태_복원으로도_편집하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L521) |
| 유지 | Fact | [작업_사본_자리가_설치_원본으로_연결되면_열거나_옮기지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L538) |
| 유지 | Fact | [견본_재개는_작업_선택을_지키고_갱신은_새_판의_시작_이야기를_고른다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L556) |
| 유지 | Fact | [견본을_빠뜨린_Player_업데이트는_이전_판을_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L578) |
| 유지 | Fact | [견본은_런처_폴더의_한_자리에_받고_다음부터는_그것을_연다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L596) |
| 유지 | Fact | [플레이어가_새_판이면_새_견본을_받고_옛것은_이름만_바꿔_남긴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L630) |
| 유지 | Fact | [받은_판을_모르는_견본은_새_견본이_있는_것으로_보고_다른_프로젝트에는_묻지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L669) |
| 유지 | Fact | [새_프로젝트는_깐_플레이어의_판을_적는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L699) |
| 유지 | Theory | [프로젝트가_맞춘_플레이어와_깐_플레이어를_주_부_번호로_견준다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ProjectSessionTests.cs#L721) |

## tests/Kl.Core.Tests/ReadingTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB05 | Fact | [다른_작품과_지난_세션과_이전_요청은_현재_응답을_바꾸지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReadingTests.cs#L20) |
| WB05 | Fact | [문구_전송과_표시_확인은_별개이며_재진입한_줄에_적용하지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReadingTests.cs#L55) |
| WB05 | Theory | [실제_연결에서_원본_변경과_프로세스_교체와_잠금_해제를_검사한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReadingTests.cs#L81) |

## tests/Kl.Core.Tests/ReleaseCatalogTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [가장_높은_읽을_수_있는_판을_고른다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L7) |
| 유지 | Fact | [깨진_판은_건너뛰고_까닭을_남긴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L25) |
| 유지 | Fact | [더_새_형식의_판은_런처가_낡았다고_알리고_읽을_수_있는_판을_보인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L43) |
| 유지 | Fact | [낸_판이_없으면_없다고_답한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L58) |
| 유지 | Fact | [닿지_못하면_받아_둔_것으로_답한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L71) |
| 유지 | Fact | [받아_둔_것도_없으면_모른다고_답한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L88) |
| 유지 | Fact | [바뀌지_않았다는_답에는_받아_둔_것을_쓰고_확인한_때만_고친다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L102) |
| 유지 | Fact | [받아_둔_것만_읽을_때는_묻지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseCatalogTests.cs#L121) |

## tests/Kl.Core.Tests/ReleaseManifestTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [바른_것을_읽는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L7) |
| 유지 | Fact | [짝과_형식은_없어도_된다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L30) |
| 유지 | Fact | [모르는_칸은_무시한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L46) |
| 유지 | Fact | [더_새_형식은_거절이_아니라_런처가_낡은_것이다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L54) |
| 유지 | Theory | [꼴이_아닌_것은_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L63) |
| 유지 | Fact | [자리가_말하는_툴과_판이_아니면_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L72) |
| 유지 | Theory | [푼_폴더_밖을_가리키는_여는_파일은_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L82) |
| 유지 | Fact | [틀린_지문과_짝은_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L99) |
| 유지 | Fact | [zip의_이름은_파일_이름이어야_한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ReleaseManifestTests.cs#L107) |

## tests/Kl.Core.Tests/ScheduleEditorTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [ScheduleEditsRoundTripIntoCopyAndDistributionWithoutChangingIdentity](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ScheduleEditorTests.cs#L8) |
| 유지 | Fact | [OnlyDeclaredFieldsAreEditableAndUnknownKeysSurvive](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ScheduleEditorTests.cs#L54) |

## tests/Kl.Core.Tests/StarterTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [Player070OnlyKeepsTheMatchingStarterSelection](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StarterTests.cs#L5) |
| 유지 | Fact | [새_작품은_선택과_실행_전에_완성하고_실패해도_기존_작품과_설치를_유지한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StarterTests.cs#L23) |

## tests/Kl.Core.Tests/StartupTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 연동 | Theory | [FirstTitleRequiresDirectLaunchAndIsOfferedOnce](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StartupTests.cs#L5) |
| 연동 | Theory | [NeverInfersDefaultFromInstalledOrderOrInvalidConfig](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StartupTests.cs#L25) |
| 연동 | Theory | [BrokenStateIsNeverAFirstRunAndWindowPlacementCannotOverwriteIt](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StartupTests.cs#L52) |
| 연동 | Fact | [SampleHistoryBlocksFirstRunEvenWithoutState](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StartupTests.cs#L67) |
| 연동 | Fact | [ProjectThenRepairThenRelocationTakePrecedenceOverAnySample](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StartupTests.cs#L78) |
| 연동 | Fact | [DisplayUsesOnlyHealthyCandidatesAndRejectsStaleCopies](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StartupTests.cs#L94) |

## tests/Kl.Core.Tests/StorySyncTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB07 | Fact | [열린_원고를_저장할_때_최신_연출은_유지하고_외부_원고와_게임_충돌은_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L5) |
| WB07 | Fact | [Director의_빈_대사도_연출과_저장_미리보기에서_같은_줄로_찾는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L48) |
| WB05 | Fact | [인물과_줄_미리보기는_기존_Player가_끝난_뒤에만_전환한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L75) |
| WB07 | Fact | [원고만_바뀌어도_검토가_만료되고_합성_뒤_외부_변경은_다시_검토해도_막는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L95) |
| WB07 | Fact | [내보내기_실패와_참조_누락과_검사_중_외부_변경은_원본에_쓰지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L131) |
| WB07 | Fact | [보관소를_비운_뒤_교체가_실패하면_보관한_연출도_복구한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L162) |
| WB07 | Fact | [첫_저장_전에도_수동으로_바꾼_게임과_손상된_합성_기록을_검출한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/StorySyncTests.cs#L175) |

## tests/Kl.Core.Tests/TemplateCatalogTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [ExtraBundleIsDiscoverableBeforeAddingAndAfterRemoving](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L8) |
| 유지 | Theory | [InvalidBundleDoesNotPublishTemplate](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L36) |
| 유지 | Fact | [CatalogGroupsVersionsNumericallyAndDoesNotInstallWhileBrowsing](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L65) |
| 유지 | Fact | [SelectedFamilyRejectsOtherInstallerBeforePublishing](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L83) |
| 유지 | Fact | [ExternalTemplateCarriesItsOwnCatalogAndBinding](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L94) |
| 유지 | Fact | [ScreenshotMustBeDeclaredAndStaysInTemplate](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L114) |
| 유지 | Theory | [CatalogIdsAreSinglePortableSegments](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L137) |
| 유지 | Theory | [CatalogRejectsInvalidMetadata](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateCatalogTests.cs#L147) |

## tests/Kl.Core.Tests/TemplateContractTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [SameReaderChecksBothPackagesAndPins](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateContractTests.cs#L9) |
| 유지 | Theory | [RefusePrivateOrUnsafeEntriesEvenWhenListed](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateContractTests.cs#L26) |
| 유지 | Fact | [RefuseUntrustedPathsCommandsAndLegacyExtensions](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateContractTests.cs#L35) |

## tests/Kl.Core.Tests/TemplateIntegrationTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [ClassicExportsArtworkAndMusicOutsideTheScript](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L46) |
| 유지 | Theory | [BrokenClassicReferencesBlockOnlyExport](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L106) |
| 유지 | Fact | [SummerMinimumRejectsPreFixLauncher](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L142) |
| 유지 | Fact | [FolderZipExpectedDigestParallelVersionsAndNoSilentFallback](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L151) |
| 유지 | Fact | [DamagedMarkerCannotBeResetByChoosingAnotherPlayerOrCopying](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L185) |
| 연동 | Theory | [CycleReportsSchedulePathAndEntryAtLaunchAndExport](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L205) |
| 연동 | Theory | [HomeAndLinePreviewDoNotGrantStoryStart](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L224) |
| 유지 | Theory | [BadZipNeverPublishes](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L257) |
| 유지 | Fact | [InterruptedCancelledFullDiskAndCorruptSourcesLeaveNoInstall](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L280) |
| 유지 | Fact | [TwoSampleCopiesAndSaveAsGetSeparateIdentities](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L304) |
| 연동 | Fact | [SameExeDifferentInstalledDataAndOnlyDeclaredOperations](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L322) |
| 연동 | Theory | [ExplicitIntentAndNoWriteToSave](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L358) |
| WB05–07 | Fact | [HomeThenPreviewThenEditRequiresRealTicketPidLockAndRevision](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L383) |
| 유지 | Theory | [V01DistributionOpensHomeV02PreservesSaveIdentityAcrossEditions](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/TemplateIntegrationTests.cs#L573) |

## tests/Kl.Core.Tests/ToolCardTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [상태_칸의_말](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolCardTests.cs#L6) |
| 유지 | Fact | [짝이_다른_툴은_흐린_한_줄로_모인다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolCardTests.cs#L16) |
| 유지 | Fact | [길잡이의_점은_깔린_툴이_없으면_할_일_새_판이_있으면_알림](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolCardTests.cs#L27) |

## tests/Kl.Core.Tests/ToolInstallerTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [받아서_풀고_release_json을_곁에_쓴다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L7) |
| 유지 | Fact | [같은_판을_다시_받지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L30) |
| 유지 | Fact | [손상된_동일_버전은_설치_성공으로_간주하거나_덮지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L42) |
| 유지 | Fact | [새_판을_받아도_옛_판은_남는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L58) |
| 유지 | Fact | [지문이_다르면_깔지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L75) |
| 유지 | Theory | [폴더_밖을_가리키는_꾸러미는_통째로_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L89) |
| 유지 | Fact | [여는_파일이_없는_꾸러미는_거절한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L109) |
| 유지 | Fact | [이_PC용이_없거나_zip이_붙지_않았으면_까닭을_말한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L122) |
| 유지 | Fact | [받는_중에_취소하면_흔적이_없다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L137) |
| 유지 | Fact | [끊긴_흔적은_켤_때_치운다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L151) |
| 유지 | Fact | [판을_지운다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L167) |
| 유지 | Fact | [런처가_깔지_않은_폴더는_깔린_것이_아니다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolInstallerTests.cs#L183) |

## tests/Kl.Core.Tests/ToolVersionTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Theory | [판_번호를_읽는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolVersionTests.cs#L5) |
| 유지 | Theory | [판_번호가_아닌_것은_읽지_않는다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolVersionTests.cs#L15) |
| 유지 | Fact | [태그는_v로_시작한다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolVersionTests.cs#L30) |
| 유지 | Fact | [차례는_글자가_아니라_수로_견준다](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/ToolVersionTests.cs#L39) |

## tests/Kl.Core.Tests/UserTemplateTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| 유지 | Fact | [UserTemplateVersionsAreIndependentAndExplicitlyApplied](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/UserTemplateTests.cs#L5) |
| 유지 | Fact | [RejectChangedReleaseAndWrongBaseBeforeProjectChanges](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/UserTemplateTests.cs#L67) |

## tests/Kl.Core.Tests/WorkspaceSaveTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB07 | Fact | [OnlyAHeldDryRunCanOfferBackup](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/WorkspaceSaveTests.cs#L7) |
| WB07 | Theory | [MovedBeatsRequireManualReview](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/WorkspaceSaveTests.cs#L21) |

## tests/Kl.Core.Tests/WorkspaceWireTests.cs

| 범위 | 특성 | 메서드 |
|---|---|---|
| WB06 | Fact | [ValidatesBindingRejectsReplayAndReconnects](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/tests/Kl.Core.Tests/WorkspaceWireTests.cs#L7) |
