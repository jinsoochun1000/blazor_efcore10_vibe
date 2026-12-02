## UI 디자인 규칙 (MudBlazor)

### 1. 기본 원칙
- UI 컴포넌트는 MudBlazor만 사용한다. Bootstrap 클래스(btn, card, row/col 등)와 순수 HTML 폼 요소(input, select, button, table)는 사용하지 않는다.
- 인라인 style은 금지하고, MudBlazor의 Class/Style 유틸리티(Pa-4, Mb-2, d-flex 등)나 공용 CSS 파일(app.css)을 사용한다.
- 화면 문구는 한국어로 작성한다. 라벨, 버튼, 오류 메시지를 모두 포함한다.
- 새로운 NuGet UI 라이브러리는 추가하지 않는다.

### 2. 초기 설정
- Program.cs에서 builder.Services.AddMudServices()를 등록한다.
- App.razor에는 MudBlazor CSS/JS와 폰트를 등록한다.
  - _content/MudBlazor/MudBlazor.min.css
  - _content/MudBlazor/MudBlazor.min.js
- MainLayout.razor에는 MudThemeProvider, MudPopoverProvider, MudDialogProvider, MudSnackbarProvider를 반드시 둔다.
- MudBlazor는 상호작용이 필요하므로 렌더 모드(InteractiveServer 등)를 명시한다. 페이지 단위 또는 전역 중 하나로 통일하고, 그 기준을 Rules.md에 기록한다.
- NuGet 버전은 .NET 10 지원 여부를 확인한 뒤 호환되는 최신 안정 버전을 사용한다.

### 3. 레이아웃
- MudLayout + MudAppBar + MudDrawer + MudMainContent + MudAppBar Bottom="true" 구조를 사용한다.
- **MUST** 하단 고정 AppBar 사용 시 `MudMainContent`에 `Class="pb-12"`를 줘서 본문이 가려지지 않게 한다.
- **SHOULD** Drawer와 겹침이 생기면 CSS로 보정하고, MudBlazor 버전을 확인한다.
- 본문은 MudContainer MaxWidth="MaxWidth.Large"로 감싼다.
- 로그인 화면은 별도의 EmptyLayout을 사용하고, 화면 중앙에 MudPaper/MudCard 하나만 배치한다.
- 반응형은 MudGrid / MudItem (xs, sm, md)로 처리한다. 고정 px 너비는 쓰지 않는다.

