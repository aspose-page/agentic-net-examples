// Title: Set duplex mode on JobPrintTicket
// Description: Load an XPS document, set duplex mode on JobPrintTicket, attach the ticket, and save the XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        // Load existing XPS document
        string inputPath = Path.Combine("data", "sample.xps");
        XpsDocument document = new XpsDocument(inputPath);

        // Create a duplex option (automatic) and the corresponding job feature
        var duplexOption = Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic);
        var duplexFeature = new JobDuplexAllDocumentsContiguously(duplexOption);

        // Build the job print ticket with the duplex feature
        JobPrintTicket jobTicket = new JobPrintTicket(duplexFeature);

        // Attach the ticket to the document
        document.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
