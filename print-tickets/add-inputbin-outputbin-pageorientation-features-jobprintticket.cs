// Title: Add InputBin
// Description: Load an XPS document, add InputBin, OutputBin, and PageOrientation features to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");

        // Create InputBin feature with Manual option
        var inputBinOption = InputBin.InputBinOption.Manual.Clone();
        var inputBinFeature = new JobInputBin(new InputBin.InputBinOption[] { inputBinOption });

        // Create OutputBin feature with default option
        var outputBinOption = new OutputBin.OutputBinOption();
        var outputBinFeature = new JobOutputBin(new OutputBin.OutputBinOption[] { outputBinOption });

        // Create PageOrientation feature (Portrait as example)
        var pageOrientationFeature = new PageOrientation(new[] { PageOrientation.PageOrientationOption.Portrait });

        // Build JobPrintTicket and add features
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[]
        {
            inputBinFeature,
            outputBinFeature,
            pageOrientationFeature
        });

        // Assign the job print ticket to the document
        doc.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
