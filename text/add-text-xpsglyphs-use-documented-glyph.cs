// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, use documented glyph origin coordinates, then save XPS document.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        document.AddPage(true);

        // Create a solid color brush for the text
        var brush = document.CreateSolidColorBrush(Color.Blue);

        // Create glyphs: text, font size, style, origin X, origin Y, font family
        var glyphs = document.CreateGlyphs("Hello, Aspose!", 24f, FontStyle.Regular, 100f, 100f, "Arial");
        glyphs.Fill = brush;

        // Add glyphs to the document (to the active page)
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
