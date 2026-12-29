// Title: Add a second page
// Description: Create an XPS document, add a second page, place text with a different brush, and save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, page, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default first page)
        var document = new XpsDocument();

        // Add text to the first page
        var canvas1 = document.AddCanvas();
        var brush1 = document.CreateSolidColorBrush(Color.Blue);
        var glyphs1 = canvas1.AddGlyphs("Arial", 24f, FontStyle.Regular, 100f, 100f, "First page text");
        glyphs1.Fill = brush1;

        // Add a second page
        document.AddPage(true);
        document.SelectActivePage(1); // make the second page active

        // Add text to the second page with a different brush
        var canvas2 = document.AddCanvas();
        var brush2 = document.CreateSolidColorBrush(Color.Red);
        var glyphs2 = canvas2.AddGlyphs("Arial", 24f, FontStyle.Regular, 100f, 100f, "Second page text");
        glyphs2.Fill = brush2;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
