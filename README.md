# KED Workbench

Launcher의 프로젝트 목록에서 ‘작업 공간 열기’를 선택하면 한 작품의 게임과 제작 도구를 함께 사용할 수 있습니다. 작품 등록, 템플릿 관리, 도구 설치, 버전 선택과 게임 배포는 Launcher에서 합니다.

## Windows x64 개발판

.NET 10 SDK와 PowerShell 7을 사용합니다.

```powershell
dotnet test KedWorkbench.sln -c Release
./Publish-Workbench.ps1
```

`artifacts/KedWorkbench-win-x64.zip`을 세션 v2를 지원하는 L08 연동판 KedLauncher.exe가 있는 폴더에 풉니다. `workbench/KedWorkbench.exe`와 `workbench/workbench.json`이 생깁니다. 실행 중에는 교체하지 마세요. Launcher가 전달한 [실행 세션](docs/L08-REPORT.ko.md)이 필요합니다. exe만 직접 실행하면 종료합니다.

업데이트할 때는 편집기, 게임, Workbench와 Launcher를 모두 닫고 두 파일을 함께 교체하세요. WB11 이후 Launcher에는 내장 작업 공간이 없습니다. 설정 경로는 Launcher 설치 위치에 따라 정해집니다.

## 구성

- Kwb.App은 도구 모음, 설정, 입력, 창 배치와 앱 수명을 관리합니다.
- Kwb.Core는 한 작품의 Player 및 편집기 연결, 원고 동기화와 저장을 담당합니다.
- Kwb.Protocol은 Launcher와 주고받는 실행 정보와 제어 명령을 정의합니다. Launcher에 대한 프로젝트 참조가 없습니다.

이전 버전 문서 · [기준판 조사](docs/WB01-WORKSPACE.ko.md) · [계획](docs/WB02-WB08-PLAN.ko.md) · [검증 결과와 제한](docs/WB08-VALIDATION.ko.md)
