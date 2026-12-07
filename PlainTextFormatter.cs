using System;

public class PlainTextFormatter : IReportFormatter
{
    public void FormatReport()
    {
        Console.WriteLine("Formatting report as Plain Text...");
    }
}