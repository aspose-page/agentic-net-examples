// Title: Configure color settings on JobPrintTicket
// Description: Load an XPS file, configure color settings on JobPrintTicket, attach the ticket, and save the XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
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

        var colorOption = PageOutputColor.PageOutputColorOption.Grayscale(8, 8);
        var pageOutputColor = new PageOutputColor(colorOption);
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { pageOutputColor });
        document.JobPrintTicket = jobTicket;

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
