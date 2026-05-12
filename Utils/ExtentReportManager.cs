using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace PlaywrightNUnit.Utils;

public class ExtentReportManager
{
    private static ExtentReports? extent;
    private static ExtentSparkReporter? reporter;

    public static ExtentReports GetReport()
    {
        if (extent == null)
        {
            string reportDir = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Reports"
            );

            if (!Directory.Exists(reportDir))
            {
                Directory.CreateDirectory(reportDir);
            }

            string reportPath = Path.Combine(
                reportDir,
                "ExtentReport.html"
            );

            reporter = new ExtentSparkReporter(reportPath);

            extent = new ExtentReports();
            extent.AttachReporter(reporter);
        }

        return extent;
    }

    public static void FlushReport()
    {
        extent?.Flush();
    }
}