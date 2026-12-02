using BzEfCore.Web.Domain.Constants;

namespace BzEfCore.Web.Infrastructure.Data.Seed;

/// <summary>기초 데이터 원천(마스터 사전). <see cref="DataSeeder"/> 가 이 값을 조합하여 대량 데이터를 생성한다.</summary>
internal static class SeedData
{
    public sealed record CodeDef(string Code, string Name, string? Attr1 = null, string? Attr2 = null);
    public sealed record GroupDef(string GroupCode, string GroupName, string Description, CodeDef[] Codes);
    public sealed record RegionDef(string Code, string Name, string AreaCode, string[] Districts);
    public sealed record DeptDef(string Code, string Name, string? ParentCode);
    public sealed record CategoryDef(string Code, string Name, string Unit, int MinPrice, int MaxPrice, string[] Items);

    public static readonly RegionDef[] Regions =
    [
        new("SEOUL", "서울특별시", "02", ["강남구", "영등포구", "마포구", "송파구", "구로구", "중구"]),
        new("BUSAN", "부산광역시", "051", ["해운대구", "부산진구", "사상구", "강서구"]),
        new("DAEGU", "대구광역시", "053", ["수성구", "달서구", "북구"]),
        new("INCHEON", "인천광역시", "032", ["연수구", "남동구", "부평구", "서구"]),
        new("GWANGJU", "광주광역시", "062", ["서구", "북구", "광산구"]),
        new("DAEJEON", "대전광역시", "042", ["유성구", "서구", "대덕구"]),
        new("ULSAN", "울산광역시", "052", ["남구", "울주군", "북구"]),
        new("SEJONG", "세종특별자치시", "044", ["한솔동", "조치원읍", "어진동"]),
        new("GYEONGGI", "경기도", "031", ["성남시 분당구", "수원시 영통구", "용인시 기흥구", "화성시", "안양시 동안구", "고양시 일산동구"]),
        new("GANGWON", "강원특별자치도", "033", ["춘천시", "원주시", "강릉시"]),
        new("CHUNGBUK", "충청북도", "043", ["청주시 흥덕구", "충주시", "제천시"]),
        new("CHUNGNAM", "충청남도", "041", ["천안시 서북구", "아산시", "당진시"]),
        new("JEONBUK", "전북특별자치도", "063", ["전주시 덕진구", "익산시", "군산시"]),
        new("JEONNAM", "전라남도", "061", ["여수시", "순천시", "목포시"]),
        new("GYEONGBUK", "경상북도", "054", ["포항시 남구", "구미시", "경산시"]),
        new("GYEONGNAM", "경상남도", "055", ["창원시 성산구", "김해시", "진주시"]),
        new("JEJU", "제주특별자치도", "064", ["제주시", "서귀포시"]),
    ];

    /// <summary>지역 가중치 (수도권 비중 높게)</summary>
    public static readonly int[] RegionWeights = [30, 6, 4, 5, 3, 4, 2, 2, 25, 2, 2, 3, 2, 2, 3, 3, 2];

    public static readonly GroupDef[] CodeGroups =
    [
        new(Domain.Constants.CodeGroups.Position, "직급", "사원 직급 (Attr1 = 직급 레벨)",
        [
            new("POS01", "사원", "1"), new("POS02", "주임", "2"), new("POS03", "대리", "3"),
            new("POS04", "과장", "4"), new("POS05", "차장", "5"), new("POS06", "부장", "6"),
            new("POS07", "이사", "7"), new("POS08", "상무", "8"), new("POS09", "전무", "9"),
            new("POS10", "대표이사", "10"),
        ]),
        new(Domain.Constants.CodeGroups.EmpStatus, "재직상태", "사원 재직 상태",
        [
            new(EmpStatuses.Active, "재직", "success"), new(EmpStatuses.Probation, "수습", "info"),
            new(EmpStatuses.Leave, "휴직", "warning"), new(EmpStatuses.Retired, "퇴직", "default"),
        ]),
        new(Domain.Constants.CodeGroups.CustType, "고객유형", "거래처 법적 유형",
        [
            new("CORP", "법인사업자"), new("INDV", "개인사업자"), new("PUBLIC", "공공기관"), new("OVERSEAS", "해외법인"),
        ]),
        new(Domain.Constants.CodeGroups.CustGrade, "고객등급", "거래 등급 (Attr1 = 기본 할인율 %)",
        [
            new("VIP", "VIP", "10", "#7c3aed"), new("GOLD", "골드", "5", "#d97706"), new("SILVER", "실버", "3", "#64748b"),
            new("BRONZE", "브론즈", "1", "#b45309"), new("NORMAL", "일반", "0", "#94a3b8"),
        ]),
        new(Domain.Constants.CodeGroups.Region, "지역", "광역 시·도",
            [.. Regions.Select(r => new CodeDef(r.Code, r.Name, r.AreaCode))]),
        new(Domain.Constants.CodeGroups.OrderStatus, "주문상태", "주문 진행 상태 (Attr1 = UI 색상)",
        [
            new(OrderStatuses.Received, "접수", "info"), new(OrderStatuses.Confirmed, "확정", "primary"),
            new(OrderStatuses.Shipping, "배송중", "warning"), new(OrderStatuses.Delivered, "배송완료", "success"),
            new(OrderStatuses.Canceled, "취소", "error"),
        ]),
        new(Domain.Constants.CodeGroups.PayMethod, "결제수단", "주문 결제 수단",
        [
            new("CARD", "법인카드"), new("TRANSFER", "계좌이체"), new("BILL", "전자어음"), new("CASH", "현금"), new("CREDIT", "외상(월말정산)"),
        ]),
        new(Domain.Constants.CodeGroups.Unit, "단위", "재고/판매 단위",
        [
            new("EA", "개"), new("BOX", "박스"), new("SET", "세트"), new("KG", "킬로그램"),
            new("M", "미터"), new("L", "리터"), new("PACK", "팩"), new("ROLL", "롤"), new("LIC", "라이선스"),
        ]),
        new(Domain.Constants.CodeGroups.Bank, "은행", "금융기관 코드 (금융결제원 표준)",
        [
            new("004", "KB국민은행"), new("088", "신한은행"), new("020", "우리은행"), new("081", "하나은행"),
            new("011", "NH농협은행"), new("003", "IBK기업은행"), new("090", "카카오뱅크"), new("089", "케이뱅크"),
            new("092", "토스뱅크"), new("023", "SC제일은행"), new("032", "부산은행"), new("031", "iM뱅크"),
        ]),
    ];

