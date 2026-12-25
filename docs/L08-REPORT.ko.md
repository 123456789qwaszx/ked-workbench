# L08 3차 완료 보고 · ked-workbench

2026-12-25 · dev · 기준 7a08948c4ee59b1de8972dbc28a10c57b21c6979 · ked-launcher/docs/L08 1.0

구현과 테스트 커밋은 `7fb180ae3a4fbe078f2a72bf618e7aa7efed50ea`이다. 이 보고서는 별도 문서 커밋이다. 시작 시 작업 트리는 깨끗했다. 다른 저장소와 공통 견본 원본은 수정하지 않았다. 버전 변경, 푸시, 릴리스는 하지 않았다.

## 범위와 변경

- src/Kwb.Protocol의 Contract와 Control에서 세션 파일, 제작 명세, 실행 파일 지문, Windows 파일 소유자, 일회성 ID와 기한을 검사한다. 동일 사용자 파이프를 v2로 변경했다. 사용 ID는 사용자 임시 폴더의 ked-workbench-v2에 기록한다.
- src/Kwb.App의 Program, App.axaml 및 CompanionWindow에서 동일 작품 창 복귀와 전환 보류, 프로젝트 표시, Game과 PreviewStart를 처리한다. 도구가 열려 있으면 저장 여부를 임의로 판단하지 않고 Close를 차단한다. 사용자는 편집기에서 저장 또는 폐기를 확인한다. Launcher가 게임 종료와 전환을 요청하고 새 세션을 발급한다. 빈 작품도 루트별 명명된 뮤텍스로 잠가 조회만으로 폴더를 만들지 않는다.
- src/Kwb.Core의 KedProject, EditorTarget, EditorTools, WorkspaceWire, WorkbenchSession, Environment, Process에서 고정 대상과 도구별 세션, Install 회신 재검증을 적용했다. WorkspaceSave, StorySync, CastingBatch, DistributionStory에서 사본 저장, 출력 소유권·참조·지문 검사, 변경 재확인과 역순 복구를 담당한다. 일정은 사본에서 검사하며 동기화 지문 범위는 Launcher StorySync와 맞췄다.
- Playback, PlayerLink, Reading, ReadingChannel, SceneInspection, DialogueResult를 바꿨다. GameStart, PlayerTemplate, ProgramLocations, TemplateBinding을 제거했다. Publish-Workbench.ps1에서 protocol 2와 소문자 해시를 쓴다. README, tests/Kwb.Tests와 tests/LauncherInterop을 갱신했다. 전체 43개 파일은 `git show --name-status 7fb180a`로 확인한다.
- `rg -n 'stories/|game/story|--story|--target-story|--target-id|PlayStory|ked-player|\.ked-cast|\.Story\b|\.Binding\b|--line|fallback' src tests README.md`에서 EditorTools의 Stager 전용 `--line`만 남는다. Player 인수는 `--preview-line`이다. 도구명, 원고의 Chapter·Episode·대사 ID는 유지한다. 과거 WB 문서는 당시 구현 기록이다.

## 7개 선행 리포트와 구현 대조

| 저장소 | 확인한 계약과 처리 |
|---|---|
| ked-story-director | docs/L08-REPORT.ko.md와 Vn.App/WorkspaceSave.cs, WorkspaceEndpoint.cs, Vn.Authoring/Serialization/DirectorSave.cs 및 Chapters/ExportDelivery.cs를 대조했다. 시작 대상은 story/project.vnproject.json이다. 최초 생성은 Launcher의 명시적 --create-manuscript 호출이다. 세션 키 뒤에 -save를 붙인 WorkspaceCall v1, role save, command save 또는 preview, 줄 ID, 증가 revision, 50초 기한을 받는다. writer의 export에는 같은 revision과 사본 GUID만 보낸다. .ked/<GUID>/copy가 실제 작업 루트다. 성공한 export를 한 요청에서 다시 호출하지 않는다. |
| ked-story-tools | docs/L08-REPORT.ko.md, St.Cli/StCli.Compose.cs와 St.App/WorkspaceEndpoint.cs 대조. staging의 유효한 Yarn이 있으면 사본에서 st compose "<사본>\story\staging" --json --utf8 한 번을 실행한다. UTF-8로 응답을 읽고 owner, staging, dialogue, out, 종료 코드, errors, held, beatsMoved와 두 출력 기록을 검사한다. 연출이 없으면 Director 단독이다. pause 후 성공 시 refresh, 실패 시 resume이다. |
| ked-presentation-runtime | REPORT.ko.md, TemplateLaunch, PlayerRequestFile, StudioConnection, StudioDisplay와 대조했다. --project와 --ked-launch, .ked/player.lock 및 player-request.json, port:session:request 티켓과 PID를 사용한다. 화면 수정에는 version, session, projectId, request, pid, revision, mode, line 및 edit, text 10필드가 필요하다. 주기적 화면 보고와 일회성 수정 응답을 구분한다. |
| ked-story-assets | docs/L08-REPORT.ko.md대로 루트를 전달한다. st-assets/2 사용처 판정과 삭제 보류는 Assets 소관이다. 누락 도구는 Launcher에 Install을 요청한다. |
| ked-motion-tool-characterRig | docs/L08-REPORT.ko.md의 game/script/<장면>.motions.json 및 game/motions.json을 검사 대상에 포함하고 원고 저장 때 교체하지 않는다. |
| ked-template-classic | REPORT.ko.md의 0.7.2 실물 패키지와 대조했다. previewStart가 있고 previewLine은 구형 preview와 모드가 다르다. |
| ked-template-cycle | REPORT.ko.md의 0.7.2 실물 패키지와 대조했다. schedule 챕터 참조와 기능 선언을 검사한다. previewStart 미지원 시 홈으로 자동 전환하지 않는다. |

