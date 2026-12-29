// Title: Set duplex mode on JobPrintTicket
// Description: Load an XPS file, set duplex mode on JobPrintTicket, then add InputBin feature, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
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

        // Set duplex mode on the job print ticket
        var duplexItem = new JobDuplexAllDocumentsContiguously(
            Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic));
        document.JobPrintTicket = new JobPrintTicket(duplexItem);

        // Add an InputBin feature to the job print ticket
        var inputBinItem = new JobInputBin(
            InputBin.InputBinOption.Manual.Clone()
                .Add(InputBin.BinType.SheetFeed, InputBin.FeedDirection.LongEdgeFirst));
        document.JobPrintTicket.Add(inputBinItem);

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
