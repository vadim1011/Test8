using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;
using System;
using System.Linq;

namespace TestExample
{
    [TestFixture]
    public class KassirTests
    {
        IWebDriver driver;
        WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        // 1. Проверка заголовка страницы
        [TestCase]
        public void CheckMainTitle()
        {
            driver.Url = "https://kassir.ru";
            Assert.That(driver.Title, Does.Contain("Афиша Калининграда"));
        }

        // 2. Проверка видимости объектов
        [TestCase]
        public void CheckElementsVisibility()
        {
            driver.Url = "https://kassir.ru";

            IWebElement logo = wait.Until(d => d.FindElement(By.CssSelector("header a img, img[src*='logo']")));
            IWebElement concertLink = wait.Until(d => d.FindElements(By.CssSelector("a[href*='/koncert']")).FirstOrDefault(el => el.Displayed));

            Assert.That(logo.Displayed, Is.True);
            Assert.That(concertLink != null && concertLink.Displayed, Is.True);
        }

        // 3. Переход по ссылке
        [TestCase]
        public void CheckLinkNavigation()
        {
            driver.Url = "https://kassir.ru";

            IWebElement theatreLink = wait.Until(d => d.FindElements(By.CssSelector("a[href*='/teatr']")).FirstOrDefault(el => el.Displayed));
            theatreLink.Click();

            wait.Until(d => d.Url.Contains("teatr"));
            Assert.That(driver.Url, Does.Contain("teatr"));
        }

        // 4. Заполнение текстового поля
        [TestCase]
        public void CheckSearchInputFill()
        {
            driver.Url = "https://kassir.ru";
            string query = "Леонид Агутин";

            IWebElement searchInput = wait.Until(d => d.FindElements(By.CssSelector("input[type='search'], input[placeholder*='Поиск'], input[name='q']")).FirstOrDefault(el => el.Displayed));
            searchInput.Clear();
            searchInput.SendKeys(query);

            Assert.That(searchInput.GetAttribute("value"), Is.EqualTo(query));
        }

        // 5. Эмуляция нажатия на кнопку
        [TestCase]
        public void CheckButtonClick()
        {
            driver.Url = "https://kassir.ru";

            IWebElement searchInput = wait.Until(d => d.FindElements(By.CssSelector("input[type='search'], input[placeholder*='Поиск'], input[name='q']")).FirstOrDefault(el => el.Displayed));
            searchInput.Click();
            searchInput.SendKeys("Щелкунчик");

            IWebElement submitButton = wait.Until(d => d.FindElements(By.CssSelector("header button[type='submit'], form button[type='submit']")).FirstOrDefault(el => el.Displayed));
            submitButton.Click();

            wait.Until(d => d.Url != "https://kassir.ru");
            Assert.That(driver.Url, Is.Not.EqualTo("https://kassir.ru"));
        }

        [TearDown]
        public void TestQuit()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
