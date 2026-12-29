// Title: Add text on first page with red brush
// Description: Create an XpsDocument, add text on first page with red brush, add second page text with green brush, and save XPS document.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, page, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document (default page is created)
        var document = new XpsDocument();

        // Add text to the first (default) page with a red solid color brush
        var glyphs1 = document.AddGlyphs("Arial", 24f, FontStyle.Regular, 100f, 100f, "First page text");
        glyphs1.Fill = document.CreateSolidColorBrush(Color.Red);

        // Add a second page
        var secondPage = document.AddPage(true); // true = isDocument (default behavior)

        // Add text to the second page with a green solid color brush
        var glyphs2 = document.AddGlyphs("Arial", 24f, FontStyle.Regular, 100f, 100f, "Second page text");
        glyphs2.Fill = document.CreateSolidColorBrush(Color.Green);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
