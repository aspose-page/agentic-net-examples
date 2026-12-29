// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, use glyph origin coordinates for initial placement, then change to different point, and save XPS out…
// Prompt: Create an XpsDocument, add text using XpsGlyphs, use glyph origin coordinates for initial placement, then change to different point, and save XPS output.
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

        // Create a TrueType font resource (using a common system font)
        XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

        // Add glyphs with initial origin coordinates (50, 100)
        XpsGlyphs glyphs = document.AddGlyphs(
            font,
            24f,          // font rendering size
            50f,          // originX
            100f,         // originY
            "Hello, XPS!"
        );

        // Set a solid color brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Red);

        // Change the glyph origin to a different point (200, 300)
        glyphs.OriginX = 200f;
        glyphs.OriginY = 300f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
