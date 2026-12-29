// Title: Initialize an XpsDocument
// Description: Initialize an XpsDocument, insert a page at index 1, save the XPS output, and then dispose of the document.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";
        using (var document = new XpsDocument())
        {
            // Insert a new page at index 1 (second position)
            document.InsertPage(1, true);
            document.Save(outputPath);
        }
        Console.WriteLine($"Saved {outputPath}");
    }
}
