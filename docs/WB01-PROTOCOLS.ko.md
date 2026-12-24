# WB01 · 기존 Player·편집기 통신과 저장

[조사 본문](WB01-WORKSPACE.ko.md) · [원본 줄 색인](WB01-DEPENDENCIES.ko.md) · [후속 계획](WB02-WB08-PLAN.ko.md)

이 문서는 Launcher `eaa59e5` 기준의 현재 동작이다. 아래에서 ‘호스트’는 현재 Launcher 안의 Workspace이며 이전 후에는 Workbench다. Launcher와 Workbench 사이의 신규 메시지는 이 문서에 포함하지 않는다.

## 1. 수신부 대조

| 로컬 저장소와 조사한 HEAD | 확인 파일 | 확인한 역할 |
|---|---|---|
| ked-presentation-runtime `95bca152` | Assets/Ked.Presentation/Playback/Studio/{StudioConnection,TemplateLaunch}.cs, Stand/PlayerRequestFile.cs | 읽기 티켓·메인 스레드 보고, 실행 옵션, 파일 요청 파싱 |
| ked-story-director `0ded51e5` | src/Vn.App/{WorkspaceEndpoint,WorkspaceWire,WorkspaceSave}.cs | 원고 연결, 위치 이동, 저장 요청과 사본 내보내기 |
| ked-story-assets `0659655` | src/Sa.App/{WorkspaceEndpoint,WorkspaceWire}.cs | 프로젝트 확인과 창 활성화 |
| ked-story-tools `a9d9b6a` | src/St.App/{WorkspaceEndpoint,WorkspaceWire}.cs | 연출 시작 대기, 입력 보호, 합성 중 일시 정지, F6 |

외부 HEAD는 기준판에 고정된 배포 버전을 뜻하지 않는다. `Kl.App/tools.json`에서 player는 ked-presentation-runtime, st는 ked-story-tools다. Launcher와 Director의 WorkspaceWire는 같은 Git blob이다. Assets와 Tools는 서로 같고 일반 10초 한도를 쓴다. 55초 save 확장은 Director와 호스트에 필요하다.

## 2. Player 실행과 재사용

근거는 Core/Companion.cs, LauncherSession.cs:539–569, ProjectPlayback.cs, ToolRunner.cs:45–131, TemplateBinding.cs:43–45, PlayerLink.cs:48–279다.

| 소유 프로세스 생존 | player.lock 쓰기 열기 불가 | 상태 및 버튼 |
|---|---|---|
| 아니오 | 아니오 | Closed. 검증된 게임 홈을 한 번 시작 |
| 예 | 아니오 | Starting. 중복 시작 억제 |
| 예 | 예 | Running. 기존 창 복원·전환 |
| 아니오 | 예 | Unknown. 외부 게임 안내, 자동 요청·종료 금지 |

잠금 파일이 남아 있어도 쓸 수 있으면 실행 증거가 아니다. 접근 거부도 잠김으로 취급한다. `Starting(project)` 내부 함수는 소유 프로세스 생존 검사이며 종료 시 창 기록·미리보기 종류·채널을 정리한다. `Busy`는 생존 또는 잠금이다.

- `EnterGame`은 단일 이야기만 자동 선택할 수 있다. 검증된 Template 또는 Package가 필요하다. 일반 PC 등록 경로만으로 자동 시작하지 않는다. `StartGame`은 선택 이야기와 HasGame, 실행본 재검증, StorySync.CheckCurrent, 패키지의 고정 이야기·콘텐츠 검사를 거친다. 시작은 홈이다.
- 실행 파일 디렉터리가 작업 폴더다. `UseShellExecute=false`와 ArgumentList를 사용한다. Player에 `KED_PLAYER_SKIP_REGISTRATION=1`, 채널 생성 시 `KED_STUDIO_READING`을 넘기고 편집기 세션은 제거한다. 구 Windows Player가 다른 공용 player.txt를 덮지 못하게 기존 파일을 읽기 공유로 열고 잠금 획득·종료 또는 최대 200×100ms까지 유지한다.
- 최초 실행은 `--project <절대폴더>`로 시작한다. 바인딩이 있으면 아래 공통 인수를 먼저 추가한 뒤 기능 인수를 붙인다.

```text
--ked-launch <intent> --project-id <id> --target-id <id> --template-id <id>
--template-version <version> --target-story <story> --content-version 1 --save-version 1
```

