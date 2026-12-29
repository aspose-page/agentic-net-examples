// Title: Configure InputBin with BinType
// Description: Load an XPS document, configure InputBin with BinType and FeedDirection, configure OutputBin with BinType, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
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

        // Configure InputBin: Manual option, SheetFeed bin type, LongEdgeFirst feed direction
        var inputOption = InputBin.InputBinOption.Manual.Clone()
            .Add(InputBin.BinType.SheetFeed, InputBin.FeedDirection.LongEdgeFirst);
        var inputBin = new JobInputBin(inputOption);

        // Configure OutputBin: Manual option, Sorter bin type
        var outputOption = new OutputBin.OutputBinOption(OutputBin.BinType.Sorter);
        var outputBin = new JobOutputBin(outputOption);

        // Build job print ticket with the configured bins
        var jobTicket = new JobPrintTicket(inputBin, outputBin);
        doc.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        string outPath = "output.xps";
        doc.Save(outPath);
        Console.WriteLine($"Saved {outPath}");
    }
}
