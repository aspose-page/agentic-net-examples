// Title: Set duplex mode
// Description: Load an XPS file, set duplex mode and color settings on JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the XPS document
        var document = new XpsDocument(inputPath);

        // Create duplex feature (automatic two‑sided long‑edge)
        var duplexFeature = new JobDuplexAllDocumentsContiguously(
            Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic));

        // Create color feature (grayscale output)
        var colorFeature = new PageOutputColor(
            PageOutputColor.PageOutputColorOption.Grayscale(8, 8));

        // Assemble the job print ticket with the desired features
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { duplexFeature, colorFeature });

        // Assign the job print ticket to the document
        document.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