| 동작 / intent | 추가 인수 | 실행 중 프로젝트 루트의 player-request.json |
|---|---|---|
| 게임 홈 / studioHome | 없음 | Title은 Busy이면 거절 |
| 이야기 / story | `--story <story>` | `story` |
| 일반 이동 / line | `--line line:<id>` | `line` |
| 저장 없는 미리보기 / previewLine | `--preview-line line:<id>` | `previewLine` |
| 시간 미리보기 / seek | 위 인수와 `--at-us <0 이상 정수>` | `previewLine`과 `atUs` |
| 인물 / stand | `--stand 인물[:의상[:표정]]`, 선택 `--background`, `--beside` | `stand` 객체에 character, outfit, expression, background, beside.character |

패키지의 작업 허용은 manifest features에서 각각 판정한다. 홈·미리보기 가능이 story 허용을 뜻하지 않는다. 비패키지 story는 기본 지원, 기본판 0.6.0/0.7.0은 stand와 previewLine, 0.5.0/0.5.1은 stand 지원이다. 다른 기능은 PlayerStatus.Support의 Unknown/Unsupported를 보존한다. 외부판 버전만으로 편집 기능을 추측하거나 일반 재생으로 대체하지 않는다. `distributionHome`과 start.json은 배포 경로에 남는다.

`Deliver`는 고정 실행 요청에서 소유 프로세스와 exe를 확인한다. ExclusivePreview 중 stand와 preview-line의 종류 변경은 이전 Player 종료 전 차단한다. 임시 파일에 null 생략, BOM 없는 UTF-8 JSON과 LF를 쓰고 예상 수정 시각·프로세스·잠금을 재확인한 뒤 덮어쓰기 이동한다. 연결 시 `studioRequest`, 바인딩 시 `kedLaunch`를 추가한다. 바인딩이 같은 유효한 최근 보고가 필요하다. 홈에서만 가능한 요청은 PublishFromHome 안에서 홈·요청·바인딩·생존을 다시 검사하고 게시와 Begin을 묶는다. 요청 성공은 표시 확인과 구분한다. StopReading은 기록한 패키지 요청과 내용이 같은 8192바이트 이하 파일만 삭제하고 채널을 닫는다.

## 3. Player 보고와 현재 장면

근거는 LauncherSession.Reading.cs, ReadingChannel.cs, SceneInspection.cs, LauncherSession.DialogueLive.cs다.

