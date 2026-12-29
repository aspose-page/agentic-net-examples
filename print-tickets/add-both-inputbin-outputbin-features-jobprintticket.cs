// Title: Add both InputBin
// Description: Load an XPS file, add both InputBin and OutputBin features to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the existing XPS document
        var document = new XpsDocument(inputPath);

        // Create InputBin feature with the Manual option
        var inputBinOption = InputBin.InputBinOption.Manual.Clone();
        var jobInputBin = new JobInputBin(inputBinOption);

        // Create OutputBin feature with a default (empty) option
        var outputBinOption = new OutputBin.OutputBinOption();
        var jobOutputBin = new JobOutputBin(outputBinOption);

        // Assign the JobPrintTicket containing both features
        document.JobPrintTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobInputBin, jobOutputBin });

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
