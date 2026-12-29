// Title: Copy each available page print ticket onto a new XPS page
// Description: Load an XPS file, copy each available page print ticket onto a new XPS page, and save separate XPS documents.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        var sourceDoc = new XpsDocument(inputPath);
        int pageCount = sourceDoc.PageCount;

        for (int i = 1; i <= pageCount; i++)
        {
            var sourcePage = sourceDoc.SelectActivePage(i);
            float width = sourcePage.Width;
            float height = sourcePage.Height;

            var ticket = sourceDoc.GetPagePrintTicket(1, i);

            var newDoc = new XpsDocument();
            newDoc.AddPage(width, height, true);

            if (ticket != null)
            {
                newDoc.SetPagePrintTicket(1, 1, ticket);
            }

            string outputPath = $"page_{i}.xps";
            newDoc.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