1. `Track`은 바인딩이 있거나 관찰 중인 기본판 0.6.0/0.7.0에서 요청을 만든다. 티켓은 `port:sessionGuidN:requestGuidN`이다. 프로젝트 식별값은 절대 폴더의 끝 구분자를 제거하고 Windows에서 대문자화한 UTF-8 SHA-256의 대문자 16진수다. TemplateBinding.ProjectId와 구분한다.
2. 호스트가 TCP loopback 임의 포트에 단일 연결을 받는다. 최초 45초, 다음 프레임 15초 제한이다. 길이 2바이트 unsigned big-endian, UTF-8 camelCase JSON, 수신 1…32768바이트, 응답 최대 4096바이트다. PlayerTemplate.Json은 중복·미정의 속성을 거절한다. Player는 변경 또는 약 1초마다 Unity Tick에서 스냅샷을 만들고 통신 스레드가 응답을 받는다. 최신 판정은 2500ms 미만이다. 단절돼도 재생은 계속된다.
3. 보고 필드는 `v, session, project, request, revision, story, line, mode, editable, edit, result`와 선택 `pid, scene, design`이다. 일반 v1, 패키지 v2는 살아 있는 소유 PID까지 확인한다. idle/error/play/preview, v2의 요청 의도에 맞는 home/stand만 허용한다. play/preview는 이야기와 `line:` 접두사, 길이 6…512, 제어문자 없음, 미리보기 대상 일치를 확인한다. 다른 모드는 줄·이야기·편집 가능 플래그를 허용하지 않는다.
4. 새 revision은 양수이며 edit=0, result=null로 시작한다. 과거 보고는 무시한다. 같은 revision에서 장면·디자인 갱신과 대기 중인 edit+1의 applied/rejected만 허용한다. 일반 응답은 `{}`다. 문구 시험은 최신 요청·revision·edit가 같고 editable이며 미처리 요청이 없을 때만 한 번 큐에 넣는다. 패키지는 replaceText 필요. 공백뿐인 본문, 400자 초과, 제어문자와 `< > { } # \`를 거부한다. 응답에 session/project/request/story/line/mode/revision/edit/text를 담는다. 화면 반영은 원고 저장이 아니다.
5. `PositionLabel`은 메모리로 표시한다. `CurrentReading(true)`는 소유·연결·잠금·이야기·동기화·원본 지문·줄 유일성을 강제 확인한다. 일반 조회 캐시는 요청과 revision 기준 1초 미만이다. `SourceVersion`은 game/story 전체, 선택 stories 하위, ked-project.json과 선택 파일의 JSON/Yarn 경로와 내용을 반영한다. 원본을 읽지 못하면 일반 시작과 검증된 위치 사용을 구분한다. 편집기에는 접두사를 뗀 ID를 준다.
6. `SceneFrame`은 패키지 줄 보고에서만 허용한다. 양수 sequence, 같은 revision에서 역행 방지, 중복 없는 슬롯 최대 64, 수치·조건 각 256, 키 1…256자를 검증한다. `CommandsAt`은 Yarn에서 해당 #line 직전 명령 블록과 파일·행을 찾는다. 실시간 결과를 추정하지 않는다. Design은 유효한 콜백과 digest·저장본 검사, displayed의 줄 존재가 필요하다. 게임 구성 미리보기는 저장된 상태로 현재 홈에서만 요청하고 표시·거절을 Launcher에 전달해야 한다.

## 4. 편집기 연결

`LauncherSession.OpenTool` → `WorkspaceTools.LaunchEditor` → `SystemProcessStarter.StartEditor` 순서다. 같은 역할·대상의 소유 창은 재사용하며 다른 작품·원고는 거절한다. 실행 파일명 조회로 Window, ProcessOnly, Unknown을 나눠 중복 실행을 보류한다. 프로세스만 있으면 개수와 PID 최대 4개를 안내한다. 이 조회로 소유권을 부여하지 않는다.

| 역할 | 첫 인수와 결합 대상 | 호스트 → 편집기 기능 |
|---|---|---|
| writer · Story Director | `stories/<story>/*.vnproject.json` 중 확정한 원고 하나 | hello, focus, locate, follow, export |
| assets · Story Assets | 프로젝트 루트. 이야기 변경과 독립 | hello, focus |
| stager · Story Tools | 이야기 폴더. 현재 장면에서 새로 열면 `--line <rawId>` 추가 | hello, focus, locate, follow, pause, refresh, resume |

- 도구 설치 디렉터리에서 실행한다. 자식마다 `KED_WORKSPACE_SESSION`에 새 GUID N을 넣고 읽기 티켓은 제거한다. Take는 환경값을 지운다. 파이프는 `ked-editor-`와 세션 문자열 SHA-256의 앞 32자리 16진수다. CurrentUserOnly, 비동기 양방향, 1개 인스턴스, 4바이트 signed little-endian 길이와 1…4096바이트 UTF-8 JSON이다.
- `WorkspaceCall(Version,Session,Request,Role,Target,Command,Value,Revision,Deadline)` → `WorkspaceReply(Call,Instance,Result,Features)`. 기본 직렬화의 대소문자를 유지한다. Target은 역할별 대상 절대 경로를 프로젝트와 같은 방식으로 해시한다. Version=1, Request와 Instance는 GUID N, Value 최대 256자, Revision 비음수, Deadline은 TickCount64 기준이다. 전체 Call 반향과 고정 상대 Instance를 검증한다. 중복은 duplicate, 기능 부재는 unsupported, 잘못된 결합·만료는 응답 없이 거절한다.
- 기본 3000ms, 일반 상한 10000ms, save 상한 55000ms. ContactEditor는 hello와 Features를 확인한다. 첫 hello 명령 자체가 무응답이면 소유자 확인 후 한 번 재시도한다. locate는 1200ms이며 읽기 재검증이 필요하다. closed/offline/stale/timeout은 호스트 판정이다. stager 준비 중은 preparing이다. 미지원 연출 이동은 창을 보여 주고 직접 검색을 안내한다.
- `FollowPlayerLine`은 관찰·설정 켜짐, 저장 중 아님, 현재 요청·이야기와 표시 일치가 필요하다. 새 위치마다 원본을 비동기 확인하고 채널·요청·revision·줄·생존·잠금을 재검사한다. 열린 writer/stager에만 병렬 전송한다. 역할별 (request, revision) 중복 억제, 1000ms, preparing/무응답은 최대 세 번 추가 시도, unsupported는 해당 창에서 중지한다. busy는 사용자 선택을 유지한다. 자동 열기·활성화·저장은 없다.
- Director는 IME 조합·미저장·입력·모달·줄 중복을, Tools는 초안·실시간 미리보기·콘솔·입력·모달·줄 유일성을 검사한다. 활성 창의 follow는 busy다. 명시적인 focus/locate만 창을 복원하고 활성화한다.
- Tools F6은 `session+"-play"`, 역할 stagePreview, 대상 이야기, 명령 preview, 값 rawId, 증가 revision, 5000ms다. 호스트가 소유·관찰·기한·저장 여부를 확인하고 새 Player 요청 ID를 발급한다. Unknown/Starting은 unavailable, Closed는 일반 PreviewLine 실행 경로를 탈 수 있다. sent/failed/rejected를 구분한다. Director의 저장 후 미리보기와 다르다.

## 5. Director 저장과 합성

근거는 WorkspaceSave.cs, StorySync.cs, CastingBatch.cs와 Director의 WorkspaceSave.cs다.

1. Director가 선택 줄과 입력 스냅샷을 잡고 `session+"-save"`, 역할 save, 대상 원고로 save 또는 preview(F6)를 보낸다. Value는 줄 ID, Revision은 증가, 기한은 50000ms다. 호스트는 UI 문맥에서 소유자·중복·기한·작품·이야기를 검사하고 Saving을 유지한다. 같은 요청을 시간 초과 후 자동 재실행하지 않는다.
2. stager 설치본과 같은 디렉터리의 st.exe 또는 st를 확인한다. 링크를 거절한다. 미설치는 tools, 외부 연출 창이나 pause 미완료는 busy다. 소유 Tools에 pause로 저장 요청 ID를 보내고 같은 ID로 성공 시 refresh, 실패 시 resume을 finally에서 시도한다. Tools는 55초 만료 시 다시 읽는다.
3. Director를 열 때 만든 StorySync는 stories/<story>, game/story/<story>의 JSON·Yarn과 프로젝트 명세·motions·emojis·.composed·.delivered·.ked-sync 파일을 추적한다. 영수증 자체는 digest에서 뺀다. 원고 외부 변경은 차단한다. 명시 저장에서는 새 합성 기록, 원고 기준 일치, 게임과 staging 짝 및 지문이 확인된 최신 연출만 받아들인다.
4. `.ked-cast-<guid>/copy`에 기준 파일을 복제하고 일치 여부를 확인한다. writer export에는 디렉터리 GUID와 저장 revision만 보내며 9500ms 제한이다. Director는 요청 시점의 스냅샷과 기존 사본 경로·링크를 검증해 내보낸다. 후속 입력은 미저장으로 남긴다.
5. staging/compose.json이 있으면 차단한다. 사본을 작업 폴더로 `st.exe compose <사본의 stories/storyId/staging> --json --utf8 --dry-run` 후 충돌이 없으면 dry-run 없이 실행한다. 각 11500ms 초과 시 직접 시작한 합성 자식 트리만 종료한다. dryRun·errors·beatsMoved·종료 코드를 검사한다. dry-run 종료 1의 held 단순 .yarn 이름만 백업 제안 대상이다. review 줄은 별도 안내한다.
6. 확인은 보류가 기본이다. 12초 초과 잔여 시간과 동일 writer를 확인하고 일회성 코드·줄·요청 ID·원본 스냅샷이 그대로일 때만 재시도한다. 수동 수정본은 프로젝트의 `.ked-backup-<guid>`에 보존한다. 합성 뒤 남은 시간이 4초 이내이거나 참여 편집기가 종료됐으면 반영하지 않는다.
7. progression 동일성, 추가·삭제 허용 목록(합성 기록 및 retired 보관소), ledger와 게임 Yarn 목록·지문, DistributionStory 검사·선택 줄·경고, 원본 재비교를 거친다. 변경 허용 영역은 story, exported/yarn, staging Yarn, 게임 Yarn, 합성 기록이다. 게임 파일을 뒤에 쓰고 `stories/<story>/.ked-sync.json`을 마지막에 반영한다. 기존 파일은 해시 재검사 후 교체하며 예외 시 역순 복구한다. 복구 실패는 임시 폴더를 보존한다. 여러 파일이 한 번에 원자적으로 교체된다는 보장은 없다.
8. `CheckCurrent`는 영수증이 있으면 현재 digest와 비교하고 없으면 기존 staging/.composed.json을 검사한다. 일반 저장은 saved/review다. 저장 후 미리보기는 소유 게임과 writer가 필요하다. 실패해도 previewFailed는 저장 성공이다. 175ms 간격으로 최대 6500ms, 기한 500ms 전까지 동일 요청·줄·이야기·검증된 preview를 확인하면 shown, 미확인은 sent다. conflict/failed/rejected/tools/busy와 결과 불명 unknown을 분리한다. unknown은 입력과 원본을 보존하고 확인부터 한다.
