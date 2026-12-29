// Title: Add glyph text
// Description: Create an XPS document, add glyph text, change its origin coordinates, and save the XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas on the active page
        XpsCanvas canvas = document.AddCanvas();

        // Create a font resource
        XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs with initial origin coordinates
        XpsGlyphs glyphs = document.CreateGlyphs(font, 24f, 100f, 200f, "Hello XPS!");

        // Change the origin coordinates
        glyphs.OriginX = 150f;
        glyphs.OriginY = 250f;

        // Set a solid color brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Add the glyphs to the canvas
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
