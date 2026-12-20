# ASPNET-DK24TTK8-PhamThanhTuan-WebsiteCafeShop
CafeShop là website bán cà phê và đồ uống giải khát, xây dựng bằng ASP.NET Core MVC (.NET 10), EF Core và SQL Server. Hỗ trợ tìm kiếm sản phẩm, giỏ hàng, đặt hàng COD và quản trị cửa hàng.

## Thông tin thí sinh

| Thông tin | Nội dung |
|---|---|
| Họ và tên | Phạm Thanh Tuấn |
| Mã số sinh viên | 170124871 |
| Lớp | DK24TTK8 |
| Trường | Trường Kỹ thuật và Công nghệ, Đại học Trà Vinh |
| Học phần | Chuyên đề ASP.NET |
| Giảng viên hướng dẫn | TS. Nguyễn Nhứt Lam |

## Cấu trúc của dự án

```text
.
├── README.md
└── src/
    ├── CafeShop.slnx
    └── CafeShop/
        ├── CafeShop.csproj
        ├── Program.cs
        ├── appsettings.json
        ├── Controllers/       Bộ điều khiển cửa hàng và quản trị
        ├── Data/              Kết nối và khởi tạo cơ sở dữ liệu
        │   └── AnhMau/        Ảnh sản phẩm mẫu
        ├── Helpers/           Các hàm hỗ trợ
        ├── Migrations/        Các thay đổi cấu trúc cơ sở dữ liệu
        ├── Models/            Các thực thể dữ liệu
        ├── Properties/        Cấu hình khởi chạy
        ├── Services/          Xử lý giỏ hàng và lưu trữ ảnh
        ├── ViewModels/        Dữ liệu cho biểu mẫu và trang hiển thị
        ├── Views/             Giao diện Razor
        └── wwwroot/           CSS, JavaScript và hình ảnh
```

Sơ đồ chỉ liệt kê các tệp và thư mục cần chú ý. Giữ nguyên toàn bộ thư mục `CafeShop` bên cạnh `CafeShop.slnx`. Có thể đổi tên thư mục cha hoặc đặt dự án ở ổ đĩa khác. Nếu đã mở thư mục chứa `CafeShop.slnx`, hãy chạy các lệnh ngay tại đó.

## Chuẩn bị

- Cài **.NET 10 SDK**. Chạy `dotnet --list-sdks` để kiểm tra có phiên bản `10.0.x`.
- Trên Windows, cách đơn giản nhất là cài **SQL Server Express LocalDB**. Chạy `sqllocaldb info` để kiểm tra. Cấu hình mặc định dùng phiên bản LocalDB mang tên `MSSQLLocalDB`, xác thực bằng tài khoản Windows và cơ sở dữ liệu `CafeShop`.
- Nếu dùng SQL Server khác hoặc chạy trên macOS/Linux, cấu hình kết nối theo phần bên dưới **trước khi khởi động ứng dụng**.
- Giải nén vào thư mục có quyền ghi. Lần đầu khôi phục gói cần kết nối đến NuGet nếu máy chưa có sẵn các gói.

## Chạy bằng PowerShell

Mở PowerShell tại thư mục vừa giải nén hoặc ngay trong `src`. Đoạn lệnh sau tự tìm vị trí solution trong hai trường hợp này.

```powershell
if (Test-Path -LiteralPath './src/CafeShop.slnx') {
    Set-Location -LiteralPath './src'
}
if (-not (Test-Path -LiteralPath './CafeShop.slnx')) {
    throw 'Hãy mở PowerShell tại thư mục chứa CafeShop.slnx hoặc thư mục cha của src.'
}

dotnet restore ./CafeShop.slnx
if ($LASTEXITCODE -ne 0) { throw 'Không khôi phục được các gói NuGet.' }
dotnet build ./CafeShop.slnx --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Biên dịch không thành công.' }

$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ASPNETCORE_URLS = "http://$([System.Net.IPAddress]::Loopback):0"
dotnet run --project ./CafeShop/CafeShop.csproj --no-build --no-launch-profile
```

**Mở địa chỉ hiện sau dòng `Now listening on:` trong cửa sổ lệnh.** Cổng `0` để hệ điều hành chọn cổng trống trên máy đang chạy. Địa chỉ có thể thay đổi mỗi lần khởi động. Giữ cửa sổ lệnh mở khi sử dụng và nhấn `Ctrl+C` để dừng.

Ứng dụng tự áp dụng các migration và khởi tạo dữ liệu mẫu khi chạy. Với cơ sở dữ liệu mới, tài khoản SQL Server cần quyền tạo cơ sở dữ liệu và các bảng. Ảnh mẫu được sao chép từ `CafeShop/Data/AnhMau` sang `CafeShop/wwwroot/uploads/sanpham`. Không cần nhập tệp SQL hoặc chạy lệnh migration thủ công.

