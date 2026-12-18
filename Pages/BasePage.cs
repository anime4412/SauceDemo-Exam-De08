using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model: cung cấp các hàm chờ tường minh (WebDriverWait)
/// dùng chung, xử lý an toàn transition/animation mà không dùng Thread.Sleep.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;
    protected readonly int TimeoutSeconds;
    protected readonly int StepDelayMs;
    protected readonly int TypeCharDelayMs;

    protected BasePage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
    {
        Driver = driver;
        TimeoutSeconds = timeoutSeconds;
        StepDelayMs = Math.Max(0, stepDelayMs);
        TypeCharDelayMs = Math.Max(0, typeCharDelayMs);
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException)
        );
    }

    public string CurrentUrl => Driver.Url;

    protected void DemoPause(int? customMs = null)
    {
        var delay = customMs ?? StepDelayMs;
        if (delay > 0)
        {
            Task.Delay(delay).GetAwaiter().GetResult();
        }
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected IWebElement WaitInViewport(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled && el.Location.X >= 0 && el.Location.Y >= 0) ? el : null!;
        });
    }

    protected bool WaitCssTransformSettled(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            var transform = ((IJavaScriptExecutor)d)
                .ExecuteScript("return window.getComputedStyle(arguments[0]).transform;", el) as string;
            return string.IsNullOrEmpty(transform)
                   || string.Equals(transform, "none", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(transform, "matrix(1, 0, 0, 1, 0, 0)", StringComparison.OrdinalIgnoreCase);
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            try
            {
                var elements = d.FindElements(locator);
                return elements.Count == 0 || elements.All(e => !e.Displayed);
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
    }

    protected bool WaitAttributeEquals(By locator, string attributeName, string expectedValue)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            var actual = el.GetAttribute(attributeName);
            return string.Equals(actual, expectedValue, StringComparison.OrdinalIgnoreCase);
        });
    }

    protected bool WaitUrlContains(string fragment)
    {
        return Wait.Until(d =>
            d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }

    protected bool WaitUrlEquals(string expectedUrl)
    {
        var normalizedExpected = expectedUrl.TrimEnd('/');
        return Wait.Until(d =>
            string.Equals(d.Url.TrimEnd('/'), normalizedExpected, StringComparison.OrdinalIgnoreCase));
    }

    protected void Click(By locator)
    {
        Wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled)
                {
                    return false;
                }

                el.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
            catch (ElementNotInteractableException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });

        DemoPause();
    }

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();

        if (TypeCharDelayMs > 0)
        {
            foreach (var ch in text)
            {
                el.SendKeys(ch.ToString());
                DemoPause(TypeCharDelayMs);
            }
        }
        else
        {
            el.SendKeys(text);
        }

        DemoPause();
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected bool IsElementDisplayed(By locator)
    {
        try
        {
            var elements = Driver.FindElements(locator);
            return elements.Count > 0 && elements[0].Displayed;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }
}
