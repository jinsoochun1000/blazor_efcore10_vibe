# 요구사항 
- 메뉴는 좌측에서 상단으로 이동하시오 
- 좌측 메뉴 제거, 상단 1단계, 2단계 드롭다운 메뉴 배치 
- 
- rules.md 개발 지침 준수 


## UI, 폰트 및 공통 스타일 (Global Styles)
- **글꼴**: 기본 나눔고딕 계열에서 "Pretendard Variable", Pretendard, -apple-system, BlinkMacSystemFont, 
           "Noto Sans KR", "Segoe UI", sans-serif; 로 교체, 한글이 뭉개지지 않도록 구현. 현대적인 고해상도 한극 고딕 폰트를 우선 지정 
- **폰트 스무딩 및 렌더링 최적화**: 브라우저가 작은 글자를 렌더링할 때 안티앨리어싱을 강제하고 텍스트 렌더링 최적화 속성을 부여
- 데이타 그리드 상단 라벨 사이즈 줄이고, 데이타 그리드 촘촘하게 배치 

# DB 접속 정보
- Host: 192.168.45.2
- Port: 1433
- DB Name: BZEFCORE1
- User ID: BZEFCORE1
- Password: ****** (dotnet user-secrets에 저장)

# 결과기록 
- 실무 개발 가이드 용도로 결과 내용을 DOC 폴더 안에 "result_YYMMDD_HHMM.md" 형식 파일명으로 저장해 주시오 
- **경로 표기**: 문서 내 모든 파일 및 폴더 경로는 현재 폴더(프로젝트 루트)를 기준으로 한 **상대 경로(Relative Path)**로만 표기하시오. (`C:\...` 또는 `file:///...` 같은 상위 로컬 절대 경로는 절대 포함하지 말 것)
- **보안 마스킹**: `appsettings.json`이나 코드 내에 포함된 DB 접속 비밀번호, API Key, Secret, Token 등 민감한 정보는 모두 `******`로 마스킹 처리하시오.
- **시각화**: 아키텍처 구조, 컴포넌트 간 데이터 흐름, 주요 비즈니스 로직 시퀀스는 텍스트 나열 대신 **Mermaid.js 다이어그램**(`flowchart`, `sequenceDiagram` 등)을 적극 활용하여 작성하시오.
- **인코딩 및 언어**: 파일 인코딩은 **UTF-8(한글 깨짐 방지)**을 유지하고, 모든 설명은 명확하고 전문적인 한국어로 작성하시오.

# 공통사항 
- prompt.md 파일도 doc 폴더에 "prompt_YYMMDD_HHMM.md" 형식 파일명으로 COPY 저장해 주시오.
