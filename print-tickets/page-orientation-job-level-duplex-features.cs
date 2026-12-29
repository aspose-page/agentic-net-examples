// Title: Set page orientation
// Description: Load an XPS file, set page orientation and job-level duplex features at their appropriate ticket levels, and save XPS output.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // ----- Set job-level duplex feature -----
        // Create a duplex option for two-sided long-edge printing (automatic mode)
        Duplex.DuplexOption duplexOption = Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic);
        // Create the duplex feature with the option
        var duplexFeature = new JobDuplexAllDocumentsContiguously(new[] { duplexOption });
        // Create a job print ticket containing the duplex feature
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { duplexFeature });
        // Assign the job print ticket to the document
        document.JobPrintTicket = jobTicket;

        // ----- Set page-level orientation (first document, first page) -----
        // Create a page orientation feature (Landscape)
        var orientationFeature = new PageOrientation(new[] { PageOrientation.PageOrientationOption.Landscape });
        // Create a page print ticket containing the orientation feature
        var pageTicket = new PagePrintTicket(new IPagePrintTicketItem[] { orientationFeature });
        // Apply the page print ticket to page 1 of document 1 (1‑based indexes)
        document.SetPagePrintTicket(1, 1, pageTicket);

        // Save the modified XPS document
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
