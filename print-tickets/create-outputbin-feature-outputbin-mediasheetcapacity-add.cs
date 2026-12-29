// Title: Create an OutputBin feature
// Description: Load an XPS document, create an OutputBin feature, set OutputBin.MediaSheetCapacity, add it to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
        string outputPath = "output_with_outputbin.xps";

        // Load the existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Create an OutputBinOption and set MediaSheetCapacity
        var outputBinOption = new OutputBin.OutputBinOption(
            new OutputBin.MediaSheetCapacity(250)
        );

        // Create the JobOutputBin feature
        var jobOutputBin = new JobOutputBin(outputBinOption);

        // Build a JobPrintTicket containing the OutputBin feature
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobOutputBin });

        // Assign the JobPrintTicket to the document
        document.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
