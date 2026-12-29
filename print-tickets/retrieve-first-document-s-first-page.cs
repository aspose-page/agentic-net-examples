// Title: Retrieve the first document's first-page print ticket
// Description: Load an XPS file, retrieve the first document's first-page print ticket, attach it to a new XPS page, and save XPS output.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/feature-list/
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

        // Load the source XPS document
        XpsDocument sourceDoc = new XpsDocument(inputPath);

        // Retrieve the first document's first page print ticket (1‑based indexes)
        PagePrintTicket ticket = sourceDoc.GetPagePrintTicket(1, 1);

        // Create a new XPS document and add a page
        XpsDocument newDoc = new XpsDocument();
        newDoc.AddPage(true); // adds and activates the page

        // Attach the retrieved print ticket to the new page
        newDoc.SetPagePrintTicket(1, 1, ticket);

        // Save the new XPS document
        newDoc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
