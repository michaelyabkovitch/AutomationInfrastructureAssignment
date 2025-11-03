using AutomationInfrastructureAssignment.Tests.TestHelpers;
using AventStack.ExtentReports;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;


namespace AutomationInfrastructureAssignment.Tests
{
    [TestFixture]
    public class Task2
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
        public void TextlinkTest()
        {
            Task2Helper task2Helper = new Task2Helper();
            _Actions.GoToWebSite(_driver);
            if (task2Helper.CheckIfTableOpen(_driver))
            {
                if(!task2Helper.CheckForTextLinks(_driver, TestReporter))
                {
                    Assert.Fail();
                }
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
