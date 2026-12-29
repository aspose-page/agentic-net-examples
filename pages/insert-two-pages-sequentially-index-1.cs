// Title: Insert two pages sequentially at index 1 using InsertPage(1
// Description: Insert two pages sequentially at index 1 using InsertPage(1, true) twice, and persist the XPS file.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        XpsDocument document = new XpsDocument();

        // Insert two new pages sequentially at index 1
        document.InsertPage(1, true);
        document.InsertPage(1, true);

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);

        // Confirmation message
        Console.WriteLine($"Saved {outputPath}");
    }
}
