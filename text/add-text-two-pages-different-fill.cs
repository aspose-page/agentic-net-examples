// Title: Add text on two pages using different fill brushes
// Description: Create an XPS document, add text on two pages using different fill brushes, and save the XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // ---------- First page ----------
        // Add a page
        XpsPage page1 = document.AddPage(true);
        // Create a canvas and add it to the current page
        XpsCanvas canvas1 = document.AddCanvas();
        // Create a solid red brush
        XpsSolidColorBrush redBrush = document.CreateSolidColorBrush(Color.Red);
        // Create a font
        XpsFont font1 = document.CreateFont("Arial", FontStyle.Regular);
        // Create glyphs (text) and set its fill brush
        XpsGlyphs glyphs1 = document.CreateGlyphs(font1, 100, 100, 24, "Hello on Page 1");
        glyphs1.Fill = redBrush;
        // Add glyphs to the canvas
        canvas1.Add(glyphs1);

        // ---------- Second page ----------
        // Add another page
        XpsPage page2 = document.AddPage(true);
        // Create a canvas and add it to the current page
        XpsCanvas canvas2 = document.AddCanvas();
        // Create a solid blue brush
        XpsSolidColorBrush blueBrush = document.CreateSolidColorBrush(Color.Blue);
        // Create a bold font
        XpsFont font2 = document.CreateFont("Arial", FontStyle.Bold);
        // Create glyphs (text) and set its fill brush
        XpsGlyphs glyphs2 = document.CreateGlyphs(font2, 100, 150, 24, "Hello on Page 2");
        glyphs2.Fill = blueBrush;
        // Add glyphs to the canvas
        canvas2.Add(glyphs2);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
