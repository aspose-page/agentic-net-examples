// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, apply combined bold and italic font styling, then save XPS document.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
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

        // Add a page to the document (required before adding content)
        document.AddPage();

        // Create a font with combined Bold and Italic style
        var font = document.CreateFont("Times New Roman", FontStyle.Bold | FontStyle.Italic);

        // Create glyphs (text) using the font
        var glyphs = document.CreateGlyphs(font, 100f, 100f, 36f, "Hello, Bold Italic!");

        // Set the fill brush for the text
        var brush = document.CreateSolidColorBrush(Color.Black);
        glyphs.Fill = brush;

        // Add the glyphs to the active page
        document.Add(glyphs);

        // Save the XPS document
        const string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
