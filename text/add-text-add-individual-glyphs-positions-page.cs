// Title: Add text
// Description: Create an XpsDocument, add text, then add individual glyphs with positions on a new page, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Add a new page and make it the active page
        document.AddPage(true);

        // Create a solid color brush for the text
        var brush = document.CreateSolidColorBrush(Color.Black);

        // Create a font
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // First glyphs element
        var glyphs1 = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello, Aspose!");
        glyphs1.Fill = brush;
        document.Add(glyphs1);

        // Second glyphs element at a different position
        var glyphs2 = document.CreateGlyphs(font, 24f, 100f, 150f, "Second line of text");
        glyphs2.Fill = brush;
        document.Add(glyphs2);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
