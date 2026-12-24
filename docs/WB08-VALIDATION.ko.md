# WB08 · Windows 개발판 검증

기준은 ked-launcher eaa59e5이다. 두 저장소의 WB08 dev 조합은 제어 계약 v1을 사용한다. 테스트는 별도 임시 작품에서 실행했다. 이 기록은 [원래 계획](WB02-WB08-PLAN.ko.md) 중 실제 확인한 범위를 표시한다.

| 단계 | 변경 및 주요 검증 |
|---|---|
| WB02 b69123a | ContractTests에서 실행 정보, 경로와 메시지 경계를 검사했다. |
| WB03 3598483 | HostTests에서 작품 중복 열기, 명세 교체와 역방향 호출을 검사했다. |
| WB04 a4f53d7 | CompanionLayoutTests, LayoutBookTests, ToolbarGrip/Key/SettingsTests에서 배치, 이동, 키와 설정을 검사했다. 헤드리스 렌더링으로 도구 모음과 설정창을 확인했다. |
| WB05 cb3578a | PlayerLinkTests와 ReadingTests를 이전했다. InstalledTests.RealTitle에서 Classic 게임 홈과 줄 미리보기 응답을 확인했다. |
| WB06 7036d12 | WorkspaceWireTests와 InstalledTests.RealEditors에서 Director 0.14.1, Assets 0.7.0, Tools 0.4.1의 연결과 종료를 확인했다. 연출 준비 중 응답도 허용한다. |
| WB07 9fe617e | StorySyncTests, WorkspaceSaveTests, HostTests로 동기화와 복구 자료 보존을 확인했다. SaveWithRealComposer는 모의 Director의 export 응답과 실제 st.exe를 사용해 저장 후 중복 요청 거절까지 확인했다. |
| WB08 | Launcher RemoteWorkbenchTests에서 헤드리스 MainWindow의 작품 열기, 실제 배포 Workbench와 Classic Player, 자동 최소화, 실제 Director 실행 중 닫기 거절, Director 종료 후 도구 모음만 닫기, 게임 유지, 같은 PID 복귀와 정상 종료를 확인했다. |

## 재현

Windows x64, .NET 10, Classic 0.7.2가 포함된 Studio 0.9.1 설치 사본을 사용한다. 편집기 중복 실행 방지를 위해 기존 편집기는 닫고 시험한다. 아래 bundle과 exe에 각각 설치 폴더와 Publish-Workbench.ps1이 출력한 경로를 지정한다.

```powershell
$env:KWB_CLASSIC = Join-Path $bundle 'templates/ked-template-classic/0.7.2'
dotnet test KedWorkbench.sln -c Release -p:NuGetAudit=false
$env:KWB_TEST_EXE = $exe
$env:KWB_TEST_BUNDLE = $bundle
$env:KED_TE_CLASSIC = $env:KWB_CLASSIC
$env:KED_TE_START = Join-Path $bundle 'export/KedStart.exe'
$env:KED_TE_OUTPUT = Join-Path $env:TEMP ([guid]::NewGuid().ToString('N'))
dotnet test ../ked-launcher/KedLauncher.sln -c Release -p:NuGetAudit=false
```

Workbench 60개, Launcher Core 437개와 App 87개 통과, 실패 0개. 외부 템플릿 편집기에서 사람이 저장해야 하는 InstalledEditorReturnsSavedMargin 1개는 건너뛰었다. InstalledClassicRoundTrip은 통과했다. 환경 변수가 없으면 설치본 시험이 생략된다. Launcher의 기존 내장 경로 시험은 독립 실행본의 검증 수에 포함하지 않는다.

## 운영과 남은 검증

- 기존 설치본의 사본에 개발판 Launcher와 workbench 하위 폴더를 함께 둔다. 업데이트 ZIP에는 두 실행 파일만 있다. 배포 워크플로, 서명, 자동 설치·갱신과 공개 릴리스는 별도 작업이다. 실행 파일이 없으면 내장 경로가 유지된다. 시작 실패 시에는 중복 실행을 피하기 위해 오류를 표시한다.
- 실행 중 도구 삭제를 보수적으로 제한한다. 도구 목록은 세션에서 받으며 현재 연결 동작은 writer, assets, stager 기준이다. 새 역할에는 실행과 통신 구현이 필요하다. 템플릿 선택이 바뀌면 작품을 다시 연다.
- 저장 도중 오류가 나면 역순으로 되돌린다. 작품 아래 `.ked-cast-*/pending.json`이 남으면 새 세션을 차단한다. 작품 전체와 해당 폴더를 함께 보존하고 교체 전후 지문과 백업을 확인한다. 중단 기록을 모의로 검증했다. 강제 종료 후 자동 복원은 제공하지 않는다.
- 정식 배포 전에는 실제 다중 모니터와 혼합 배율, Cycle과 도구 구성이 다른 템플릿, 설치 취소, 복수 원고 전환, Launcher 재시작, 실제 편집 중 저장과 연출 F6의 연속 동작을 추가 검증한다. 기존 테스트 대장과의 개별 대응 및 전 기능의 동등성 확인은 남아 있다.
