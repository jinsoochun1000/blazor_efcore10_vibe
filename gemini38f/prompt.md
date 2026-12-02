# 요구사항 
- Blazor Web App 프로젝트 + EF Core 10 + MS-SQL 2025 Tutorial App 바이브 코딩 해주시오.
- Dapper 는 사용하지 않고, Entity Framework 10 아키텍처만 채택한다.
- DB 생성과 Demo 소스코드를 바이브 코딩한다. 

# 공통 요구사항 
- rules.md 개발 지침 준수 

# DB 접속 정보 
- SQL Server 
- Host: 192.168.45.2
- Port: 1433
- DB Name: BZEFCORE2
- User ID: BZEFCORE2
- Password: ****** (dotnet user-secrets에 저장)

# 프로젝트 규칙

## 문서 참조
- UI/화면/스타일 작업 시 반드시 `ui_ux.md`를 먼저 읽고 따른다.
- 현재 작업 내용은 `prompt.md`에 있다. 작업 시작 시 읽는다.
## 우선순위
- 규칙이 충돌하면 `rules.md` > `ui_ux.md` > `prompt.md` 순으로 따른다.
- `prompt.md`가 규칙과 충돌하면 임의로 진행하지 말고 먼저 질문한다.

# 작업 결과 기록 저장 - result_yymmdd_hhmm.md 
- 실무 개발 가이드 용도로 결과 내용을 doc 폴더 안에 "result_YYMMDD_HHMM.md" 형식 파일명으로 저장해 주시오 
- **경로 표기**: 문서 내 모든 파일 및 폴더 경로는 현재 폴더(프로젝트 루트)를 기준으로 한 **상대 경로(Relative Path)**로만 표기하시오. (`C:\...` 또는 `file:///...` 같은 상위 로컬 절대 경로는 절대 포함하지 말 것)
- **보안 마스킹**: `appsettings.json`이나 코드 내에 포함된 DB 접속 비밀번호, API Key, Secret, Token 등 민감한 정보는 모두 `******`로 마스킹 처리하시오.
- **시각화**: 아키텍처 구조, 컴포넌트 간 데이터 흐름, 주요 비즈니스 로직 시퀀스는 텍스트 나열 대신 **Mermaid.js 다이어그램**(`flowchart`, `sequenceDiagram` 등)을 적극 활용하여 작성하시오.
- **인코딩 및 언어**: 파일 인코딩은 **UTF-8(한글 깨짐 방지)**을 유지하고, 모든 설명은 명확하고 전문적인 한국어로 작성하시오.

# 작업 지시 prompt.md 기록 저장 - prompt_yymmdd_hhmm.md
- prompt.md 파일을 작업지시 기록용으로 doc 폴더에 "prompt_YYMMDD_HHMM.md" 형식 파일명으로 COPY 저장해 주시오.
- 그리고 같은 파일을 Z:\md_markdown\live 폴더에도 COPY 저장해 주시오 

###### latest update 261019 1030 - blazor webapp + efcore10  *이 라인은 이 파일(prompt.md)의  업데이트 기록 메모임. ######
