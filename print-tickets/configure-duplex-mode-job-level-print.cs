// Title: Configure duplex mode on its job-level print ticket
// Description: Load an XPS file, configure duplex mode on its job-level print ticket, and save the XPS document.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Configure duplex mode on the job-level print ticket
        var duplexFeature = new JobDuplexAllDocumentsContiguously(
            Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic));

        document.JobPrintTicket = new JobPrintTicket(duplexFeature);

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
