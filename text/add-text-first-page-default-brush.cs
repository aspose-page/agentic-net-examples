// Title: Add text on first page with default brush
// Description: Create an XpsDocument, add text on first page with default brush, set BidiLevel to 1 on second page, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, page, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";

        // Create a new XPS document (contains a default first page)
        var document = new XpsDocument();

        // Add text to the first page using the default solid color brush
        var blackBrush = document.CreateSolidColorBrush(Color.Black);
        var glyphsFirst = document.AddGlyphs("Arial", 12f, FontStyle.Regular, 100f, 100f, "First page text");
        glyphsFirst.Fill = blackBrush;

        // Add a second page
        document.AddPage(false);
        // Switch active page to the newly added second page (index 1)
        document.SelectActivePage(1);

        // Add text to the second page and set BidiLevel to 1
        var glyphsSecond = document.AddGlyphs("Arial", 12f, FontStyle.Regular, 100f, 100f, "Second page text");
        glyphsSecond.Fill = blackBrush;
        glyphsSecond.BidiLevel = 1;

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
