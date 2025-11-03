using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using System;
using System.IO;


namespace AutomationInfrastructureAssignment
{
    public static class ExtentReportManager
    {
        private static ExtentReports _extent;
        private static ExtentSparkReporter _spark;

        public static ExtentReports GetReporter()
        {
            if (_extent == null)
            {
                string reportPath = Path.Combine(Directory.GetParent
                    (AppDomain.CurrentDomain.BaseDirectory)
                    .Parent.Parent.Parent.FullName,"Reports",$"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

                _spark = new ExtentSparkReporter(reportPath);

                _spark.Config.Theme = Theme.Dark;
                _spark.Config.DocumentTitle = "Automation Report";
                _spark.Config.ReportName = "UI + API Assignment Report";
                _spark.Config.TimeStampFormat = "yyyy-MM-dd HH:mm:ss";

                _extent = new ExtentReports();
                _extent.AttachReporter(_spark);

                _extent.AddSystemInfo("Tester", "Michael");
                _extent.AddSystemInfo("Browser", "Chrome");
                _extent.AddSystemInfo("Environment", "Local");
                _extent.AddSystemInfo("Run At", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            return _extent;
        }

    }
}
