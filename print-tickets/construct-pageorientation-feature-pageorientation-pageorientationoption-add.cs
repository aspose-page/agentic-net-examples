// Title: Construct a PageOrientation feature using PageOrientation
// Description: Load an XPS file, construct a PageOrientation feature using PageOrientation.PageOrientationOption, add it to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        XpsDocument document = new XpsDocument(inputPath);

        var orientation = new PageOrientation(new[] { PageOrientation.PageOrientationOption.Landscape });

        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { orientation });

        document.JobPrintTicket = jobTicket;

        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
