using AventStack.ExtentReports;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;


namespace AutomationInfrastructureAssignment.Tests.TestHelpers
{
    public class Task2Helper
    {
        /// <summary>
        /// this function chaeck if the table is open or close
        /// if close then click to open
        ///
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        public bool CheckIfTableOpen(IWebDriver driver)
        {
            UIElements elements = new UIElements();
            IWebElement tableElment = driver.FindElement( elements.MicrosoftDevelopmentToolsTableElement);
            IWebElement buttonEle = tableElment.FindElement(By.TagName("button"));

            string ariaExpanded = buttonEle.GetAttribute("aria-expanded");

            if (ariaExpanded.Equals("false"))
            {
                buttonEle.Click();
                return true;
            }
            return false;


        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="TestReporter"></param>
        public bool CheckForTextLinks(IWebDriver driver, ExtentTest TestReporter) 
        {
            bool failFlag = true;
            UIElements elements = new UIElements();
            IWebElement tableElment = driver.FindElement(elements.MicrosoftDevelopmentToolsTableElement);

            IList<IWebElement> _uls = tableElment.FindElements(By.TagName("ul"));

            List<IWebElement> allLis = new List<IWebElement>();

            Console.WriteLine(_uls.Count);

            foreach (IWebElement _ul in _uls)     
            {
                IList<IWebElement> lis = _ul.FindElements(By.TagName("li"));
                allLis.AddRange(lis);


            }

            foreach (IWebElement li in allLis)
            {
                string text = "";
                string href = "";
                try
                {
                    IWebElement link = li.FindElement(By.TagName("a"));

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
                catch (NoSuchElementException ex)
                {

                    TestReporter.Fail($"No <a> tag found inside li: {li.Text}");
                    failFlag = false;
                    continue;
                    
                    

                }
                catch(Exception ec)
                {
                    TestReporter.Fail("no href found in " + li.Text);
                    failFlag = false;
                    continue;
                }   
  
            }
            return failFlag;






        }








    }
}