    public static readonly DeptDef[] Departments =
    [
        new("D000", "(주)비젯코어 본사", null),
        new("D100", "경영지원본부", "D000"),
        new("D110", "인사팀", "D100"), new("D120", "재무회계팀", "D100"), new("D130", "총무팀", "D100"),
        new("D200", "영업본부", "D000"),
        new("D210", "국내영업1팀", "D200"), new("D220", "국내영업2팀", "D200"),
        new("D230", "해외영업팀", "D200"), new("D240", "영업관리팀", "D200"),
        new("D300", "기술연구소", "D000"),
        new("D310", "플랫폼개발팀", "D300"), new("D320", "AI연구팀", "D300"), new("D330", "품질보증팀", "D300"),
        new("D400", "생산물류본부", "D000"),
        new("D410", "생산관리팀", "D400"), new("D420", "물류센터", "D400"), new("D430", "구매팀", "D400"),
        new("D500", "마케팅본부", "D000"),
        new("D510", "브랜드마케팅팀", "D500"), new("D520", "디지털마케팅팀", "D500"),
    ];

    public static readonly string[] SalesDeptCodes = ["D210", "D220", "D230", "D240"];

    public static readonly CategoryDef[] Categories =
    [
        new("C01", "노트북/PC", "EA", 800_000, 3_500_000,
            ["비즈니스 노트북 14형", "울트라북 13형", "게이밍 노트북 16형", "미니 PC", "워크스테이션", "올인원 PC", "2in1 태블릿 PC", "크리에이터 노트북 15형", "사무용 데스크톱", "산업용 PC"]),
        new("C02", "모니터", "EA", 150_000, 1_200_000,
            ["24형 FHD 모니터", "27형 QHD 모니터", "32형 4K 모니터", "34형 울트라와이드 모니터", "휴대용 모니터 15.6형", "게이밍 모니터 165Hz", "터치 모니터 22형", "전문가용 컬러 모니터 27형"]),
        new("C03", "PC 주변기기", "EA", 15_000, 250_000,
            ["무선 키보드", "기계식 키보드", "무선 마우스", "버티컬 마우스", "USB-C 도킹 스테이션", "FHD 웹캠", "노이즈캔슬링 헤드셋", "PC 스피커", "마우스패드 XL", "화상회의 스피커폰"]),
        new("C04", "네트워크", "EA", 30_000, 2_500_000,
            ["기가비트 스위치 24포트", "Wi-Fi 6E 공유기", "PoE 스위치 8포트", "엔터프라이즈 무선 AP", "방화벽 어플라이언스", "광 트랜시버 SFP+", "L3 코어 스위치", "VPN 게이트웨이"]),
        new("C05", "저장장치", "EA", 20_000, 900_000,
            ["NVMe SSD 1TB", "NVMe SSD 2TB", "SATA SSD 512GB", "외장 HDD 4TB", "NAS 4베이", "USB 메모리 128GB", "엔터프라이즈 HDD 12TB", "포터블 SSD 1TB"]),
        new("C06", "서버/인프라", "EA", 2_000_000, 15_000_000,
            ["1U 랙서버", "2U 랙서버", "타워 서버", "GPU 서버", "서버 메모리 64GB", "UPS 3kVA", "랙 캐비닛 42U", "KVM 스위치 8포트"]),
        new("C07", "소프트웨어", "LIC", 50_000, 1_500_000,
            ["오피스 비즈니스 라이선스", "엔드포인트 백신 1년", "Windows 11 Pro", "SQL Server Standard 코어", "그룹웨어 사용자 라이선스", "ERP 사용자 라이선스", "디자인툴 연간 구독", "원격지원 솔루션"]),
        new("C08", "사무용품/가구", "EA", 5_000, 600_000,
            ["A4 복사용지 2500매", "레이저 토너 검정", "잉크 카트리지 세트", "사무용 메쉬 의자", "모션 데스크", "3단 서류 캐비닛", "이동식 화이트보드", "라벨 프린터"]),
        new("C09", "프린터/복합기", "EA", 100_000, 3_000_000,
            ["흑백 레이저 프린터", "컬러 레이저 복합기", "잉크젯 복합기", "대형 플로터", "고속 문서 스캐너", "영수증 프린터", "바코드 프린터", "3D 프린터"]),
        new("C10", "모바일", "EA", 20_000, 1_500_000,
            ["업무용 스마트폰", "태블릿 11형", "러기드 태블릿", "스마트워치", "무선 이어버드", "보조배터리 20000mAh", "GaN 고속 충전기 65W", "모바일 POS 단말기"]),
        new("C11", "보안장비", "EA", 30_000, 1_200_000,
            ["CCTV 돔 카메라", "NVR 16채널", "출입통제 단말기", "지문인식 리더기", "영상 도어폰", "보안 USB 64GB", "문서 세단기", "디지털 금고"]),
        new("C12", "케이블/소모품", "PACK", 2_000, 30_000,
            ["HDMI 2.1 케이블 2m", "USB-C 케이블 1m", "멀티탭 6구", "벨크로 케이블 타이", "랜 케이블 CAT6 5m", "변환 젠더 세트", "RJ45 커넥터 100개입", "PC 청소 키트"]),
    ];

