// Title: Construct a PageOrientation feature using PageOrientation
// Description: Load an XPS document, construct a PageOrientation feature using PageOrientation.PageOrientationOption, add to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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

        var document = new XpsDocument(inputPath);

        var orientationFeature = new PageOrientation(
            new PageOrientation.PageOrientationOption[] { PageOrientation.PageOrientationOption.Portrait });

        var jobPrintTicket = new JobPrintTicket(new IJobPrintTicketItem[] { orientationFeature });

        document.JobPrintTicket = jobPrintTicket;

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
