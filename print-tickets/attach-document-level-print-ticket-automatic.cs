// Title: Attach a document-level print ticket with automatic input-bin selection
// Description: Load an XPS file, attach a document-level print ticket with automatic input-bin selection, and save the XPS file.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output_with_ticket.xps";

        // Load the existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Create a document-level print ticket with automatic input-bin selection
        var documentInputBin = new DocumentInputBin(new InputBin.IInputBinItem[] { InputBin.InputBinOption.AutoSelect });
        var documentPrintTicket = new DocumentPrintTicket(new IDocumentPrintTicketItem[] { documentInputBin });

        // Attach the print ticket to the first document (index is 1‑based)
        document.SetDocumentPrintTicket(1, documentPrintTicket);

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
