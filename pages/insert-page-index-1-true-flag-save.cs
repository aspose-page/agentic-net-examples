// Title: Insert a page at index 1 with true flag
// Description: Create a new XpsDocument, insert a page at index 1 with true flag, save the XPS file, and then dispose of the document.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";
        using (var document = new XpsDocument())
        {
            document.InsertPage(1, true);
            document.Save(outputPath);
        }
        Console.WriteLine($"Saved {outputPath}");
    }
}
