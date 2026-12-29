// Title: Retrieve page 2 print ticket via GetPagePrintTicket
// Description: Load an XPS document, retrieve page 2 print ticket via GetPagePrintTicket, modify its PageOrientation, reattach, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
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

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Retrieve the print ticket for page 2 of document 1
        PagePrintTicket ticket = document.GetPagePrintTicket(1, 2);

        // Create a new PageOrientation feature (e.g., Landscape)
        PageOrientation orientation = new PageOrientation(
            Aspose.Page.XPS.XpsMetadata.PageOrientation.PageOrientationOption.Landscape);

        // Add the orientation to the print ticket
        ticket.Add(new IPagePrintTicketItem[] { orientation });

        // Reattach the modified print ticket to the page
        document.SetPagePrintTicket(1, 2, ticket);

        // Save the modified XPS document
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
