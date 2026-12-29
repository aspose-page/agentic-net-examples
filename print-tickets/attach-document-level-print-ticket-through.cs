// Title: Attach a document-level print ticket through SetDocumentPrintTicket
// Description: Load an XPS file, attach a document-level print ticket through SetDocumentPrintTicket, and save updated XPS output.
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
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Create an empty document-level print ticket
        DocumentPrintTicket printTicket = new DocumentPrintTicket(new IDocumentPrintTicketItem[0]);

        // Attach the print ticket to the first document (index is 1-based)
        document.SetDocumentPrintTicket(1, printTicket);

        // Save the updated XPS document
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
