# Phân tích vi phạm SOLID trong `ClubManager.cs` (Bài tập Chương 2)

Tài liệu này hoàn thành **Nhiệm vụ 1**: chỉ ra các vi phạm nguyên lý SOLID trong lớp `ClubManager` (God class của dự án `starter`), nêu rõ **dòng nào**, **nguyên lý nào**, **hậu quả gì** và **cách refactor**.

---

## 1. Vi phạm Single Responsibility Principle (SRP)

- **Vị trí:**
  - `CreateClub` (dòng 35–64): cùng lúc làm 4 việc: kiểm tra dữ liệu (`name`), tạo và lưu `Club` vào `_clubs`, ghi log ra file (`File.AppendAllText`), và gửi thông báo ra `Console`.
  - `AddMemberToClub` (dòng 67–84): vừa kiểm tra sĩ số, lưu `Member`, ghi log, vừa gửi email và Slack.
  - `CreateEvent` (dòng 88–99): vừa tạo sự kiện, ghi log, vừa lặp qua danh sách thành viên để gửi email thông báo.
  - `PrintClubReport` (dòng 103–113): vừa tổng hợp số liệu thống kê, vừa định dạng in ra màn hình, vừa ghi log.
- **Hậu quả:** Một class có quá nhiều lý do để thay đổi (đổi quy tắc validate, đổi nơi lưu trữ, đổi định dạng log, hoặc đổi kênh thông báo đều phải sửa cùng một file `ClubManager.cs`), dễ gây lỗi dây chuyền khi bảo trì.
- **Cách refactor:**
  - Quy tắc kiểm tra dữ liệu đưa về Domain (`Club.Create`, `Club.HasRoom`, `Event.Register`, `Event.CheckIn`).
  - Tách nghiệp vụ thành các service riêng: `ClubService`, `EventService`, `ReportService`.
  - Tách ghi log thành `IAppLogger` (`ConsoleLogger`, `FileLogger`) và thông báo thành `INotificationService`.

---

## 2. Vi phạm Open/Closed Principle (OCP)

- **Vị trí:**
  - `CreateClub` (dòng 52–63): dùng chuỗi `if (presidentEmail.Contains("@gmail.com")) ... else if (...) ... else ...` để chọn cách gửi thông báo.
  - `AddMemberToClub` (dòng 82–83): gọi cứng `Console.WriteLine` cho Email và Slack.
  - `CreateEvent` (dòng 96–97): gắn cứng việc gửi email ngay trong hàm tạo sự kiện.
  - `PrintClubReport` (dòng 105–108): gắn cứng định dạng in ra `Console`.
- **Hậu quả:** Mỗi khi cần thêm kênh thông báo mới (SMS, Push) hoặc định dạng báo cáo mới (CSV, JSON), hoặc thêm hành động mới khi tạo sự kiện, lập trình viên buộc phải mở code cũ của `ClubManager` ra sửa, vi phạm nguyên tắc "mở để mở rộng, đóng để sửa đổi".
- **Cách refactor:**
  - Dùng **Factory Pattern** (`INotificationServiceFactory`, `NotificationServiceFactory`) + `INotificationService` (`EmailNotificationService`, `SmsNotificationService`, `SlackNotificationService`).
  - Dùng **Strategy Pattern** (`IReportStrategy` với `ConsoleReportStrategy`, `CsvReportStrategy`) cho `ReportService`.
  - Dùng **Observer Pattern** (`IEventObserver` với `LogNotifier`, `EmailNotifier`) để `EventService` thông báo cho nhiều bên mà không cần sửa code khi thêm người nghe mới.

---

## 3. Vi phạm Dependency Inversion Principle (DIP)

- **Vị trí:**
  - Dòng 30–31: `ClubManager` tự khởi tạo `new List<Club>()` và `new List<Member>()` trực tiếp bên trong class.
  - Dòng 48, 79, 94, 111: gọi thẳng `File.AppendAllText(_logFilePath, ...)` — phụ thuộc trực tiếp vào hệ thống file vật lý.
  - Dòng 54, 58, 62, 82, 83, 97, 108: gọi thẳng `Console.WriteLine(...)`.
- **Hậu quả:** Class nghiệp vụ cấp cao bị dính chặt vào chi tiết hạ tầng cấp thấp (`File`, `Console`, `List`). Không thể viết unit test độc lập nếu không tạo file thật trên ổ cứng hoặc đọc từ `Console`, và rất khó chuyển sang lưu trữ database (EF Core) sau này.
- **Cách refactor:**
  - Mọi service chỉ phụ thuộc vào abstraction (`IClubRepository`, `IMemberRepository`, `IEventRepository`, `IAppLogger`, `INotificationService`) và nhận qua constructor (**Constructor Injection**).
  - Chỉ duy nhất `Program.cs` (Composition Root) là nơi dùng `new` để ráp các class cụ thể.

---

## 4. Vi phạm Interface Segregation Principle (ISP) & Liskov Substitution Principle (LSP)

- **Vị trí:**
  - `ClubManager` (dòng 28–117) gom toàn bộ thao tác quản lý CLB, thành viên, sự kiện, báo cáo và truy xuất dữ liệu (`GetAllClubs`) vào một khối duy nhất.
- **Hậu quả:** Nếu một thành phần chỉ cần đọc danh sách CLB hoặc chỉ cần thống kê báo cáo thì vẫn phải phụ thuộc vào cả `ClubManager` cồng kềnh, hoặc nếu tách thành một interface lớn (`IClubManager`) thì các lớp cài đặt (như máy check-in hoặc kho chỉ đọc) sẽ bị ép cài đặt những method không dùng tới (dễ dẫn tới `NotImplementedException`, vi phạm LSP).
- **Cách refactor:**
  - Chia nhỏ các interface theo đúng nhu cầu sử dụng:
    - Repository: `IClubRepository`, `IMemberRepository`, `IEventRepository`.
    - Service: `IClubService`, `IEventService`, `IReportService`.
  - Áp dụng **Decorator Pattern** (`LoggingClubRepository` bọc `IClubRepository`) để thêm hành vi ghi log truy cập kho dữ liệu mà không sửa `InMemoryClubRepository`.
