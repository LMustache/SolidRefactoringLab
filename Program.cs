using System;

class ReportManager
{
    private readonly IReportFormatter _formatter;

    public ReportManager(IReportFormatter formatter)
    {
        _formatter = formatter;
    }

    public void GenerateReport()
    {
        _formatter.FormatReport();
    }
}

class Program
{
    static void Main()
    {
        IReportFormatter formatter = new WordFormatter();
        ReportManager manager = new ReportManager(formatter);
        manager.GenerateReport();

        ReportSaver saver = new ReportSaver();
        saver.SaveToFile("Q1_Report.pdf");
    }
}