# Kết quả kiểm thử Admin

Ngày 2026-12-05, Asia/Bangkok. 80 ca C#/Razor: 49 PASS, 31 FAIL theo kỳ vọng, 0 ERROR. FAIL bao gồm vi phạm invariant và khác biệt đặc tả, không phải 31 bug độc lập; xem [báo cáo](REPORT.md). Repository/email giả; không chạy Program sản phẩm, query DB hoặc SMTP.

| ID | Nhóm | Kỳ vọng | Kết quả |
| --- | --- | --- | --- |
| AUTH-01 | Authorization | All five Admin controllers require system ADMIN | PASS |
| AUTH-02 | Authorization | All Admin mutations declare POST and antiforgery | PASS |
| AUTH-03 | Authorization | Self-registration cannot obtain system ADMIN | FAIL |
| AUTH-04 | Admin login | Verified active Admin can login | PASS |
| AUTH-05 | Admin login | Blocked Admin cannot create a fresh session | PASS |
| AUTH-06 | Admin login | Wrong password rejected | PASS |
| AUTH-07 | Admin login | Google does not login existing system Admin | PASS |
| AUTH-08 | Admin session | Logout signs out cookie and revokes refresh token | FAIL |
| AUTH-09 | Admin password | Valid OTP and old password change Admin password | PASS |
| AUTH-10 | Admin password | Password change revokes existing refresh sessions | FAIL |
| DASH-01 | Dashboard | Dashboard excludes deleted records and expired jobs | PASS |
| DASH-02 | Dashboard | Blocked company jobs are not counted as active | FAIL |
| EMP-01 | Company list | Default filter is PENDING and global tabs count all records | PASS |
| EMP-02 | Company list | Company search matches owner email with ALL filter | PASS |
| EMP-03 | Company detail | Missing/deleted company returns 404 | PASS |
| EMP-04 | Company detail | Detail and list select company ADMIN owner consistently | FAIL |
| EMP-05 | Company approve | Approval activates owner and clears rejection | PASS |
| EMP-06 | Company approve | Missing company is rejected without commit | PASS |
| EMP-07 | Company approve | Approve creates required in-app notification | FAIL |
| EMP-08 | Company approve | Approve cannot reactivate independently blocked owner | FAIL |
| EMP-09 | Company approve | Approval rejects company without representative | FAIL |
| EMP-10 | Company approve | Repeated approval is idempotent for activation email | FAIL |
| EMP-11 | Company approve | Commit failure does not send approval email | FAIL |
| EMP-12 | Company reject | Reject persists supplied reason | PASS |
| EMP-13 | Company reject | Reject requires nonblank reason at server | FAIL |
| EMP-14 | Company reject | Reject sets representative INACTIVE per documented flow | FAIL |
| EMP-15 | Company state | Reject only acts on pending companies | FAIL |
| EMP-16 | Company state | Unblock cannot approve a never-reviewed pending company | FAIL |
| EMP-17 | Company state | Normal block/unblock transition works | PASS |
| EMP-18 | Company block | Blocking company hides existing published jobs in public search | FAIL |
| EMP-19 | Company block | Blocking company prevents new applications | FAIL |
| EMP-20 | Company auth flow | Employer OTP can be verified before company approval | FAIL |
| USR-01 | Users list | Role/email filters and deleted exclusion work | PASS |
| USR-02 | Users block | Admin cannot block self | PASS |
| USR-03 | Users block | Admin cannot block another system Admin | PASS |
| USR-04 | Users block | Normal candidate block/unblock works | PASS |
| USR-05 | Users block | Missing/deleted user is not modified | PASS |
| USR-06 | Users verify | Manual verify activates an unverified inactive user | PASS |
| USR-07 | Users verify | Manual email verification preserves BLOCKED status | FAIL |
| USR-08 | Users block | Blocking a user revokes refresh tokens | FAIL |
| USR-09 | Users session | Old refresh token stays invalid after block then unblock | FAIL |
| JOB-01 | Jobs list | Status/company-title filters work and exclude deleted jobs | PASS |
| JOB-02 | Job moderation | Missing/deleted jobs do not commit | PASS |
| JOB-03 | Job moderation | Closing published job sets CLOSED | PASS |
| JOB-04 | Job moderation | Admin blocking sets BLOCKED | PASS |
| JOB-05 | Job moderation | Reopening expired job extends future deadline | PASS |
| JOB-06 | Job moderation | Admin cannot publish job of blocked company | FAIL |
| JOB-07 | Job moderation | Closing a BLOCKED job does not erase moderation lock | FAIL |
| JOB-08 | Moderation bypass | Employer cannot republish job blocked by Admin | FAIL |
| JOB-09 | Moderation bypass | Blocked job does not become republishable via CLOSED | FAIL |
| RPT-01 | Production wiring | Actual UnitOfWork initializes JobReports | FAIL |
| RPT-02 | Production wiring | Report index does not null-reference actual repository | FAIL |
| RPT-03 | Reports list | Pending filter/counts/search work with valid repository | PASS |
| RPT-04 | Reports detail | Missing report returns 404 | PASS |
| RPT-05 | Reports detail | Report detail exposes job/company/reason fields | PASS |
| RPT-06 | Reports block | Block report updates job/report and notifies owner/reporter | PASS |
| RPT-07 | Reports dismiss | Dismiss does not change job status | PASS |
| RPT-08 | Reports state | Resolved report cannot be overwritten as dismissed | FAIL |
| RPT-09 | Reports state | Repeated block does not duplicate notifications | FAIL |
| RPT-10 | Reports validation | Admin note over max length is rejected before commit | FAIL |
| AUTH-11 | Admin password | Expired password-change OTP is rejected | PASS |
| AUTH-12 | Admin password | Incorrect old password is rejected | PASS |
| AUTH-13 | Admin login | MVC login issues cookie principal and redirects Admin dashboard | PASS |
| EMP-21 | Company approve | AJAX approval returns success envelope | PASS |
| EMP-22 | Company approve | SMTP failure does not undo committed approval | PASS |
| RPT-11 | Reports dismiss | Missing report does not commit | PASS |
| RPT-12 | Reports block | Missing report does not commit | PASS |
| REVIEW-01 | Company review moderation | Hide removes review from rating summary | PASS |
| REVIEW-02 | Company review moderation | Show restores review in rating summary | PASS |
| REVIEW-03 | Company review moderation | Missing review returns failure envelope | PASS |
| REVIEW-04 | Company review moderation | Hide/Show declare Admin role | PASS |
| REVIEW-05 | Company review moderation | Hide/Show validate antiforgery for cookie-authenticated actions | FAIL |
| VIEW-Dashboard | Razor rendering | Dashboard renders compiled view with synthetic data | PASS |
| VIEW-EmployerRequest | Razor rendering | EmployerRequest renders compiled view with synthetic data | PASS |
| VIEW-UserManage | Razor rendering | UserManage renders compiled view with synthetic data | PASS |
| VIEW-JobApproval | Razor rendering | JobApproval renders compiled view with synthetic data | PASS |
| VIEW-JobReport | Razor rendering | JobReport renders compiled view with synthetic data | PASS |
| VIEW-LICENSE | Legal-document verification | Company legal detail displays supplied business license | FAIL |
| VIEW-SPECIAL-COMPANY | Razor rendering | Company with newline renders for JavaScript follow-up | PASS |
| VIEW-SPECIAL-JOB | Razor rendering | Reported title with newline renders for JavaScript follow-up | PASS |

## Cú pháp handler trên HTML Razor thực tế

Chỉ compile bằng JavaScript Function, không thực thi handler.

| Snapshot | Handler đã kiểm tra | Syntax error | Kết quả |
| --- | --- | --- | --- |
| view-EmployerRequest.html | 1 | 0 | PASS |
| view-JobReport.html | 1 | 0 | PASS |
| view-special-company.html | 1 | 1 | FAIL |
| view-special-job.html | 1 | 1 | FAIL |

Hai snapshot thông thường hợp lệ; tên công ty/tiêu đề chứa newline tạo cú pháp JS không hợp lệ. HTML snapshot chứa antiforgery token thử nghiệm nên không chép vào tài liệu.

Chi tiết máy đọc được: [C# results](admin-audit-results.json), [JS results](handler-results.json).
