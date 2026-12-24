# WB01 · ked-workbench 분리 조사

**결론**　분리 단위는 하나의 프로젝트에 연결된 제작 세션이다. `KedWorkbench.exe`가 도구 모음, Player 및 편집기 연결, 저장 수신과 합성을 함께 소유한다. Launcher는 실행 대상을 검증하고 작업 기록을 쓴다. 창이 닫힌 뒤 살아 있는 프로세스의 소유권을 어떻게 유지할지가 WB02의 첫 결정이다.

| 읽을 문서 | 용도 |
|---|---|
| [기존 통신과 저장 절차](WB01-PROTOCOLS.ko.md) | 실제 인수, 프레임, 응답, 실패 경로 |
| [부록 A · 클래스 의존 관계](WB01-DEPENDENCIES.ko.md) | 파일별 형식, partial 간 참조, 원본 줄 링크 |
| [부록 B · 테스트 이관 대장](WB01-TESTS.ko.md) | 테스트별 이관 후보와 Launcher 회귀 범위 |
| [WB02–08 계획](WB02-WB08-PLAN.ko.md) | 새 통신안, 구현 순서와 단계별 통과 조건 |

## 기준과 근거

- [ked-launcher eaa59e55350e6ec6c3b3f250987177d43feac976](https://github.com/123456789qwaszx/ked-launcher/tree/eaa59e55350e6ec6c3b3f250987177d43feac976)의 [P06](https://github.com/123456789qwaszx/ked-launcher/blob/eaa59e55350e6ec6c3b3f250987177d43feac976/docs/P06-WORKSPACE.ko.md)과 첨부 파일은 같은 Git blob이다. P06의 가칭은 `ked-workbench`로 확정했다. 문서의 별도 프로세스 제안은 기준판에 구현되어 있지 않다.
- 기준 커밋과 동일한 src 및 tests의 추적 C# 파일 182개를 정적 분석했다. App 47, Core 68, Start 1, Studio.Contract 1, App.Tests 23, Core.Tests 40, TemplateCheck 2개다. 아래 App과 Core는 각각 `src/Kl.App`, `src/Kl.Core`다. 행 번호는 기준 커밋 기준이다.
- 기존 구현과 후속 설계 제안을 구분했다. 외부 저장소는 수신부 교차 확인에만 사용했다. 실행본 조합의 실제 호환성, Windows 창 동작, 저장 장애 복구는 후속 검증 대상이다. 테스트 대장에는 Workbench에서 재현할 후보 39개, 양쪽 연동 확인 후보 79개, Launcher 유지 232개를 기록했다. 이번 작업에는 제품 코드 및 테스트 이전, 실행, 커밋이 없다.

## 1. 진입과 전환

| 경로 | 기준판 동작 | 분리 시 책임 |
|---|---|---|
| App/Program.Main → App.OnFrameworkInitializationCompleted → WorkspaceStart | 설치 경로와 사용자에 묶인 mutex와 `ked-window-<Id>` 파이프. 재실행은 4초 연결을 시도하고 기존 최상위 창을 복귀시킨다. 명령 본문은 없다. | Launcher 단일 인스턴스 유지. 새 프로세스에 별도 발견·제어 경로 필요 |
| WorkspaceStart.CreateWindow 18–27, Core/Startup | 세션 오류 또는 `--classic`은 기존 관리 화면. 기본과 `--manage`는 목록에서 기다린다. `--workspace` 단독 경로는 관리창 없이 Companion을 연다. 관리 옵션이 우선한다. | 기존 인수 호환과 첫 실행 정책은 Launcher. 자기 자신을 자식으로 실행하면 단일 인스턴스에 걸린다. |
| MainWindow.Projects 640–765, MainWindow.Workspace 21–61 | 행 열기·Enter·메뉴·새 작품·단일 폴더 열기가 ShowProject로 이어진다. OpenProject 계획과 폴더 일치, TryAttachWorkspace 성공 뒤 도구 모음을 연다. 같은 작품은 ReturnToGame으로 복귀한다. | Launcher가 선택과 등록, 중복 확인 담당. Workbench가 대화상자 우선 활성화 후 게임 복귀 |
| MainWindow.Workspace, MainWindow.cs 119–135 | 시작 중 또는 실행 중일 때만 Launcher 최소화. 복귀는 이전 최대화 상태와 열린 대화상자를 존중한다. 도구 모음이 열려 있으면 Launcher 닫기 거절. 닫힌 뒤 설정 콜백 해제, Detach, 목록 재구성, Launcher 복원 | 준비 완료와 게임 상태를 별도로 보고. 게임 시작 실패 시 Launcher와 복구 접근 유지 |
| MainWindow.Projects.OpenRecent | 다른 작품으로 전환할 때 소유 게임이 있으면 대화상자·편집기·저장을 먼저 검사한다. 사용자 확인 후 선택 행·화면·최근 대상·동일 프로세스를 재확인하고 RequestClose. 최대 50×100ms 기다리며 취소·거부·잔존 잠금을 구분한다. | 확인 UI는 Launcher, 실제 종료와 소유권 재검사는 Workbench. 외부 게임은 종료하지 않는다. |
| LeaveWorkspaceFor, CanChangeProject, OpenProject, Forget 계열 | 저장·열린 편집기·게임 또는 대화상자가 있으면 다른 작품으로 넘어가지 않는다. 모든 진입이 종료 확인을 띄우는 것은 아니다. 복사·새 작품·견본 갱신·제거에도 별도 제한이 있다. | 모든 진입에서 사용 상태를 조회. 사본만 저장과 저장 후 열기를 구분 |

목록 선택, `LauncherState`의 최근 순서, `WorkspaceFolder`와 `WorkspaceWindow`, `PlayerLink`의 실제 프로세스는 네 가지 별도 상태다. 행의 ‘실행 중’은 도구 모음이 열려 있다는 뜻이다. `Workspace`는 연결형 도구 실행을 고르는 플래그다. `DetachWorkspace`는 폴더만 비운다. 이를 프로세스 종료나 연결 완전 해제로 해석하면 안 된다.

직접 실행에서는 `BeginStartup`이 마지막 작품 열기, 사라진 작품 찾기, 손상 기록 복구, 설치 복구, 최초 견본 재생, 열린 견본 복귀, 새 프로젝트를 구분한다. `Startup`은 표시 갱신용이다. `CompanionWindow.Manage`가 직접 만든 관리창은 도구 모음과 함께 닫히며 템플릿 편집 중에는 종료를 막는다. 이 호환 경로의 프로젝트 없는 상태와 견본 선택은 Launcher에서 처리한다. WB08 이전에 기존 스크립트 경로를 제거하지 않는다.

## 2. CompanionWindow 기능 목록

| 파일과 진입점 | 유지할 동작 | 직접 의존과 분리 방법 |
|---|---|---|
| CompanionWindow.cs 생성자, Opened, Refresh | 장식 없는 자동 크기 창, 비활성 시작, 이동 손잡이, 런처 또는 게임 구성, 템플릿 표시, 게임 열기/게임으로, 이 대사 고치기, 현재 장면, 스토리, 리소스, 연출, 설정, 닫기 순서. 작품/이야기/위치, 별도 저장 상태, 줄임·툴팁·여러 줄 오류, 접근성 이름. 650ms 갱신과 창 감시 | Look, ButtonKind와 테마 필요. LauncherSession.Startup·InspectGame·PositionLabel·WorkspaceStory를 고정 세션 조회로 변경 |
| .Projects DescribeTemplate | 작품과 템플릿 이름 구분, 기본판 ‘정통 비주얼 노벨’, 사용자 ID, 패키지 표시명, 미선택·오류·정상 색상과 세부 정보. 같은 폴더에서도 변경 감지 | CatalogTemplate.Describe·PlaybackStatus 결과만 받는다. 필수 파일/선택 변경은 재검증 요청 |
| Play, ReturnToGame, Manage | 버튼을 누르는 사이 대상이 바뀌면 새로 고친다. 닫힌 게임을 ‘게임으로’로 다시 시작하지 않는다. 열린 대화상자, 최소화 복원, 실행 게임 전환, 실패 시 Alt+Tab 안내 | MainWindow 직접 참조를 Launcher 활성화 요청과 활성 상태 통지로 분리 |
| Locate, PrepareEditor, OpenEditor | 현재 위치 재검사, 중복 클릭 억제, 설치 확인, 미실행 도구 열기, 기존 창 focus, 새 창 hello, 준비·입력 중·거절·종료·불명 안내 | EditorInstall.Ensure, WorkbenchView, OwnedEditor, OpenTool, ContactEditor. 설치 대기 후 같은 작품·이야기·경로인지 재확인 |
| .Scene ShowScene | 250ms 갱신. 현재 줄, 배경·BGM, 카메라 좌표·확대·회전, 슬롯·인물·스프라이트·깊이·위치·크기·회전·숨김, 수치와 조건, 재생 대본 파일·행·명령. 실시간 미수신과 원본 표시 구분. 연출 이동 중 재진입 차단 | SceneInspection.InspectScene·CommandsAt·LocateStage. 줄이 바뀌면 이전 피드백 제거 |
| .Display Flip·Fit·WatchWindows | 6점 손잡이 왼쪽 드래그, 방향에 따른 점 배열과 줄바꿈, 최초 상단 중앙 16px, 12px 가장자리 맞춤, 화면 변경 시 보정. 활성 편집기 강조와 접근성 상태. Ked/Always/Off 핀, 비활성화·관리창 활성 시 최상위 해제 | Screens, RenderScaling, GetForegroundWindow, 소유 핸들, Launcher 활성 상태. 항상 위 해제 시 직전 핀 복귀 |
| .Keys ListenForKeys·InvokeShortcut | 기본 Ctrl+Shift+1…7 순서가 게임·대사·스토리·리소스·연출·런처·설정이다. Ctrl 또는 Ctrl+Shift와 상단 1…9, 미지정 허용. 중복 거부, 기본값 복구, 버튼과 동일 실행, 힌트 갱신 | 도구 모음과 관리창 터널 이벤트에만 적용. 입력칸·콤보·모달·키 편집·비활성·반복 누름 제외. KeyUp/비활성화/닫기 정리. Launcher에서 명령 전달 필요 |
| .Settings BuildToolbarSettings | 방향·항상 위·단축키·따라가기·도구 관리. 집필/연출/내 배치, 위아래·좌우·두 화면 선택, 미리보기와 크기·불가 사유, 적용·초기화 후 설정창 유지 | ShowWorkspaceSettings 역호출과 Navigate(Screen.Tools)를 양방향 명령으로 변경 |
| .Layout, WindowPlan, WorkspaceWindows | 게임 화면 우선, DPI·작업 영역·최소 크기 검사 후 필요한 편집기만 준비. 좁은 화면 거부. 화면 구성과 소유자 재검사, 위아래 배치 시 도구 모음 공간 확보. 초기화는 열린 일반 창만 각 화면 중앙에 배치 | Windows user32/DWM. 숨김·비활성·최소/최대화·제목 표시줄 없음·팝업·cloaked 제외. 핸들 재검사 후 SetWindowPos, 480ms 뒤 각 좌표·크기 오차 4px 미만 확인 |
| .Presets, LayoutBook, RelativeFrame | 게임과 세 편집기의 일반 창, 마지막 초점, 핀·방향·바 위치 저장. 이름 최대 32자, 중복 방지, 덮어쓰기·삭제 확인, 개명, 작품별 시작 배치 지정/해제. 복원 시 실패 역할 안내와 초점 복귀 | 겹침 최대 화면에 상대 좌표 저장. 화면 누락 시 첫 화면, 범위 보정. Running과 창 핸들 확인 뒤 한 번 복원. 수동 적용 시 자동 대기 취소. 구 AutoFold 무시 |
| Closing·Closed, ConfirmBackup | 견본 준비·설치 확인 중, 저장 중, 연결된 Director 생존 시 닫기 거부. 백업은 보류가 기본값. 해제 시 저장 이벤트·확인 콜백·수신기·화면/키 이벤트·타이머·관찰 종료 | 도구 모음 닫기만으로 Player·Assets·Tools를 종료하지 않는다. 전환 차단은 닫기 차단보다 넓다. |

일반 배치 최소값은 게임 800×450, 집필 1000×640, 연출 420×560, 리소스 280×420이다. 저장 배치 복원 시 게임은 320×180까지 허용한다. 초기화 목표는 각각 1280×720, 1440×860, 1660×860, 480×760이다. 역할에 따라 순서가 다른 두 화면 배치는 `GameAreas`와 `Plan`을 함께 검증한다.

## 3. 핵심 클래스와 상태 소유권

| 기준판 위치 | 의존 관계와 이관 범위 |
|---|---|
| Core/LauncherSession.cs 422–449, 539–569, 615–733 | Project는 WorkspaceFolder 우선이나 Play·SelectStory·RecordUse·SetPlayed는 최근 상태와 연결된다. Workbench()도 선택이 없으면 기록을 쓴다. Launcher가 최초 선택을 결정하고 성공 기록을 받는다. Workbench는 명시한 폴더·이야기·원고와 세션 세대를 검사한다. |
| Workbench.cs, KedProject, ProjectView, ProjectStory | 최초 선택은 하나뿐인 이야기 → 남아 있는 마지막 재생 → 첫 재생 가능 → 첫 이야기. 기존 선택이 사라졌으면 대체 금지. 복수 원고는 직접 선택, 연출은 CanStage(HasStaging 또는 HasDialogue) 필요. 프로젝트 도구의 비교 재생은 작업 이야기와 별개다. 파일 읽기·대상 확인만 이관한다. |
| Companion.cs, ProjectPlayback.cs, LauncherSession.Templates, PlayerStatus | TargetOf·SelectionOf·DefaultTarget·ResolvePlayer와 설치 버전·필수 파일·지문·템플릿 검증은 Launcher. EnterGame·InspectGame·StartGame·SendLine·ShowStand의 실행 및 재검사는 Workbench. TemplateContent.Extra와 DistributionStory.Inspect가 요구하는 작품 데이터 검사를 생략하지 않는다. |
| PlayerLink, ToolRunner.cs | IProcessStarter·SystemProcessStarter·IStartedProcess의 시작, PID, 핸들, 종료, 창 복원, 정상 종료 요청과 Player 보호만 이관. 설치본 선택, 일반 도구 실행, URL 열기, ProgramLocations 등록은 Launcher. |
| LauncherSession.Reading, ReadingChannel, SceneInspection | Track·SourceVersion·SourceMatches·CurrentReading·TryDisplayText·장면 조회는 Workbench. _samplePlayer는 분리. DialogueResult는 LauncherSession.Dialogue 및 DialogueLive의 표시 확인·배포 보류와 연결된다. |
| WorkspaceTools.cs, WorkspaceWire.cs | 역할별 EditorWindow, 프로세스와 통신 상대 결합, 추적·줄 이동·연출 미리보기 수신을 이관. _installed·_state.Picked·ToolCard.Pick은 실행 명세로 대체. OwnedEditor와 FollowPlayerLine의 최근 목록 비교를 제거한다. |
| WorkspaceSave.cs, StorySync, CastingBatch | 저장 수신기·UI 문맥·확인·export·합성·검증·교체·복구를 한 프로세스가 담당. ContentUnit 경로 검사, CastingFile.Hash, DistributionStory 및 CastingMedia 참조 검사는 필요한 부분만 분리. Launcher도 배포·사본 검증에서 같은 기록을 읽어야 한다. |
| MainWindow.Workbench, .Game, .Projects, .Tools, .ProjectMenu | 기존 ‘프로젝트 도구’ 화면, 이야기 선택·생성·복수 원고 선택·비교 재생·게임 구성·사본 저장은 Launcher에 보존. 활성 세션의 실행·창 제어는 Workbench로 위임한다. 기존 WorkbenchView는 화면 모델이며 신규 앱 전체가 아니다. |
| MainWindow.Modules, .Reading, .StorySync, .Assets, Ked.Studio.Contract | K05_MODULES와 K05_ASSETS는 별도 로컬 결합 시험 경로다. 내장 탭·모듈 로딩·닫기 협상은 Launcher에 보존. 화면 문구 시험, 저장·재생 등 공유 동작은 독립 규격으로 검증한다. 조건부 기능을 기본 Companion 버튼으로 오인하지 않는다. |
| LauncherState, LauncherPaths, ReleaseCatalog, InstalledTools, ToolInstaller, TemplateStore, TemplateCatalog, Kl.Start | 프로젝트·최근·고정·선택·등록, 보관함·배정·견본, 패키지·편집본·설치·버전·수리·업데이트·제거, 배포 검사·내보내기·배포 실행기는 Launcher에 남긴다. Workbench는 카탈로그를 로드하지 않는다. |

### 설정과 기록

- `WorkspaceStart.Local`은 `%LOCALAPPDATA%/Ked/workspace/<Id>`다. Id는 Launcher의 절대 BaseDirectory와 사용자명을 이어 붙인 UTF-8 SHA-256의 앞 20자리 16진수다. 새 exe 위치로 재계산하면 설정이 사라져 보인다. 기존 절대 경로를 받아 같은 사용자의 설정만 읽고 쓴다.
- `toolbar-keys.json`은 1024바이트 미만, 양수는 Ctrl+Shift, 음수는 Ctrl, 0은 해제다. 구 8번째 접기 항목을 버리고 7개 검증 후 임시 파일 교체. `layouts.json`의 Startup 키는 Windows에서 대문자화한 폴더 문자열의 SHA-256이다. 설정 경로 ID와 다르다. 손상된 배치 파일을 자동 덮어쓰지 않는다.
- `FollowPlayer`는 LauncherState의 `followPlayer`에 있고 기본값은 참이다. 변경 시 추적 이력을 초기화한다. Launcher만 state.json을 쓰게 하고 설정 변경과 최근 사용을 이벤트로 돌려준다.
- `LauncherSession.Dialogue.cs:105–143`은 `cache/dialogue/<projectId>/<targetId>/<fingerprint>/<digest>.json`에 거절을 남기고 표시 성공 시 제거한다. 세션의 표시 성공과 재시작 뒤에도 유효한 거절을 구분한다. 이 피드백을 누락하면 배포 판정이 달라진다.

## 4. 분리 전에 해결할 결합

1. **소유권 수명**　현재 LauncherSession은 창보다 오래 산다. 창 닫기에서 StopWorkspaceSave는 writer와 stager 수신기를 모두 취소하고 ObservePlayer(false)는 채널을 정리한다. 재개 시 기존 프로세스 발견과 실시간 채널 재연결은 별개다. 잔존 Tools의 F6와 기존 Player의 위치 보고를 자동 복구할 수 있다고 가정하지 않는다.
2. **작업 대상**　선택 행, 최근 첫 항목, 실제 프로젝트와 비교 재생 이야기가 달라도 저장 대상은 바뀌면 안 된다. 설치·원고 선택·전환·비동기 follow 직후에도 검증한다.
3. **쓰기 경합**　Saving은 프로세스 내부 플래그다. player.lock은 게임 실행 신호다. 둘 다 독립 세션의 동시 저장을 막지 못한다. 사본 교체 도중 프로세스가 사라지면 현재 역순 복구 코드가 실행되지 않는다.
4. **역할 확장**　현재 버튼, 순서, 배치와 단축키, 저장 시 stager 단일 조회가 세 역할을 전제한다. 역할별 대상·기능·필수 보조 실행 파일을 명시하고 누락과 미설치를 구분해야 한다.
5. **창 간 호출**　Launcher의 MainWindow 인스턴스, OwnedWindows, 키 이벤트, 활성화, 설정 열기, 설치 진행률과 취소를 프로세스 간에 직접 공유할 수 없다. [WB02 제안](WB02-WB08-PLAN.ko.md)에서 각각의 요청과 상태를 정의한다.
