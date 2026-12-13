# J. Quyết định, phương án đã bỏ và lịch sử

Nguồn: Git local và các lượt người dùng/agent trong chat **Rebuild dự án**, ID `01a24024-8862-7332-a369-bc09ff1c86a8`. Truy xuất đã đi tới page không còn cursor ở đầu chat; có một số lượt dài bị phân trang item và ảnh không được xem lại, nên không tuyên bố thu hồi mọi tool output hoặc mọi quyết định của agent ngoài ứng dụng. Trích ý, không chép raw transcript/secrets.

| Quyết định / phương án | Nguồn và trạng thái | Lý do được xác nhận hoặc giới hạn |
| --- | --- | --- |
| Chia Core/DAL/BLL/Web | Commit `7a2944a`, source hiện tại | Commit nói N-Tier theo LogicBusiness; lý do chọn EF6 trên .NET8 thay EF Core chưa có bằng chứng |
| CV dùng MinIO, UI toast/component | Commit `7ce3365`, DI/service hiện tại | Có triển khai; không tự suy chi phí/scale là lý do đã thống nhất |
| Candidate-centric alerts/review/follow/profile/expectation | Commit `cea463c`, docs/source | Có entity/service/UI một phần; trạng thái wiring xem 09 |
| RBAC nội bộ và SignalR | Commit `f6f8451`, source | ADMIN/HR_MANAGER/HR_STAFF, tenant company; không gán quyền system admin vào company admin |
| Clean code, tái sử dụng | Yêu cầu user trong lượt `01a2404e-e6a1-7162-ab07-2e474384f62a` | Tìm hàm/component có sẵn trước khi tạo mới |
| Hiện thư mời Candidate từ history | Cùng lượt trên, source ApplicationService | Agent báo không đổi schema; dùng dữ liệu có sẵn thay tạo bảng mới. Lý do dài hạn chọn chuỗi tự do chưa được phê duyệt riêng |
| Calendar dùng lại component | User lượt `01a2407f-4891-7bd3-8c58-63b49f32434d`, source Calendar | Dùng history thư mời, helper parse chung; báo cáo browser lịch sử thấy buổi/ngày, thao tác đổi tháng từng chưa xác minh |
| Follower list + hồ sơ read-only + default CV | User lượt `01a24077-807f-7523-b8f2-69ecd1ebe8f6` | Đúng yêu cầu; quyền follower khác quy tắc public profile cũ cần xác nhận |
| Global loading được bỏ | User lượt `01a2406b-cda3-7fb0-a52d-667af53294a8` | Trước đó đã thử spinner rồi skeleton; user yêu cầu bỏ, không coi skeleton là đề xuất đang chờ triển khai |
| Route `/Employer/Candidates` ưu tiên | Lượt `01a24070-b43c-7810-b17f-7909f8235e37`, Program | Có lỗi 404 lịch sử, thêm alias trước route Area; lịch sử báo đã mở được |
| Candidate được mời giữ quyền ứng viên | User lượt `01a24183-3835-7b43-bf9b-b2a41f6f76d6`, diff/source | Sửa phương án cũ đổi role sang Employer ở lượt `01a24170...`; tránh mất quyền quản lý hồ sơ/apply |
| Không mời tài khoản Employer đại diện DN khác | Cùng lượt `01a24183...` | User chỉ ra việc “mời cả công ty khác” không hợp lý; service từ chối cả Employer không membership |
| Tự rời công ty, chặn ADMIN cuối | Lượt `01a24170...`, source MemberService/controller | Có luồng mới chưa commit; role/profile/refresh/cookie được đồng bộ; chưa regression-test mới |
| Google credentials sang appsettings | User lượt `01a241ab-90b4-78c1-b285-f700556c9215` | User muốn đồng bộ nguồn cấu hình; không tự đảo lại User Secrets. Secret không xuất trong bàn giao |
| Google callback đúng scheme/port | Lượt `01a241b0...`, Program/launch profile | Cặp HTTPS50992/HTTP50993; Console hiện tại chưa xác nhận |
| Company completion 10 trường | User lượt `01a241b9-bfc4-7b12-af56-b31049352da4`, source diff | Muốn như hồ sơ Candidate; source có tiến độ nhưng user từng chưa thấy do server cũ |
| Build output chuẩn và restart đúng app | User yêu cầu skill lượt `01a24199-27bf-7da2-b554-2b811e2aaf7d` | Build tạm từng compile được nhưng UI không cập nhật; skill aspnetcore-run-rebuild ghi quy trình |
| Lưu checkpoint liên tục | Yêu cầu trong chat hiện tại | Giải quyết agent hết quota không còn lượt tóm tắt; AGENTS+skill+file đã tạo. Hook mới là lựa chọn chưa cài |

## Những lần thất bại / chưa giải quyết

- Build thông thường từng bị output lock bởi RMS.Web; có lần build/restore thất bại với 0 warning/0 error. Không phải mọi failure cùng một nguyên nhân. Đợt audit hiện compile tuần tự cô lập đạt.
- Build tạm đã dùng để kiểm compile, nhưng không cập nhật server IDE: agent cũ đã thừa nhận nhầm mức hoàn tất. Bài học được ghi trong run skill, không dùng “build succeeded” thay “UI đã chạy”.
- Web timeout từng bị quy cho SQL; lượt sau chạy query chỉ đọc cho thấy SQL hoạt động, restart web có HTTP200. Một lượt muộn hơn lại báo SQL không thông. Hai kết quả theo thời điểm khác nhau; không kết luận hạ tầng hiện tại từ một báo cáo cũ.
- Google từng thiếu credentials do chạy không đúng environment và từng redirect_uri_mismatch do scheme/port. Chưa có bằng chứng login thành công cuối cùng.
- Dải trắng trên popup được agent cũ giải thích là chrome trình duyệt và không sửa; ảnh không xem lại nên giữ kết luận đó ở mức báo cáo lịch sử chưa xác minh.
- Push main bị branch protection, tạo PR #4 chờ duyệt; lượt sau user cho thử sau đổi quyền, agent báo push `d1a4e9a` bypass rule và đóng PR cũ có commit xóa file. Local HEAD khớp; remote và protection hiện tại chưa đọc lại. Không coi đây là quyền bypass lâu dài.
- Các lượt cuối của chat cũ thất bại do lỗi xác thực provider của agent; đây là lỗi công cụ/phiên, không phải lỗi auth của ứng dụng tuyển dụng. Không ghi mã key hay thông tin định danh yêu cầu vào tài liệu.

## Các lựa chọn chưa có căn cứ

Không có ADR xác nhận vì sao không dùng EF Core, Identity, durable scheduler, React, bảng Interview riêng, outbox hay multi-company selection. Những hướng đó chỉ là lựa chọn có thể đánh giá khi có yêu cầu, chưa phải phương án từng thử và thất bại. Không tạo lịch sử kỹ thuật cho các giải pháp chưa có bằng chứng.
