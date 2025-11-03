using AventStack.ExtentReports;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Script;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Status = AventStack.ExtentReports.Status;


namespace AutomationInfrastructureAssignment.Tests.TestHelpers
{
    public class Task2Helper
    {
        /// <summary>
        /// this function chaeck if the table is open or close
        /// if close then click to open
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        public void CheckIfTableOpen(IWebDriver driver, WebDriverWait wait)
        {
            UIElements elements = new UIElements();
            IWebElement tableElment = wait.Until(ExpectedConditions.ElementIsVisible(elements.MicrosoftDevelopmentToolsTableElement));
            IWebElement buttonEle = wait.Until(ExpectedConditions.ElementToBeClickable(tableElment.FindElement(By.TagName("button"))));

            string ariaExpanded = buttonEle.GetAttribute("aria-expanded");

            if (ariaExpanded.Equals("false"))
            {
                buttonEle.Click();
                
            }
            


        }

        /// <summary>
        /// This function checks all words in "Microsoft development tools"
        /// whether they have a hyperlink
        /// if yes reports INFO if no reports FAIL and changes the status flag to FAIL
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="TestReporter"></param>
        /// <returns></returns>
        public bool CheckForTextLinks(IWebDriver driver, ExtentTest TestReporter) 
        {
            bool failFlag = true;
            UIElements elements = new UIElements();
            IWebElement tableElment = driver.FindElement(elements.MicrosoftDevelopmentToolsTableElement);

            IList<IWebElement> _uls = tableElment.FindElements(By.TagName("ul"));

            List<IWebElement> _allList = new List<IWebElement>();

            Console.WriteLine(_uls.Count);

            foreach (IWebElement _ul in _uls)     
            {
                IList<IWebElement> lis = _ul.FindElements(By.TagName("li"));
                _allList.AddRange(lis);


            }

            foreach (IWebElement _li in _allList)
            {
                string text = "";
                string href = "";
                try
                {
                    IWebElement link = _li.FindElement(By.TagName("a"));

                    if (!link.GetAttribute("title").Contains("Microsoft development tools"))
                    {
                        href = link.GetAttribute("href");
                        text = link.Text;
                        if (href.Equals(""))
                        {
                            TestReporter.Log(Status.Fail, $"{text} => {href}");
                            failFlag = false;
                        }
                        else
                        {
                            TestReporter.Log(Status.Info, $"{text} => {href}");

                        }

                    }
                }

                catch (NoSuchElementException ex)
                {

                    TestReporter.Fail($"No <a> tag found inside li: {_li.Text}");
                    failFlag = false;
                    continue;



                }
                catch (Exception ec)
                {
                    TestReporter.Fail("No href found in => " + _li.Text);
                    failFlag = false;
                    continue;
                }
            }
  
            
            return failFlag;






        }








    }
}
