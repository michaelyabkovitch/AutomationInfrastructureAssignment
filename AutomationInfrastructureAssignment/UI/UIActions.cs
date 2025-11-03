using OpenQA.Selenium;
using System;


namespace AutomationInfrastructureAssignment
{
    public class UIActions
    {
        public void GoToWebSite(IWebDriver driver)
        {
            driver.Navigate().GoToUrl("https://en.wikipedia.org/wiki/Playwright_%28software%29");
        }

     

        public string GetDebuggingFeaturesText(IWebDriver driver)
        {
            string str1 = "";
            string str2 = "";
            try
            {
                str1 = driver.FindElement(By.XPath("//h3[@id='Debugging_features']/following::p[1]")).Text;

            }
            catch (NoSuchElementException ex)
            {
                Console.WriteLine($"Exception : {ex.Message}");
                return "";

            }

            try
            {
                var listItems = driver.FindElements(By.XPath("//h3[@id='Debugging_features']/ancestor::div/following-sibling::ul[1]/li"));

                foreach (var li in listItems)
                {
                    str2 = str2 +"\n" +li.Text;
                }
                

            }
            catch (NoSuchElementException ex)
            {
                Console.WriteLine($"Exception : {ex.Message}");
                return "";

            }

            return str1 + "\n" + str2;




        }

        




    }
}
