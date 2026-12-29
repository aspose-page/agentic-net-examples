// Title: Create a fresh XpsDocument
// Description: Create a fresh XpsDocument, add a page with InsertPage, then add another page with true flag, save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document (has a default page)
        XpsDocument document = new XpsDocument();

        // Insert a new page after the default page (index 1), do not activate it
        document.InsertPage(1, false);

        // Insert another page after the previously inserted page (index 2) and activate it
        document.InsertPage(2, true);

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
