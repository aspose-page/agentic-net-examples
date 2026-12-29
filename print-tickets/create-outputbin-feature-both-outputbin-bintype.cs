// Title: Create OutputBin feature
// Description: Load an XPS file, create OutputBin feature, set both OutputBin.BinType and OutputBin.MediaSheetCapacity, add to JobPrintTicket, and save XPS.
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
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the existing XPS document
        var document = new XpsDocument(inputPath);

        // Create OutputBin option with BinType and MediaSheetCapacity
        var outputBinOption = new OutputBin.OutputBinOption(
            OutputBin.BinType.Sorter,
            new OutputBin.MediaSheetCapacity(250));

        // Create a JobOutputBin feature using the option
        var jobOutputBin = new JobOutputBin(outputBinOption);

        // Build a JobPrintTicket containing the OutputBin feature
        var jobPrintTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobOutputBin });

        // Assign the JobPrintTicket to the document
        document.JobPrintTicket = jobPrintTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
