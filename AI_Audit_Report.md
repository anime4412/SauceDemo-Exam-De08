# BÁO CÁO THẨM ĐỊNH AI (Y7) — ĐỀ 08: Kiểm thử Menu Điều hướng, Đăng xuất & Bảo vệ Phiên (Session Guard)

- **Nhóm:** Nhóm Đề 08 (Điền tên nhóm khi nộp)
- **Thành viên phụ trách chính (M4):** Thành viên 4 (Điền tên sinh viên)
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Bạn là QA Automation Engineer (.NET 8 + NUnit 4 + Selenium WebDriver 4).
Hãy thiết kế bộ test case và viết code mẫu kiểm thử trang https://www.saucedemo.com/ cho 3 chức năng:
1. Mở và đóng Burger/Sidebar Menu (#react-burger-menu-btn, #react-burger-cross-btn).
2. Đăng xuất (Logout) từ Sidebar Menu và kiểm tra quay về trang Login.
3. Session Guard: truy cập trực tiếp các route nội bộ (/inventory.html, /cart.html, /checkout-step-one.html, /checkout-step-two.html, /checkout-complete.html, /inventory-item.html?id=4) khi chưa đăng nhập hoặc sau khi đã Logout.
Yêu cầu dùng Page Object Model, WebDriverWait (không Thread.Sleep) và data-driven JSON.
```

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1 | `Login_OpenBurgerMenu_ClickLogout_ShouldReturnToLoginPage` | **GIỮ** | Đúng trọng tâm đề bài, kiểm chứng trọn luồng đăng nhập -> mở menu -> chờ Logout clickable -> đăng xuất về trang Login. |
| 2 | `OpenBurgerMenu_ClickCloseButton_ShouldHideSidebarMenu` | **SỬA** | AI ban đầu kiểm tra ẩn menu bằng `Thread.Sleep(500)` sau khi bấm nút `X`; nhóm sửa lại dùng `WebDriverWait` chờ `.bm-menu-wrap` đạt `aria-hidden="true"` và `!Displayed`. |
| 3 | `UnauthenticatedUser_AccessProtectedRoute_InventoryItemWithId` | **SỬA** | AI dự đoán sai thông báo lỗi là `'... /inventory-item.html?id=4 ...'`. Kiểm tra trực tiếp trên `saucedemo.com` cho thấy hệ thống cắt query string, thông báo thực tế là `Epic sadface: You can only access '/inventory-item.html' when you are logged in.` -> đã sửa `ExpectedErrorFragment` cho khớp trang thật. |
| 4 | `NavigateToProductsPage_AfterLogout_ShouldShowError` | **BỎ** | AI bịa URL `/products.html` không tồn tại trên SauceDemo (thực tế là `/inventory.html`). Đã gộp vào `AccessProtectedRoute_AfterLogout_ShouldRedirectToLoginWithError` với route thật `/inventory.html`. |
| 5 | `ClickResetAppState_AndVerifyBackendDatabaseCleared` | **BỎ** | Ngoài phạm vi đề 08 (đề chỉ kiểm thử Sidebar đóng/mở, Logout và Session Guard), đồng thời SauceDemo là ứng dụng frontend tĩnh không có backend database để kiểm chứng trực tiếp. |
| 6 | `ClickLogout_WithoutLoginFirst` | **BỎ** | Sai điều kiện tiên quyết nghiệp vụ: ở trang Login chưa có nút `#react-burger-menu-btn`, không thể mở menu trước khi đăng nhập. |

## 3. Biên bản Bắt lỗi AI (Đối chiếu `Tests/AI_Generated_Draft.cs`)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------|--------------------------------------------------------|------------------|
| 1 | `Thread.Sleep` gây flaky | `Thread.Sleep(500);` | Chờ cứng 500ms vi phạm quy định bài thi và dễ trượt khi máy CI chạy chậm hoặc animation CSS `.bm-menu-wrap` chưa hoàn tất. | Xóa `Thread.Sleep`, dùng `WebDriverWait` trong `BasePage` / `SidebarMenu` (`WaitAttributeEquals`, `WaitClickable`, retry `ElementClickInterceptedException`). |
| 2 | Bịa locator không tồn tại | `driver.FindElement(By.Id("btn-logout")).Click();` | Inspect DOM trên `saucedemo.com` bằng DevTools cho thấy nút Logout có `id="logout_sidebar_link"` và `data-test="logout-sidebar-link"`, không có `#btn-logout` -> chạy thật sẽ ném `NoSuchElementException`. | Đổi sang `By.Id("logout_sidebar_link")` và đưa vào field `private` trong `Pages/SidebarMenu.cs` theo chuẩn POM. |
| 3 | Sai URL nghiệp vụ | `driver.Navigate().GoToUrl("https://www.saucedemo.com/products.html");` | Trên `saucedemo.com`, trang danh sách sản phẩm là `/inventory.html`, không phải `/products.html` -> kiểm tra sai route cần bảo vệ và hardcode URL gốc. | Sửa sang `BuildUrl("/inventory.html")` lấy `BaseUrl` từ `appsettings.json`. |
| 4 | Thiếu bước Login + Sai chuẩn POM & NUnit | `public void LogoutAndVerifyGuard_AIDraft(IWebDriver driver)` không có `[Test]`, gọi `driver.FindElement` trực tiếp và assert lỏng `Displayed` | Thiếu `[Test]`, NUnit không tự inject `IWebDriver`; chưa đăng nhập nên không tồn tại Burger Menu; vi phạm POM (lộ locator ở Test) và chưa kiểm tra URL chuyển hướng lẫn text lỗi. | Kế thừa `BaseTest`, gắn `[TestFixture]` + `[Test]`, đăng nhập qua `LoginPage`, thao tác qua `InventoryPage.Sidebar`, dùng `Assert.Multiple` kiểm tra cả URL Login và nội dung lỗi Session Guard. |

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra

- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools/Chrome thật của `saucedemo.com` (`data-test` / `id`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (đã đối chiếu exact error message của cả 6 route trên `saucedemo.com`).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (đã tách ra `appsettings.json` và `TestData/protected_routes.json`).
- [ ] 6. Chạy xanh ổn định 3 lần liên tiếp ở local (đã đạt) và trên Chrome headless GitHub Actions CI *(đánh dấu `[x]` sau khi push lên GitHub và CI chạy xanh)*.
