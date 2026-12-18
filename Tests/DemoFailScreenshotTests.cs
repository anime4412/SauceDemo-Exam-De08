using NUnit.Framework;
using SauceDemo.Exam.De08.Pages;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Fixture minh họa kết quả FAIL thực tế và cơ chế tự động chụp ảnh vào screenshots/ (Câu 4).
/// Bật/tắt qua "IncludeFailDemo" trong appsettings.json hoặc biến môi trường INCLUDE_FAIL_DEMO.
/// Trên GitHub Actions CI mặc định đặt INCLUDE_FAIL_DEMO=false để pipeline giữ trạng thái XANH.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
[Category("FailDemo")]
public class DemoFailScreenshotTests : BaseTest
{
    [Test]
    public void LockedOutUser_LoginExpectingNoError_ShouldFailAndCaptureScreenshot()
    {
        if (!Settings.IncludeFailDemo)
        {
            Assert.Pass("Đã tắt chế độ Demo Fail (IncludeFailDemo=false).");
            return;
        }

        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("locked_out_user", Settings.StandardPassword);

        // Cố tình kỳ vọng không có banner lỗi (Is.False) trong khi tài khoản locked_out_user bị chặn
        // nhằm tạo 1 ca FAIL trực quan trên Chrome và tự động lưu ảnh màn hình lỗi vào screenshots/.
        Assert.That(
            loginPage.IsErrorDisplayed(),
            Is.False,
            "[DEMO FAIL] Tài khoản locked_out_user hiển thị thông báo bị khóa — hệ thống đã tự chụp ảnh vào screenshots/.");
    }
}
