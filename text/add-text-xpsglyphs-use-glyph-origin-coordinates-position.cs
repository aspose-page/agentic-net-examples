// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, then use glyph origin coordinates to position text, and save XPS document.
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

        // Create a font (Arial, regular)
        XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

        // Text to render and its properties
        string text = "Hello, Aspose!";
        float fontSize = 24f;
        float originX = 100f; // X coordinate of the glyph origin
        float originY = 200f; // Y coordinate of the glyph origin

        // Create glyphs positioned at the specified origin
        XpsGlyphs glyphs = document.CreateGlyphs(font, fontSize, originX, originY, text);

        // Set the fill brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Add the glyphs to the active page of the document
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
