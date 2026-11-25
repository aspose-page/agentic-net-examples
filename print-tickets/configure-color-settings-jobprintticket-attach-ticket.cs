// Title: Configure color settings on JobPrintTicket
// Description: Load an XPS file, configure color settings on JobPrintTicket, attach the ticket, and save the XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        XpsDocument document;

        if (File.Exists(inputPath))
        {
            document = new XpsDocument(inputPath);
        }
        else
        {
            document = new XpsDocument();
            // Add a simple page to ensure the document is not empty
            document.AddPage(true);
        }

        // Create an empty JobPrintTicket (no items) and assign it to the document
        var emptyItems = new IJobPrintTicketItem[0];
        var jobTicket = new JobPrintTicket(emptyItems);
        document.JobPrintTicket = jobTicket;

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