    public static readonly string[] ProductVariants = ["스탠다드", "프로"];

    public static readonly string[] Manufacturers =
        ["삼성전자", "LG전자", "델테크놀로지스", "HP코리아", "레노버", "에이수스", "로지텍", "시놀로지", "씨게이트", "시스코", "브라더", "캐논", "엡손", "한화비전", "마이크로소프트", "비젯코어"];

    public static readonly string[] Origins = ["대한민국", "중국", "베트남", "대만", "미국", "일본", "말레이시아"];
    public static readonly string[] Colors = ["블랙", "화이트", "실버", "그레이", "네이비"];
    public static readonly string[] Tags = ["신제품", "베스트", "친환경", "조달등록", "재고한정", "프로모션", "B2B전용", "무상AS"];

    public static readonly string[] Surnames =
        ["김", "김", "김", "이", "이", "이", "박", "박", "최", "정", "강", "조", "윤", "장", "임", "한", "오", "서", "신", "권", "황", "안", "송", "류", "홍"];
    public static readonly string[] GivenFirst =
        ["민", "서", "지", "수", "현", "준", "도", "하", "예", "윤", "재", "승", "유", "은", "태", "성", "영", "정", "동", "혜", "다", "시"];
    public static readonly string[] GivenSecond =
        ["준", "우", "윤", "호", "진", "아", "연", "빈", "원", "희", "민", "훈", "석", "경", "나", "혁", "영", "은", "주", "환", "율", "린"];

    public static readonly string[] CompanyPrefixes =
        ["한빛", "대한", "미래", "새솔", "누리", "하늘", "바다", "푸른", "동방", "서해", "우리", "나라", "가온", "온누리", "다온",
         "라온", "해솔", "별빛", "청운", "백두", "한결", "세움", "이음", "모아", "도담", "신성", "태평양", "금강", "아라", "그린"];
    public static readonly string[] CompanySuffixes =
        ["정보통신", "테크", "시스템즈", "솔루션", "산업", "물산", "전자", "네트웍스", "에듀", "메디칼", "건설", "로지스", "푸드", "바이오", "디자인", "엔지니어링"];

    public static readonly string[] PublicInstitutions =
        ["한국전력공사", "한국도로공사", "국민건강보험공단", "한국수자원공사", "서울교통공사", "한국철도공사",
         "한국토지주택공사", "인천국제공항공사", "한국가스공사", "국립중앙도서관", "한국지능정보사회진흥원", "한국인터넷진흥원"];
    public static readonly string[] OverseasCompanies =
        ["Global Tech Inc.", "Pacific Trading Co.", "Sakura Systems Ltd.", "Saigon Digital JSC",
         "Euro Components GmbH", "Lion City Pte. Ltd.", "Maple Networks Corp.", "Andes Logistics S.A."];

    public static readonly string[] Roads = ["중앙로", "번영로", "산업로", "테크노로", "디지털로", "월드컵로", "시청로", "벤처로", "첨단로", "가산로"];
    public static readonly string[] ContactPositions = ["주임", "대리", "과장", "차장", "팀장", "부장", "실장"];
}