## 실측

Windows x64, .NET SDK 10.0.302, PowerShell 7.6.9. 실제 파이프와 창 검사는 동일 Windows 사용자 환경에서 실행했다. 격리 환경에서는 CurrentUserOnly 파이프 두 건이 null을 반환했다. 한글 경로의 CLI 출력 비교 실패는 StandardOutputEncoding을 UTF-8로 지정해 해결했다. 표시 직후에는 편집 불가일 수 있어 실제 수정 검사는 editable을 기다린다.

| 검증 항목 | 입력 및 명령 | 기대 결과 | 실제 결과와 증거 | 판정 |
|---|---|---|---|---|
| 공통 자료 | pwsh -NoProfile -File ../ked-launcher/docs/L08/Test-L08.ps1 | 고정 입력 성공 | PASS L08-4C | 통과 |
| 빌드와 회귀 | 아래 Release 명령, Classic 환경 | 실패 없음 | 빌드 경고·오류 0, 69/69 통과, 건너뜀 0 | 통과 |
| 세션과 제어 | HostTests, ContractTests, Editors, WorkspaceWireTests | 만료·재사용·변조·중복·잘못된 대상/설치 거부 | 명세 변경과 티켓 불일치, 동일 세션 파일·요청 ID 재사용, 중복 소유권 거부. 잘못된 설치 지문 거부 후 정상 회신으로 Player 없이 Assets 실행 대역 확인 | 통과 |
| 견본과 응답 | InstalledTests.L08FixturesAndLateDisplay, L08DisplayAndStudioArguments | 동일 줄 ID의 전 작품 응답 거부 | 한글 공백 경로의 empty, dialogue, classic, cycle 사본 검사. demo_001 지연 표시·수정 거부와 원고 보존, 없는 일정 챕터 거부. display 9건과 재소비 거부, 제작용 유효 인수 배열 5건 일치 | 통과 |
| 실패와 복구 | StorySyncTests와 SaveWithRealComposer | 실패 시 마지막 결과 보존 후 새 요청 성공 | 실제 Director ExportCopy와 st.exe에 사본의 없는 줄을 주입해 실패, 원본 Yarn 유지, 성공 기록 미생성, 중복 요청 거부. 다음 revision으로 ‘두 장’을 ‘세 장’으로 변경하고 shot_reset_all·shot_zoom과 demo_002 원문 바이트 유지. 외부 수정과 중간 교체 실패 복구도 검사 | 통과 |
| 편집기와 Player | RealEditors, RealTitle | 역할별 연결, 홈·미리보기·수정 | 실제 편집기 3개 hello 및 종료. Classic sf01_007, Cycle cy_alone_002에서 홈, 줄 미리보기, 본문 적용과 구 응답 거부. Cycle 별도 1/1 통과. 위치 추적 및 F6의 Stager 상대는 대역 | 통과 |
| 패키지와 Launcher | tests/LauncherInterop | 양방향 파이프와 중복 방지 | Launcher의 WorkbenchV2 소스를 직접 컴파일한 호스트와 패키지 EXE로 PASS Launcher v2 GetState Activate replay Close Show empty. 재사용 프로세스 종료 1, 동일 작품 재호출은 기존 PID 유지 | 통과 |
| 전체 제품 | 실제 Launcher UI에서 설치·전환·저장·배포 | 제작부터 감상용 ZIP까지 | Launcher UI 전체와 연결한 수동 저장, 강제 종료 후 수동 복구, 17개 입력의 Runtime 자체 CLI 파서, 게임 완주·배포는 이번 제품 검사 범위 밖이다 | 미실행 |

## Launcher 인계

버전 **0.1.1**, protocol **2**. 이전 로컬 패키지를 보존하기 위해 이번 결과를 artifacts/L08에 분리했다. Git에서 제외되는 파일이다. ZIP 내부 두 파일을 스트림으로 다시 해시해 원본과 일치함을 확인했다.

| 경로 | SHA-256 |
|---|---|
| artifacts/L08/KedWorkbench-win-x64.zip (44,193,369바이트) | `123860c2a974e18a329aa604a347679276c5ec2c699a911360f03773608292a4` |
| artifacts/L08/workbench/KedWorkbench.exe | `86b4b2c309c1f9547f1d0eaad73a7abd254fbc3fb51f7429598b20079d9fa760` |
| artifacts/L08/workbench/workbench.json | `52deb1fdef5e1ca070546b9f3c862b96bb53615a976e06b8e7dc1b1978adceec` |

