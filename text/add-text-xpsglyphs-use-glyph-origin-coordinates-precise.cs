// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, then use glyph origin coordinates for precise placement, and save XPS file.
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
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Create a solid color brush for the text
        var brush = document.CreateSolidColorBrush(Color.DarkBlue);

        // Create a font (Arial, regular)
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs with precise origin coordinates (e.g., X=100, Y=200)
        var glyphs = document.CreateGlyphs(font, 24f, 100f, 200f, "Hello, Aspose!");

        // Assign the brush to the glyphs
        glyphs.Fill = brush;

        // Add the glyphs to the active page
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        // Confirmation message
        Console.WriteLine($"Saved {outputPath}");
    }
}
