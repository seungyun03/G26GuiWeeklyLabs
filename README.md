# GUI 프로그래밍 주차별 실습

20230010 강승윤

`2026수업자료(notion)`의 각 주차 PDF를 기준으로 정리한 실행 가능한 Windows 실습입니다. 각 폴더는 독립 프로젝트이며, 공통 카드 모델·이미지·검증 코드는 Shared와 Assets에서 사용합니다.

| 주차 | 폴더 | 실습 내용 |
|---|---|---|
| 03 | [Week03-MFC](Week03-MFC) | CWinApp / CFrameWnd / CDocument / CView, 좌표 보관과 다시 그리기 |
| 05 | [Week05-MFC](Week05-MFC) | CArray, CArchive 저장·복원, Undo, 드래그, Memory DC |
| 06 | [Week06-WinForms](Week06-WinForms) | 카운터 이벤트, PictureBox, 중복 없는 카드 배분 |
| 07 | [Week07-SongList](Week07-SongList) | 곡 등록·검색·삭제, 평점 정렬, SQLite 저장 |
| 08 | [Week08-XamlCounter](Week08-XamlCounter) | XAML 레이아웃과 Click 이벤트 |
| 10 | [Week10-MvvmCounter](Week10-MvvmCounter) | Model/View/ViewModel, 생성된 Command, SOLID 의존성 분리 |
| 11 | [Week11-CardsAndControls](Week11-CardsAndControls) | 카드 ItemsControl 바인딩, 입력 컨트롤과 검증 |
| 12 | [Week12-MenuAndDialog](Week12-MenuAndDialog) | Menu/CommandParameter, RoutedCommand, 대화상자 반환값 |
| 14 | [Week14-DataManager](Week14-DataManager) | DataGrid, Repository 인터페이스, EF Core/SQL SQLite 구현 |

## 빌드와 실행

- Windows, .NET SDK 10
- MFC: Visual Studio 2026의 C++ 데스크톱 개발, MFC 구성 요소(v145)
- .NET 프로젝트는 폴더의 csproj를 열거나 아래처럼 실행합니다.

```powershell
dotnet run --project Week07-SongList/SongList.csproj
dotnet run --project Week14-DataManager/DataManager.csproj -- --sql
```

14주차 기본 실행은 EF Core, `--sql`은 매개변수 SQL 구현을 사용합니다. 두 구현은 동일한 SQLite 스키마를 사용합니다. 실행 데이터는 LocalApplicationData/G26GuiWeeklyLabs에 저장됩니다.

MFC는 각 폴더의 G26W03MFC/G26W03MFC.vcxproj를 열어 Release/x64로 빌드합니다. 3주차는 기존 본인 저장소의 74025c3, 5주차는 f6694e3 소스를 바탕으로 실행 검증을 추가했습니다.

## 자동 검증

```powershell
powershell -ExecutionPolicy Bypass -File ./Verify.ps1
```

창을 표시하지 않는 `--self-test` 경로에서 실제 이벤트 처리, XAML 바인딩, 카드 이미지 읽기, 파일 직렬화, DB 재접속 후 데이터 유지 등을 검사합니다. 실제 화면을 클릭한 수동 검증과는 구분됩니다. 검증 결과는 TestResults에 생성되며, 이번 실행 기록은 verification에 보관했습니다.

## 자료

각 주차 폴더 README에 참고 PDF와 실행 방법을 적었습니다. 수업 PDF 원문은 저장소에 포함하지 않았습니다. 카드 이미지 출처는 Assets/Cards/SOURCE.txt에 기록했습니다.
