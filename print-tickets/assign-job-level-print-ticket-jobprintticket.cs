// Title: Assign a new job-level print ticket to JobPrintTicket
// Description: Load an XPS file, assign a new job-level print ticket to JobPrintTicket, and save the XPS file.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");

        // Create a new job-level print ticket
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[]
        {
            new JobInputBin(
                InputBin.InputBinOption.Manual.Clone()
                    .Add(InputBin.BinType.SheetFeed, InputBin.FeedDirection.LongEdgeFirst)),
            new JobOutputBin(
                new OutputBin.OutputBinOption(
                    OutputBin.BinType.Sorter,
                    new OutputBin.MediaSheetCapacity(250))),
            new PageOrientation(PageOrientation.PageOrientationOption.Landscape),
            new JobDuplexAllDocumentsContiguously(
                Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic)),
            new PageOutputColor(
                PageOutputColor.PageOutputColorOption.Grayscale(8, 8))
        });

        // Assign the job print ticket to the document
        doc.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
