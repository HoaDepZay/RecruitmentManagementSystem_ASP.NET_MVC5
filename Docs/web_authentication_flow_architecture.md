# Tài Liệu Đặc Tả Nghiệp Vụ Xác Thực (Authentication Flow Standard)

Tài liệu này mô tả chi tiết kiến trúc và luồng xử lý xác thực (Authentication & Session Management) chuẩn công nghiệp cho ứng dụng Web hiện đại (Single Page Application - React, Vue, Angular kết hợp RESTful API / GraphQL).

---

## 1. Nguyên Tắc Bảo Mật & Lưu Trữ Token

Để cân bằng giữa trải nghiệm mượt mà (không bắt đăng nhập lại liên tục) và tính bảo mật cao (giảm thiểu rủi ro XSS, CSRF, Token Theft):

| Loại Token | Thời gian sống (TTL) | Nơi lưu trữ (Storage) | Mục đích & Đặc tính |
| :--- | :--- | :--- | :--- |
| **Access Token** | 10 - 15 phút | **In-Memory** (State/Memory JS) | Xác thực các request thông thường. Không ghi vào `localStorage`/`sessionStorage` để triệt tiêu nguy cơ bị đánh cắp qua lỗ hổng XSS. |
| **Refresh Token** | 7 - 30 ngày | **HttpOnly, Secure Cookie** | Xin cấp lại Access Token mới. Thuộc tính `HttpOnly` ngăn JavaScript đọc cookie; `SameSite=Lax/Strict` giảm thiểu CSRF; `Secure` bắt buộc dùng HTTPS. |

---

## 2. Chi Tiết Các Luồng Nghiệp Vụ Chính

### 2.1. Luồng Đăng nhập (Sign In / Login)

```
[User/Browser]                [Frontend Client]                [Backend API Server]                [Database / Redis]
      │                               │                                 │                                   │
      ├─ 1. Nhập email/password ─────>│                                 │                                   │
      │                               ├─ 2. POST /api/v1/auth/login ───>│                                   │
      │                               │     (payload: email, password)  ├─ 3. Query user by email ─────────>│
      │                               │                                 │<─ 4. User data + Hashed pass ─────┤
      │                               │                                 ├─ 5. Verify password hash          │
      │                               │                                 ├─ 6. Gen AccessToken & RefreshToken│
      │                               │                                 ├─ 7. Lưu session / token hash ────>│
      │                               │<─ 8. Response (200 OK) ─────────┤                                   │
      │                               │   - Body: { accessToken, user } │                                   │
      │                               │   - Set-Cookie: refreshToken    │                                   │
      │                               │     (HttpOnly, Secure, SameSite)│                                   │
      │                               ├─ 9. Lưu AccessToken vào State   │                                   │
      │<─ 10. Chuyển hướng Dashboard ─┤                                 │                                   │
```

#### Các bước xử lý:
1. **Frontend:** Thu thập thông tin credentials và gửi request `POST /api/v1/auth/login`.
2. **Backend:**
   - **Rate Limiting:** Kiểm tra IP/Account có vượt quá số lần thử đăng nhập cho phép không (chống Brute-force).
   - **Validation & Hashing:** Tìm người dùng trong DB, so khớp mật khẩu bằng thuật toán an toàn (`Argon2id` hoặc `bcrypt`).
   - **Cấp phát Token:** Tạo cặp `AccessToken` (chứa claims: `userId`, `role`) và `RefreshToken` (UUID v4 ngẫu nhiên hoặc signed JWT có `jti`).
   - **Quản lý phiên:** Lưu hash của `RefreshToken` vào DB hoặc Redis kèm `deviceId`, `ipAddress`, `userAgent`.
3. **Phản hồi:** Trả `AccessToken` cùng thông tin cơ bản của User trong response body. Đính kèm `RefreshToken` vào header `Set-Cookie`.

---

### 2.2. Luồng Gọi API Đã Được Bảo Vệ (Authorized Request)

```
[Frontend Client]                               [Backend API / Gateway]
       │                                                   │
       ├─ 1. Gửi request kèm Header:                       │
       │     Authorization: Bearer <access_token> ────────>│
       │                                                   ├─ 2. Verify signature & Expiry
       │                                                   ├─ 3. Trích xuất claims (userId, role)
       │                                                   ├─ 4. Thực thi business logic
       │<─ 5. Trả kết quả (200 OK + payload) ──────────────┤
```

- Mọi API cần bảo vệ đều yêu cầu header `Authorization: Bearer <access_token>`.
- Backend xác thực chữ ký (Signature) bằng Public Key hoặc Secret Key mà không cần query Database (Stateless), giúp tối ưu hiệu năng.

---

### 2.3. Luồng Tự Động Làm Mới Token (Silent Refresh with Rotation)

Khi `AccessToken` hết hạn, API trả về mã lỗi `401 Unauthorized`. Frontend sử dụng cơ chế đánh chặn (Interceptor) để tự động xin token mới mà không gây gián đoạn phiên làm việc của người dùng.

