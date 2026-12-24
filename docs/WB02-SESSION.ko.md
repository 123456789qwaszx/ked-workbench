# WB02 · 실행 계약 v1

[기계 판독 계약](../src/Kwb.Protocol/Contract.cs)의 Start, Tool, Binary, Command, Status가 양쪽 기준이다. JSON 필드명은 C# 대소문자 그대로다. 필수 인수 누락, 중복·미정의 속성, 깊이 10 초과는 거절한다.

Launcher는 현재 사용자 임시 폴더에 세션별로 새 파일을 쓰고 닫은 후 KedWorkbench.exe --session "<절대 경로>"로 실행한다. 자식 환경 KED_WORKBENCH_TICKET에 명세 바이트의 SHA-256을 넣고 자식은 즉시 환경에서 제거한다. 유효 기간은 최대 120초다. 체크섬은 파일 교체 검출용이며 같은 계정의 임의 프로그램을 신뢰할 근거가 아니다. 최초 실행 시 Launcher의 Hello 확인까지 자식을 시작하지 않는다. 세션 ID는 GUID N이고 새 작품이나 이야기로 바꿀 때 새로 발급한다.

Root와 Story가 편집 대상이다. Binding은 선택된 v2 바인딩 JSON, 구판은 null이다. SelectionHash는 ked-player.json의 유무와 변경을 확인한다. Player와 도구별 Program, Composer는 절대 경로와 파일 지문이다. 실행 인수는 호스트가 역할별로 조립한다. 예를 들어 assets의 Target은 작품 루트이며 writer는 확정한 원고 하나다. Tools에 역할이 없으면 미제공, Program만 빠졌으면 미설치다. 기존 키 번호는 유지한다.

## 제어

설정 경로에 따른 양방향 별도 CurrentUserOnly 파이프로 요청당 한 연결을 사용한다. 4바이트 little-endian 길이 뒤 UTF-8 JSON 1…131072바이트. Version=1, Request=GUID N, Deadline=TickCount64 기준. GetState 발견 외에는 세션이 같아야 한다. 상태는 매번 전체 스냅샷으로 반환한다. 무응답을 종료로 간주하지 않는다. 상태 변경 명령은 자동 재시도하지 않는다.

| 방향 | 명령 | 처리 |
|---|---|---|
| 양쪽 | Hello, GetState | 발급한 세션 확인, 재접속, 준비와 게임 상태 구분 |
| Launcher → Workbench | Activate, Settings, Key, CloseGame, CloseToolbar, Close, Active, Editor, Game, PlayStory | 창 복귀, 설정, 키, 게임·도구 모음·세션 종료, 활성화 상태, 편집기 열기와 이야기 실행 |
| Workbench → Launcher | Show, Tools, Install, Follow, Used, Dialogue | 관리창, 설치, 설정·사용 기록, 게임 구성 회신. 설치 뒤 Status.Resolved로 실행 정보 반환 |

작업 공간 표시 → 게임 Starting/Running일 때만 최소화 → 닫기 시 저장·writer·모달 검사 → 잔존 자식이 있으면 창만 닫고 소유권 유지 → 같은 작품 복귀 또는 마지막 자식 종료. 전환 취소와 외부 게임은 현 작업을 보존한다. 작업 공간이 사라졌을 때 다른 프로세스를 PID만으로 인수하지 않는다.

저장과 편집기 역방향 export는 제어 파이프와 별도다. [기존 계약](WB01-PROTOCOLS.ko.md)을 유지한다. 설치 취소나 늦은 회신으로 대상이 바뀌지 않게 실행 직전에 재확인한다. 버전 불일치와 만료는 실행 거절, 손상된 실행 파일은 재검증 요청, 저장 결과 불명은 수동 확인이 원칙이다.

0.1.1부터 OpenHome 기본값은 true다. 프로젝트 도구에서 편집기만 요청하면 false로 열고 Editor를 전송한다. Game은 게임 창 복귀 또는 홈 실행을 요청한다.
