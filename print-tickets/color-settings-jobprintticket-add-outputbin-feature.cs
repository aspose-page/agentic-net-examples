// Title: Set color settings on JobPrintTicket
// Description: Load an XPS document, set color settings on JobPrintTicket, then add OutputBin feature, and save XPS.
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

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        var document = new XpsDocument(inputPath);

        var jobTicket = new JobPrintTicket(
            new PageOutputColor(PageOutputColor.PageOutputColorOption.Grayscale(8, 8)),
            new JobOutputBin(new OutputBin.OutputBinOption(OutputBin.BinType.Sorter, new OutputBin.MediaSheetCapacity(250)))
        );

        document.JobPrintTicket = jobTicket;

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