## Tài khoản dùng thử

Mở **Đăng nhập** trên trang chủ. Sau khi đăng nhập bằng tài khoản quản trị, ứng dụng chuyển đến trang tổng quan.

| Vai trò | Email | Mật khẩu ban đầu |
|---|---|---|
| Quản trị viên | `admin@cafe.vn` | `Admin@123` |
| Khách hàng | `khach@cafe.vn` | `Khach@123` |

Ứng dụng chỉ tạo hai tài khoản mẫu khi bảng người dùng trống. Nếu đã đổi mật khẩu, hãy dùng mật khẩu đã đặt. Các tài khoản này chỉ dành cho chạy thử trên máy cá nhân. Hãy đổi mật khẩu và bảo vệ tài khoản mẫu trước khi cho người khác truy cập.

## Dùng SQL Server khác hoặc tách dữ liệu chạy thử

Ứng dụng đọc khóa `ConnectionStrings:MacDinh` trong `CafeShop/appsettings.json`. Có thể ghi đè bằng biến môi trường `ConnectionStrings__MacDinh` trong cùng cửa sổ lệnh. Dùng cơ sở dữ liệu riêng cho CafeShop vì ứng dụng sẽ tự cập nhật cấu trúc khi khởi động.

**Windows, xác thực bằng tài khoản Windows.** Chạy đoạn sau trước phần khởi động. Nhập tên máy chủ hoặc tên phiên bản SQL Server đang dùng. Với LocalDB, nhập `(localdb)\MSSQLLocalDB`. Chọn một tên cơ sở dữ liệu mới nếu máy đã có dữ liệu trùng tên.

```powershell
$server = Read-Host 'Máy chủ SQL Server'
$database = Read-Host 'Tên cơ sở dữ liệu dành cho CafeShop'
$env:ConnectionStrings__MacDinh = "Server=$server;Database=$database;Trusted_Connection=True;TrustServerCertificate=True"
```

Thiết lập trên dành cho môi trường phát triển cục bộ. Giữ cùng tên cơ sở dữ liệu để dùng lại dữ liệu ở lần sau. Để quay về cấu hình mặc định, mở cửa sổ PowerShell mới hoặc chạy `Remove-Item Env:ConnectionStrings__MacDinh -ErrorAction SilentlyContinue`.

**macOS/Linux hoặc SQL Server dùng tài khoản riêng.** Cần có máy chủ SQL Server truy cập được từ máy chạy ứng dụng. Dùng chuỗi kết nối do người quản trị máy chủ cung cấp, gồm tên máy chủ, cơ sở dữ liệu và thông tin xác thực. Không lưu mật khẩu thật vào kho mã nguồn.

Trong Bash, mở thư mục chứa `CafeShop.slnx`, rồi chạy các lệnh sau. Khi có lời nhắc, dán chuỗi kết nối và nhấn Enter.

```bash
read -rs -p 'Chuỗi kết nối SQL Server: ' ConnectionStrings__MacDinh
echo
export ConnectionStrings__MacDinh
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS="http://127.0.0.1:0"
dotnet restore ./CafeShop.slnx &&
dotnet build ./CafeShop.slnx --no-restore &&
dotnet run --project ./CafeShop/CafeShop.csproj --no-build --no-launch-profile
```

## Xử lý lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| Không tìm thấy solution hoặc project | Kiểm tra thư mục hiện tại có `CafeShop.slnx` và đường dẫn tương đối `CafeShop/CafeShop.csproj`. |
| Không tìm thấy LocalDB | Cài SQL Server Express LocalDB trên Windows hoặc cấu hình máy chủ SQL Server khác. |
| SQL Server báo tệp `.mdf` đã tồn tại | Chọn tên cơ sở dữ liệu khác bằng biến môi trường ở trên. Giữ nguyên tệp dữ liệu cũ. |
| Không tạo được bảng hoặc không đăng nhập được SQL Server | Kiểm tra dịch vụ SQL Server, chuỗi kết nối và quyền của tài khoản trên cơ sở dữ liệu đã chọn. |
| Không thấy ảnh sản phẩm | Kiểm tra các tệp WebP trong `Data/AnhMau` và quyền ghi vào `wwwroot/uploads/sanpham` của dự án. |
| Trình duyệt mở địa chỉ cũ | Dùng địa chỉ ứng dụng vừa in trong cửa sổ lệnh. Nếu chuyển giữa nhiều bản chạy, mở cửa sổ riêng tư để tránh dùng lại phiên cũ. |
