using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De08.Config;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Browser, Headless, WindowSize).
/// - Ghi log tiến trình từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateDriver(Settings);
        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        var testName = TestContext.CurrentContext.Test.Name;
        TestContext.Progress.WriteLine($"[END]   {testName} | Status={outcome}");

        try
        {
            if (outcome == TestStatus.Failed && Driver is ITakesScreenshot screenshotDriver)
            {
                SaveFailureScreenshot(screenshotDriver, testName);
            }
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[WARN]  Không thể chụp ảnh màn hình lỗi: {ex.Message}");
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    protected string BuildUrl(string relativeUrl)
    {
        var baseUri = Settings.BaseUrl.TrimEnd('/');
        var path = relativeUrl.StartsWith('/') ? relativeUrl : $"/{relativeUrl}";
        return $"{baseUri}{path}";
    }

    private static IWebDriver CreateDriver(TestSettings settings)
    {
        if (!string.Equals(settings.Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException($"Browser '{settings.Browser}' chưa được hỗ trợ. Chỉ hỗ trợ 'Chrome'.");
        }

        var options = new ChromeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowSize}");
        options.AddArgument("--incognito");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-features=PasswordLeakDetection");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        return new ChromeDriver(options);
    }

    private static void SaveFailureScreenshot(ITakesScreenshot screenshotDriver, string testName)
    {
        var screenshotsDir = ResolveScreenshotsDirectory();
        Directory.CreateDirectory(screenshotsDir);

        var safeName = SanitizeFileName(testName);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        var filePath = Path.Combine(screenshotsDir, $"{safeName}_{timestamp}.png");

        var screenshot = screenshotDriver.GetScreenshot();
        screenshot.SaveAsFile(filePath);
        TestContext.AddTestAttachment(filePath, "Failure screenshot");
        TestContext.Progress.WriteLine($"[SHOT]  Đã lưu ảnh lỗi tại: {filePath}");
    }

    private static string ResolveScreenshotsDirectory()
    {
        var current = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "SauceDemo.Exam.De08.csproj")))
            {
                return Path.Combine(current.FullName, "screenshots");
            }

            current = current.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }

    private static string SanitizeFileName(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(name
            .Select(ch => invalidChars.Contains(ch) || char.IsWhiteSpace(ch) ? '_' : ch)
            .ToArray());

        return cleaned.Length > 80 ? cleaned[..80] : cleaned;
    }
}