Launcher의 Kl.Core/WorkbenchV2/Contract.cs와 동일한 JSON 계약이다. MainWindow.External.cs의 발급 티켓과 GetState 준비 확인, LauncherSession.Workbench.cs의 ResolveEditor를 대조했다. Control.Send는 Workbench에서 호출자가 새로 발급한 request를 유지하고 확인 시점의 Launcher 구현은 전송 직전에 다시 발급한다. 실제 송신 ID를 기준으로 회신을 대조한다. settings 원문 UTF-8 SHA-256 소문자 앞 24자를 수신 측 접두사에 붙인다. 길이는 little-endian 4바이트, 본문은 UTF-8이다. payload.deadline은 Environment.TickCount64 기준 밀리초다. 아래 값은 구조 예시이며 실행 시 새로 발급한다.

Launcher → Workbench의 상태 조회와 회신

```json
{"version":2,"session":null,"projectId":null,"request":"11111111111111111111111111111111","action":"GetState","payload":{"value":null,"deadline":123456789}}
{"version":2,"session":null,"projectId":null,"request":"11111111111111111111111111111111","ok":true,"result":{"session":"55555555555555555555555555555555","projectId":"33333333333333333333333333333333","projectHash":"307d419e20b5ec7ef4bac5e2da1f202e58eb82c3763610a797b3e184bcef95fe","root":"D:\\KED\\야간 열차","visible":true,"game":"Closed","saving":false,"editors":false,"modal":false,"result":"ok","pid":1234},"problem":null}
```

Workbench → Launcher의 설치 요청. 성공 시 응답은 같은 식별자와 Status를 사용하고 result.resolved에 검증한 Tool을 넣는다.

```json
{"version":2,"session":"55555555555555555555555555555555","projectId":"33333333333333333333333333333333","request":"22222222222222222222222222222222","action":"Install","payload":{"value":"stager","deadline":123456789}}
```

### 재현 명령

```powershell
$env:KWB_CLASSIC=(Resolve-Path ../ked-template-classic/Builds/L08-final/templates/ked-template-classic/0.7.2/template).Path
$env:KWB_WRITER=(Resolve-Path ../ked-story-director/src/Vn.App/bin/Release/net10.0/StoryDirector.exe).Path
$env:KWB_ASSETS=(Resolve-Path ../ked-story-assets/src/Sa.App/bin/Release/net10.0/KedStoryAssets.exe).Path
$env:KWB_STAGER=(Resolve-Path ../ked-story-tools/src/St.App/bin/Debug/net10.0/St.App.exe).Path
$env:KWB_COMPOSER=(Resolve-Path ../ked-story-tools/src/St.Cli/bin/Debug/net10.0/st.exe).Path
$env:KWB_L08=(Resolve-Path ../ked-launcher/docs/L08).Path
dotnet test KedWorkbench.sln -c Release --no-restore -m:1 -p:UseSharedCompilation=false
$env:KWB_CLASSIC=(Resolve-Path ../ked-template-cycle/Builds/L08/templates/ked-template-cycle/0.7.2/template).Path
dotnet test -c Release --no-build --filter FullyQualifiedName~RealTitle
./Publish-Workbench.ps1 -Destination artifacts/L08/workbench -NoZip -Options @('-m:1','-p:UseSharedCompilation=false','-p:NuGetAudit=false','--source',"$HOME/.nuget/packages")
Compress-Archive -LiteralPath artifacts/L08/workbench -DestinationPath artifacts/L08/KedWorkbench-win-x64.zip -Force
dotnet build tests/LauncherInterop -c Release -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false --source "$HOME/.nuget/packages"
dotnet tests/LauncherInterop/bin/Release/net10.0/LauncherInterop.dll artifacts/L08/workbench/KedWorkbench.exe
```

### 남은 결정

- Classic 설치 패키지의 sample-project에는 .delivered.json과 .composed.json이 없다. Director ExportDelivery.Owners는 미등록 재생 결과를 거부한다. Launcher에서 신뢰한 패키지의 출력 소유권을 검증하고 복원하는 절차를 Director와 확정해야 한다. Workbench는 기록 없는 기존 결과를 임의로 등록하거나 덮어쓰지 않는다. 실물 저장 시험은 두 기록이 있는 공통 classic 사본에서 수행했다.
- Tools는 *.retired.yarn을 제외하지만 확인한 Director는 *.yarn 전체를 센다. 보관 파일만 남은 경우 양쪽의 삭제 확인 규칙을 통일해야 한다. 마지막 연출의 삭제 승인은 Director가 담당한다.
- 실제 앱의 미저장 확인 대화상자에서 취소 후 전환, Launcher UI의 다운로드와 재설치, 실제 Director 창에서 키 입력으로 시작하는 전 구간 저장은 Launcher 통합 검사에 남긴다. 실물 저장 시험에서 WorkspaceCall 발신은 대역이고 사본 출력 라이브러리와 합성 프로세스는 실물이다.