### 4. 테마
- 색상, 폰트, 모서리 반경은 MudTheme 한 곳(Themes/AppTheme.cs)에서만 정의한다.
- 컴포넌트에 색상 코드(#xxxxxx)를 직접 쓰지 않고 Color.Primary, Color.Secondary 같은 enum을 사용한다.
- 다크모드는 MudThemeProvider의 IsDarkMode로 처리하고, 토글 버튼은 AppBar에 둔다.


#### 4.1 폰트 / 타이포그래피

##### 4.1.1 폰트 선택

- **MUST** 본문 폰트는 **Pretendard**를 기본으로 한다. (대체: Noto Sans KR → Malgun Gothic → sans-serif)
- **MUST NOT** Roboto(MudBlazor 기본값)를 한글 본문에 그대로 쓰지 않는다. 한글 글리프가 없어 OS 기본 폰트로 대체되며 선명도가 들쭉날쭉해진다.
- **SHOULD** 폐쇄망이거나 로딩 안정성이 중요하면 CDN 대신 `wwwroot/fonts`에 직접 호스팅한다.

폰트 로드 (`App.razor` 또는 `index.html`의 `<head>`):

```html
<link rel="stylesheet" as="style" crossorigin
      href="https://cdn.jsdelivr.net/gh/orioncactus/pretendard@v1.3.9/dist/web/variable/pretendardvariable-dynamic-subset.min.css" />
```

##### 4.1.2 타이포그래피 수치 기준

| 항목 | 값 | 비고 |
|---|---|---|
| 본문 크기 (Body1) | `1rem` (16px) 이상 | 14px 이하 금지 |
| 보조 본문 (Body2) | `0.9375rem` (15px) | |
| 본문 굵기 | `400` 이상 | 300 이하 금지 (한글은 뭉개져 흐려 보임) |
| 줄 간격 | `1.6` ~ `1.7` | |
| 자간 | `-0.01em` | 제목은 `-0.02em` |
| 제목 굵기 | H1~H2 `700`, H3~H6 `600` | |
| 버튼 | 굵기 `500`, `TextTransform = "none"` | |

##### 4.1.3 테마 정의

타이포그래피와 텍스트 색은 **MudTheme에서만** 정의한다. 컴포넌트에서 개별 `Style`로 폰트를 지정하지 않는다.

```razor
<MudThemeProvider Theme="_theme" />

@code {
    private readonly MudTheme _theme = new()
    {
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[] { "Pretendard Variable", "Pretendard", "Noto Sans KR", "Malgun Gothic", "sans-serif" },
                FontSize = "1rem",
                FontWeight = "400",
                LineHeight = "1.6",
                LetterSpacing = "-0.01em"
            },
            Body1 = new Body1Typography
            {
                FontSize = "1rem", FontWeight = "400", LineHeight = "1.7", LetterSpacing = "-0.01em"
            },
            Body2 = new Body2Typography
            {
                FontSize = "0.9375rem", FontWeight = "400", LineHeight = "1.6", LetterSpacing = "-0.01em"
            },
            H1 = new H1Typography { FontWeight = "700", LetterSpacing = "-0.02em" },
            H2 = new H2Typography { FontWeight = "700", LetterSpacing = "-0.02em" },
            H3 = new H3Typography { FontWeight = "600" },
            H4 = new H4Typography { FontWeight = "600" },
            H5 = new H5Typography { FontWeight = "600" },
            H6 = new H6Typography { FontWeight = "600" },
            Button = new ButtonTypography { FontWeight = "500", TextTransform = "none" }
        },
        PaletteLight = new PaletteLight
        {
            TextPrimary = "#1A1A1A",
            TextSecondary = "#4A4A4A"
        },
        PaletteDark = new PaletteDark
        {
            TextPrimary = "#EDEDED"
        }
    };
}
```

> 클래스 이름은 MudBlazor 버전에 따라 다를 수 있다. 컴파일 오류가 나면 사용 중인 버전의 API에 맞춰 수정한다.

##### 4.1.4 텍스트 색 (선명도)

- **MUST** 라이트 모드 `TextPrimary`는 `#1A1A1A` ~ `#222` 범위의 **불투명한 진한 색**을 쓴다. MudBlazor 기본값(`rgba(0,0,0,0.87)` 계열)은 흐릿해 보인다.
- **MUST** 다크 모드 `TextPrimary`는 `#EDEDED` 정도로 한다. 순백(`#FFF`)은 번져 보인다.
- **SHOULD** 본문 대비비는 WCAG AA(4.5:1) 이상을 유지한다.

##### 4.1.5 전역 CSS

`wwwroot/css/app.css`에 다음을 포함한다.

```css
html, body {
    -webkit-font-smoothing: antialiased;
    -moz-osx-font-smoothing: grayscale;
    text-rendering: optimizeLegibility;
}
```

> `-webkit-font-smoothing`은 macOS에서만 효과가 있다. Windows 선명도는 굵기·크기·색 대비로 확보한다.

##### 4.1.6 특정 영역 예외

긴 글(공지, 아티클 등)처럼 본문 규칙을 따로 줘야 하면 **공용 CSS 클래스**로 정의해 재사용한다.

```css
.article-body {
    font-size: 1.0625rem;   /* 17px */
    line-height: 1.8;
    color: #1A1A1A;
}
```

```razor
<MudText Typo="Typo.body1" Class="article-body">...</MudText>
```

---

### 5. 화면 패턴 (게시판 KMS)
- 목록: MudDataGrid 사용, 서버 측 페이징·정렬·검색은 ServerData로 처리한다. 전체 조회 후 클라이언트 페이징은 금지한다.
- 검색: 목록 상단에 MudTextField(Adornment 검색 아이콘) + 공통코드 MudSelect 조합으로 둔다.
- 등록/수정: MudForm + MudTextField/MudSelect, 검증은 Validation 또는 FluentValidation 중 하나로 통일한다. 저장 버튼은 form.IsValid일 때만 활성화한다.
- 상세: MudCard 또는 MudPaper에 제목/작성자/등록일/본문을 구성한다.
- 삭제/확인: IDialogService.ShowMessageBox로 확인 후 처리한다.
- 알림: 저장/삭제/오류 결과는 ISnackbar(Severity 구분)로 표시한다. alert() 같은 JS 호출은 금지한다.
- 공통코드 드롭다운: 공통코드 서비스에서 가져온 목록을 MudSelect<T>에 바인딩하고, 하드코딩된 항목은 쓰지 않는다.
- 로딩: 비동기 처리 중에는 MudProgressLinear 또는 버튼의 Disabled 상태를 적용한다.

### 6. 코드 구조 규칙
- 페이지 로직은 코드비하인드(.razor.cs)에 두고, .razor에는 마크업만 둔다.
- Web 계층의 컴포넌트는 Application 계층의 서비스(인터페이스)만 호출한다. DbContext, 엔터티를 직접 사용하지 않고 DTO/ViewModel을 사용한다.
- 반복되는 UI(검색바, 확인 다이얼로그, 공통코드 Select)는 Components/ 폴더에 재사용 컴포넌트로 분리한다.
- 폴더 구조: Pages/ , Layout/ , Components/ , Dialogs/ , Themes/

### 7. 접근성/품질
- 모든 입력 필드에는 Label을 지정하고, 필수 항목은 Required + RequiredError를 지정한다.
- 아이콘 버튼에는 Tooltip 또는 aria-label을 지정한다.
- 아이콘은 Icons.Material.Filled.* 만 사용한다.