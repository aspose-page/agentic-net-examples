// Title: Attach a document-level print ticket with input
// Description: Load an XPS file, attach a document-level print ticket with input and output bin features, and save XPS output.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
        string inputPath = "data/sample.xps";
        string outputPath = "output_with_ticket.xps";

        // Load the existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Create InputBin option (manual with sheet feed, long edge first)
        var inputOption = InputBin.InputBinOption.Manual.Clone();
        inputOption.Add(InputBin.BinType.SheetFeed, InputBin.FeedDirection.LongEdgeFirst);
        var jobInputBin = new JobInputBin(inputOption);

        // Create OutputBin option (sorter)
        var outputOption = new OutputBin.OutputBinOption(OutputBin.BinType.Sorter);
        var jobOutputBin = new JobOutputBin(outputOption);

        // Assign a job print ticket containing the input and output bin features
        document.JobPrintTicket = new JobPrintTicket(jobInputBin, jobOutputBin);

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