```
[Frontend Client]                              [Backend API Server]                       [Database / Redis]
       │                                                │                                          │
       ├─ 1. Gửi request với AccessToken cũ ───────────>│                                          │
       │<─ 2. Phản hồi 401 Token Expired ──────────────┤                                          │
       │                                                │                                          │
       ├─ 3. Đưa các request đồng thời vào Hàng đợi     │                                          │
       ├─ 4. POST /api/v1/auth/refresh ────────────────>│                                          │
       │     (Trình duyệt tự đính kèm HttpOnly Cookie)  ├─ 5. Tra cứu Refresh Token ──────────────>│
       │                                                │    ├─ TÌNH HUỐNG 1: Token bị dùng lại    │
       │                                                │    │  => PHÁT HIỆN TẤN CÔNG (Stolen)     │
       │                                                │    │  => Thu hồi toàn bộ session của user│
       │                                                │    │                                     │
       │                                                │    └─ TÌNH HUỐNG 2: Token hợp lệ         │
       │                                                │       => Hủy token cũ, cấp cặp mới       │
       │                                                ├─ 6. Cập nhật Token mới vào DB/Redis ────>│
       │<─ 7. Trả AccessToken mới & Set-Cookie mới ─────┤                                          │
       │                                                │                                          │
       ├─ 8. Lưu AccessToken mới vào State              │                                          │
       ├─ 9. Thực thi lại request ban đầu & Queue ─────>│                                          │
       │<─ 10. Phản hồi 200 OK ─────────────────────────┤                                          │
```

#### Cơ chế Refresh Token Rotation & Reuse Detection (Chống chiếm đoạt token):
* Mỗi `RefreshToken` chỉ được sử dụng **một lần duy nhất**.
* Nếu kẻ tấn công đánh cắp được token và dùng nó trước người dùng hợp lệ, khi người dùng gửi token đó lên, Backend nhận thấy token này đã từng bị thu hồi trước đó.
* **Hành động phản ứng:** Backend coi toàn bộ phiên của User đang bị thỏa hiệp, lập tức xóa sạch tất cả Refresh Tokens của User đó trên DB/Redis, bắt buộc đăng nhập lại từ đầu.

---

### 2.4. Luồng Đăng Xuất (Sign Out / Logout)

```
[Frontend Client]                               [Backend API Server]                       [Database / Redis]
       │                                                   │                                          │
       ├─ 1. POST /api/v1/auth/logout ────────────────────>│                                          │
       │     (Gửi kèm Cookie RefreshToken)                 ├─ 2. Xóa/Blacklist RefreshToken ─────────>│
       │<─ 3. 200 OK + Set-Cookie (Max-Age=0) ─────────────┤                                          │
       │                                                   │                                          │
       ├─ 4. Xóa AccessToken và UserState trong Memory     │                                          │
       ├─ 5. Xóa local caches                              │                                          │
       ├─ 6. Điều hướng về màn hình Đăng nhập              │                                          │
```

---

## 3. Khởi Tạo Phiên Khi Tải Trang (App Initialization / Silent SSO)

Khi người dùng mở một tab mới hoặc bấm F5:
1. `AccessToken` lưu trong In-Memory JS sẽ bị mất.
2. Ứng dụng Frontend chạy script khởi tạo (`initAuth`):
   - Tự động gọi `POST /api/v1/auth/refresh`.
   - Nếu Cookie còn hạn: Backend trả về `AccessToken` mới cùng thông tin Profile -> Ứng dụng render màn hình chính.
   - Nếu Cookie hết hạn hoặc không tồn tại: Ứng dụng chuyển hướng về `/login`.

---

## 4. Bảng Thiết Kế Cơ Sở Dữ Liệu Khuyến Nghị (Schema Reference)

```sql
-- Bảng người dùng
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    email VARCHAR(255) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(100),
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Bảng quản lý Refresh Token và thiết bị đăng nhập
CREATE TABLE user_sessions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token_family_id UUID NOT NULL, -- Dùng để nhóm các thế hệ refresh token trong cùng 1 chuỗi rotation
    token_hash VARCHAR(255) NOT NULL, -- Chỉ lưu hash của refresh token (SHA-256)
    device_name VARCHAR(100),
    ip_address VARCHAR(45),
    user_agent TEXT,
    is_revoked BOOLEAN DEFAULT FALSE,
    expires_at TIMESTAMP WITH TIME ZONE NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

CREATE INDEX idx_user_sessions_user_id ON user_sessions(user_id);
CREATE INDEX idx_user_sessions_token_hash ON user_sessions(token_hash);
```

---

## 5. Security Checklist Tổng Kết

- [x] **Không lưu Access Token trong LocalStorage / SessionStorage.**
- [x] **Bắt buộc dùng cờ `HttpOnly`, `Secure`, `SameSite=Lax` (hoặc `Strict`) cho Refresh Token Cookie.**
- [x] **Triển khai Token Rotation và Cơ chế phát hiện tái sử dụng token (Reuse Detection).**
- [x] **Rate limit các endpoint nhạy cảm (`/login`, `/register`, `/forgot-password`, `/refresh`).**
- [x] **Áp dụng thuật toán băm mật khẩu hiện đại (`Argon2id` hoặc `bcrypt` với cost factor >= 10).**
- [x] **Cấu hình CORS nghiêm ngặt (`Access-Control-Allow-Credentials: true` với whitelist domain cụ thể, không dùng wildcard `*`).**