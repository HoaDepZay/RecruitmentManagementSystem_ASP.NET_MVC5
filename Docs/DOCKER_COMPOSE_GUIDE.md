# Hướng dẫn Khởi chạy Hệ thống bằng Docker Compose

Tài liệu này hướng dẫn cách build, cấu hình biến môi trường và vận hành dự án **Recruitment Management System (NexusTalent)** thông qua `Dockerfile` và `docker-compose.yml`.

---

## 1. Yêu cầu môi trường

- **Docker Desktop** (Windows/macOS) hoặc **Docker Engine + Docker Compose v2+** (Linux).
- Kiểm tra nhanh:
  ```powershell
  docker --version
  docker compose version
  ```

---

## 2. Cấu hình Biến môi trường (`.env`)

1. Nếu chưa có file `.env` ở thư mục gốc dự án, sao chép từ file mẫu:
   ```powershell
   Copy-Item .env.example .env
   ```
2. Mở `.env` và điều chỉnh các thông số phù hợp:
   - **`RMS_WEB_PORT`**: Cổng truy cập web trên máy host (mặc định `8080` -> `http://localhost:8080`).
   - **`MSSQL_SA_PASSWORD`**: Mật khẩu tài khoản `sa` cho container `sqlserver` (phải đủ độ phức tạp của SQL Server: chữ hoa, chữ thường, số, ký tự đặc biệt).
   - **`ConnectionStrings__DefaultConnection`** *(tùy chọn)*: Chỉ bỏ comment nếu bạn muốn `rms-web` kết nối tới **SQL Server có sẵn bên ngoài** thay vì container `sqlserver`.
   - **`EvidenceMinio__*`**: Thông số kết nối MinIO (Endpoint, AccessKey, SecretKey, BucketName `recruitment-management-system`).

> **Lưu ý bảo mật:** File `.env` đã được khai báo trong `.gitignore` và `.dockerignore`, tuyệt đối không commit `.env` lên Git.

---

## 3. Các kịch bản Khởi chạy Docker Compose

### Kịch bản A — Khởi chạy chuẩn (`rms-web` + `sqlserver` container)
Phù hợp khi chạy trên máy mới chưa cài SQL Server, hoặc dùng MinIO đã cấu hình trong `.env`:
```powershell
docker compose up -d --build
```
- Truy cập Web: `http://localhost:8080` (hoặc cổng `RMS_WEB_PORT` trong `.env`).
- SQL Server container lắng nghe tại `localhost,1433` (dữ liệu lưu bền vững trong volume `mssql_data`).
- Khi khởi động lần đầu, `DbSeeder.Seed` sẽ tự động khởi tạo schema, dữ liệu danh mục, phân quyền PBAC, Trust & Safety và tài khoản mẫu.

### Kịch bản B — Khởi chạy Full-stack cục bộ (kèm `minio` container)
Sử dụng profile `local-storage` để bật thêm service `minio`:
```powershell
docker compose --profile local-storage up -d --build
```
- Truy cập Web: `http://localhost:8080`
- MinIO S3 API: `http://localhost:9000`
- MinIO Web Console: `http://localhost:9001`

*(Nếu dùng MinIO container cục bộ, nhớ cập nhật trong `.env`: `EvidenceMinio__Endpoint=minio:9000`, kèm `MINIO_ROOT_USER` / `MINIO_ROOT_PASSWORD` tương ứng.)*

### Kịch bản C — Chỉ build lại `rms-web` sau khi sửa code
Khi chỉ thay đổi mã nguồn C#/Razor và không cần khởi động lại DB:
```powershell
docker compose up -d --build rms-web
```

---

## 4. Các lệnh Quản trị & Kiểm tra Thường dùng

| Mục đích | Lệnh |
| :--- | :--- |
| Xem trạng thái các container | `docker compose ps` |
| Xem log trực tiếp của `rms-web` | `docker compose logs -f rms-web` |
| Xem log khởi tạo `sqlserver` | `docker compose logs -f sqlserver` |
| Dừng toàn bộ container (giữ nguyên DB/uploads) | `docker compose down` |
| Dừng và **xóa sạch volume DB** (reset từ đầu) | `docker compose down -v` |
| Khởi động lại nhanh `rms-web` | `docker compose restart rms-web` |

---

## 5. Xử lý sự cố thường gặp

1. **`rms-web` không khởi động được do `sqlserver` chưa sẵn sàng:**
   - `docker-compose.yml` đã gắn `healthcheck` cho `sqlserver`. Nếu máy yếu khởi động lần đầu chậm hơn 2 phút, kiểm tra bằng `docker compose logs sqlserver` và chạy lại `docker compose up -d rms-web`.
2. **Xung đột cổng `1433` hoặc `8080`:**
   - Nếu máy host đang cài sẵn SQL Server chiếm cổng `1433`, hãy dừng dịch vụ SQL Server trên host hoặc đổi mapping port ở `docker-compose.yml` (VD: `"14330:1433"`).
   - Nếu cổng `8080` đang bận, đổi `RMS_WEB_PORT=50993` trong `.env`.
3. **File upload (CV, logo, ảnh bằng chứng) sau khi xóa container:**
   - Thư mục `./RMS.Web/wwwroot/uploads` được mount trực tiếp vào `/app/wwwroot/uploads` nên dữ liệu vẫn được giữ lại trên máy host.
