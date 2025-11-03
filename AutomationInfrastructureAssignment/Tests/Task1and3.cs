using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Internal;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using static AutomationInfrastructureAssignment.WikiApiActions;


namespace AutomationInfrastructureAssignment.Tests
{

    [TestFixture]
    public class Task1and3
    {
        IWebDriver _driver = null;
        WebDriverWait wait = null;
        UIElements _UiElements;
        UIActions _Actions = new UIActions();
        ChromeOptions options = new ChromeOptions();



        protected static ExtentReports Extent;
        protected ExtentTest TestReporter;


        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            Extent = ExtentReportManager.GetReporter();
        }

        [SetUp]
        public void Setup()
        {
            options.AddArgument("--start-maximized");
            _driver = new ChromeDriver(options);
            wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
            _UiElements = new UIElements();

            string testName = TestContext.CurrentContext.Test.Name;

            TestReporter = Extent.CreateTest(testName)
                             .AssignCategory(TestContext.CurrentContext.Test.ClassName);
            TestReporter.Info("Starting test: " + testName);

        }

        [Test]
        public async Task UiVsApiCount()
        {
            //UI
            _Actions.GoToWebSite(_driver);
            wait.Until(ExpectedConditions.ElementToBeClickable(_UiElements.DebuggingFeaturesElement));
            _driver.FindElement(_UiElements.DebuggingFeaturesElement).Click();
            string text = _Actions.GetDebuggingFeaturesText(_driver);
            string CleanUiText = Helpers.CleanUiText(text);
            int UiCount = Helpers.CountUniqueWords(CleanUiText);



            //API
            string pageTitle = "Playwright (software)";
            string sectionTitle = "Debugging features";

            WikiApiActions ApiFunctions = new WikiApiActions("en", "YavWikiClient/1.0 (michael.yav@gmail.com)");

            List<WikiSection> sections = await ApiFunctions.GetSectionsAsync(pageTitle);

            int sectionIndex = ApiFunctions.FindSectionIndexByTitle(sections, sectionTitle);
            Assert.That(sectionIndex, Is.GreaterThan(0), "Section not found");

            string sectionHtml = await ApiFunctions.GetSectionHtmlAsync(pageTitle, sectionIndex);
            Assert.That(string.IsNullOrWhiteSpace(sectionHtml), Is.False, "Empty section HTML");
            string CleanSectionText = Helpers.CleanHtml(sectionHtml);
            int ApiCount = Helpers.CountUniqueWords(CleanSectionText);


            try
            {
                Assert.That(UiCount, Is.EqualTo(ApiCount));
                TestReporter.Pass($"UiCount({UiCount}) is equal to ApiCount({ApiCount})");

            }
            catch (AssertionException ex)
            {
                TestReporter.Fail($"UiCount({UiCount}) is NOT equal to ApiCount({ApiCount})");
                Assert.Fail(ex.Message);
            }


        }



        [Test]
        public void ColorChangeTest()
        {
            _Actions.GoToWebSite(_driver);

            wait.Until(d => d.FindElements(_UiElements.DarkModeElement).Count > 0);

            _driver.FindElement(_UiElements.DarkModeElement).Click();

            try
            {
                wait.Until(d => d.FindElement(By.TagName("html"))
                        .GetAttribute("class")
                        .Contains("skin-theme-clientpref-night"));

                TestReporter.Pass("Found the correct class that represents the change to drak mode");

            }
            catch (NoSuchElementException ex)
            {
                TestReporter.Fail("Web page didn't change to Dark mode ");
                Assert.Fail("Web page didn't change to Dark mode ");

            }
            catch (WebDriverTimeoutException cx)
            {
                TestReporter.Fail(cx.Message);
                Assert.Fail("Web page didn't change to Dark mode ");

            }

        }
        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Extent.Flush();
        }

        [TearDown]
        public void Teardown()
        {
            _driver?.Quit();
            _driver?.Dispose();

        }
    }
}
