---
name: ux-ui-mastery
description: >-
  Tiêu chuẩn vàng về UX/UI và Trải nghiệm người dùng cho dự án ASP.NET Core MVC. 
  Kích hoạt skill này khi xây dựng giao diện frontend, làm việc với CSS, animation, form, hoặc bất kỳ thành phần tương tác nào để đảm bảo chuẩn thiết kế hiện đại, đẹp mắt và tối ưu UX.
---

# Tiêu Chuẩn UX/UI & Trải Nghiệm Người Dùng (Frontend Mastery)

Khi đóng vai trò là Frontend Engineer & UX/UI Designer cho dự án này, AI Agent phải TUÂN THỦ NGHIÊM NGẶT các quy tắc sau để tạo ra một sản phẩm đẳng cấp, tinh tế và cực kỳ thân thiện với người dùng.

## 1. Thiết Kế Trực Quan (Visual Design & Typography)
- **Hệ thống màu sắc:** Sử dụng chuẩn biến màu đã config trong Tailwind (Primary: `#2563eb` - Blue 600, Secondary: `#10b981` - Emerald 500). Mọi nút bấm, link quan trọng phải bám theo tông màu này.
- **Typography:** Đã sử dụng font **Montserrat**. 
  - Tiêu đề (Headings) phải có độ đậm (`font-bold`, `font-black`) và tracking chặt chẽ (`tracking-tight`).
  - Văn bản phụ (Mô tả, ngày tháng) dùng màu xám (`text-gray-500`, `text-gray-600`) để tạo chiều sâu (Visual Hierarchy).
- **Bo góc & Đổ bóng:** Giao diện theo phong cách hiện đại. Sử dụng `rounded-xl` hoặc `rounded-2xl` cho các Card/Modal. Sử dụng `shadow-sm`, `shadow-md` cho Card và `shadow-2xl` cho Modal/Dropdown.

## 2. Vi Tương Tác (Micro-interactions & Animations)
*Giao diện tĩnh là giao diện chết. Phải làm cho nó sống động.*
- **Hover & Focus:** Mọi Button, Link, và Card phải có trạng thái `:hover` và `:focus`. 
  - Cấu trúc chuẩn cho Card việc làm: `hover:shadow-lg transition-all duration-300 hover:-translate-y-1`.
  - Cấu trúc chuẩn cho Input Form: `focus:ring-2 focus:ring-primary/50 focus:border-primary outline-none transition-colors`.
- **Animations:** Sử dụng `x-transition` của Alpine.js cho MỌI thao tác mở/đóng (Modal, Dropdown, Toggle Menu) để có hiệu ứng mượt mà (Fade in/out, Scale). Tuyệt đối không ẩn hiện giật cục (`display: none` mà không có transition).

## 3. Xử Lý Các Trạng Thái UX (UX States)
Người dùng không bao giờ phải tự hỏi "Hệ thống đang làm gì?".
- **Loading State:** Khi load dữ liệu (qua HTMX hoặc form submit), NÚT BẤM phải hiển thị icon loading (spinner) và bị `disabled` để tránh click 2 lần (Double-submit).
- **Empty State (Trạng thái rỗng):** Nếu danh sách việc làm/ứng viên rỗng, KHÔNG hiển thị một mảng trắng hoặc chữ "Không có dữ liệu" khô khan. Phải có một Card lớn, ở giữa là Icon to màu xám nhạt, kèm câu thông báo thân thiện và một **Nút Call-to-action (CTA)** để hướng dẫn họ làm bước tiếp theo (VD: "Chưa có việc làm nào lưu. Khám phá ngay!").
- **Error/Success Feedback:** Sau khi submit form hoặc action, bắt buộc phải có thông báo. Dùng Toast Notification (góc phải màn hình) hoặc inline Alert box.

## 4. Tối Ưu Form & Nhập Liệu (Forms UX)
- Mọi Input phải có `<label>` rõ ràng, chữ đậm nhẹ (`font-semibold text-gray-700`).
- Bên trong Input có `placeholder` minh họa dữ liệu hợp lệ (VD: `placeholder="VD: Nguyễn Văn A"`).
- Lỗi Validation phải hiển thị bằng màu Đỏ (`text-red-500 text-sm mt-1`), kèm icon `⚠️` nếu có thể, và input đó phải đổi viền thành đỏ (`border-red-500`).

## 5. Tối Ưu Cho Mobile (Mobile-First & Responsive)
- Giao diện phải hoàn hảo trên mọi màn hình. Dùng các breakpoint của Tailwind: `sm:`, `md:`, `lg:`.
- **Khu vực chạm (Tap targets):** Trên Mobile, mọi nút bấm, link phải có chiều cao tối thiểu `44px` (ví dụ `py-2.5` hoặc `py-3`) để dễ bấm bằng ngón tay.
- Bảng biểu (Tables) trên mobile phải chuyển sang dạng Card list hoặc có thanh cuộn ngang `overflow-x-auto`.

## 6. Layout & Không Gian (Spacing)
- Để giao diện "thở". Không nhồi nhét quá nhiều thông tin. Sử dụng `gap-4`, `gap-6` trong Flex/Grid.
- Các section luôn có `padding` chuẩn (VD: `py-12 md:py-20`).

---
> **LỜI NHẮC AI:** Từ nay, bất cứ khi nào bạn sinh mã HTML/CSS cho Views, bạn KHÔNG chỉ viết code cho nó chạy được. Bạn PHẢI thiết kế nó thật đẹp, có hover, có transition, xử lý lúc load, lúc rỗng, và hiển thị lỗi thân thiện theo đúng triết lý của skill này.
