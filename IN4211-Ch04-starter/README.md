# Ch04 — EF Core, PostgreSQL và Full API: EduHub Database (starter)

Bài tập Ch04, đánh giá theo HĐ1.3 (Bài tập chương). Đọc đề bài đầy đủ ở `../de-bai.html` và rubric ở `../rubric.html`.
CLO liên quan: CLO1, CLO2, CLO4 (và CLO5, CLO7 qua quy trình Pull Request và tự nghiên cứu).

Starter đã build được. Mọi chỗ cần bạn viết đều có `// TODO [Nhiệm vụ n]` khớp với đề bài.

## Chạy

```bash
docker compose up -d                       # PostgreSQL 16 (DB_PORT=5433 nếu cổng 5432 đã bị chiếm)
dotnet build
dotnet test                                # test mẫu của Domain chạy ngay; các test Skip là việc của bạn
dotnet ef migrations add Init --project EduHub.Infrastructure --startup-project EduHub.API
dotnet run --project EduHub.API --urls http://localhost:5000     # Swagger: http://localhost:5000/swagger
```

Cài công cụ nếu chưa có: `dotnet tool install --global dotnet-ef`.

## Danh sách TODO theo nhiệm vụ

| Nhiệm vụ | Việc cần làm | Nơi làm |
|---|---|---|
| 1. EF Core, PostgreSQL, migration, seeding (20đ) | `OnModelCreating`, `SeedAsync`, `AddDbContext`, tự động migrate khi khởi động, migration `Init` | `EduHubDbContext.cs`, `Program.cs` |
| 2. Repository và Unit of Work (15đ) | `EfUnitOfWork`, các hàm truy vấn của repository, DI | `Repositories/*.cs` |
| 3. CRUD, DTO, validation, phân trang (25đ) | `SearchAsync` (filter, order, skip/take), `EventService`, `ClubService`, `GetEventsQueryHandler`, validation trong `Requests.cs` | `EduHub.Application`, `Requests.cs` |
| 4. Registration API (15đ) | đăng ký, hủy, danh sách đăng ký, các test Moq | `RegisterForEventCommand.cs`, `RegistrationQueries.cs`, `EfRegistrationRepository.cs`, `EduHub.Tests` |
| 5. Dapper cho báo cáo (10đ) | câu SQL và `QueryAsync` | `DapperEventReportQuery.cs` |
| 6. ProblemDetails và Serilog (15đ) | `GlobalExceptionHandler`, `AddProblemDetails`, cấu hình Serilog, log có cấu trúc | `GlobalExceptionHandler.cs`, `Program.cs`, `appsettings.json` |

## Ghi chú thiết kế cần bạn trả lời trong README của repo nộp bài

1. **Vì sao dự án này có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?**
   - Không tạo `IMemberRepository` vì trong phạm vi bài toán hiện tại, `Member` không có các use case CRUD độc lập mà chỉ được kiểm tra tồn tại và join thông tin khi xử lý đăng ký sự kiện (qua `IRegistrationRepository`). Tạo thêm interface không có nhu cầu sử dụng sẽ vi phạm nguyên tắc YAGNI và làm phình tầng Domain/Infrastructure một cách không cần thiết.
   - Không tạo generic `IRepository<T>` vì mỗi aggregate/entity có nhu cầu truy vấn đặc thù khác nhau (ví dụ: `IEventRepository` cần `SearchAsync` lọc theo `clubId` và từ khóa, `IRegistrationRepository` cần `CountActiveByEventIdAsync`, `GetByEventAsync`), trong khi một số entity không cần các thao tác thêm/xóa chung. Dùng repository chuyên biệt giúp giữ interface gọn, rõ nghĩa theo từng aggregate (Interface Segregation Principle) và tránh rò rỉ `IQueryable` ra tầng Application.

2. **`IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work? Nêu một lý do giữ và một lý do bỏ.**
   - **Lý do giữ:** `IUnitOfWork` đóng vai trò lớp trừu tượng giúp tầng `Application` không phụ thuộc trực tiếp vào Entity Framework Core (`DbContext`), giữ đúng nguyên tắc Dependency Inversion của Clean Architecture và giúp dễ dàng mock `IUnitOfWork` trong unit test (ví dụ kiểm tra `SaveChangesAsync` chỉ được gọi đúng 1 lần hoặc không được gọi khi có lỗi).
   - **Lý do bỏ:** Bản thân `DbContext` của EF Core đã cài đặt sẵn mẫu Unit of Work (theo dõi thay đổi và commit giao dịch qua `SaveChangesAsync`), nên việc bọc thêm `IUnitOfWork` tạo ra một lớp trung gian mỏng (boilerplate) và có thể hạn chế việc tận dụng các tính năng đặc thù của EF Core nếu không thực sự có nhu cầu thay đổi ORM trong tương lai.

## Cách chạy

```bash
docker compose up -d
dotnet ef migrations add Init --project EduHub.Infrastructure --startup-project EduHub.API
dotnet ef database update --project EduHub.Infrastructure --startup-project EduHub.API
dotnet run --project EduHub.API --urls http://localhost:5000
```

## Quy trình nộp bài

Làm trên nhánh `feature/ch04-<mssv>`, mỗi tính năng một commit theo Conventional Commits (ví dụ `feat(db): add EF Core mappings and Init migration`), rồi mở Pull Request về `main`, mô tả đủ what, why, how to test.
