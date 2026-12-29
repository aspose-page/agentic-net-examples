// Title: Add text
// Description: Create an XpsDocument, add text, then add individual glyphs with positions on same page, and save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, page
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

        // Create a solid black brush for text
        var blackBrush = document.CreateSolidColorBrush(Color.Black);

        // Create a font (Arial, regular)
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Add a line of text using a single XpsGlyphs element
        var glyphsLine = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello XPS");
        glyphsLine.Fill = blackBrush;
        document.Add(glyphsLine);

        // Add individual glyphs at specific positions
        var individualGlyphs = new (char ch, float x, float y)[]
        {
            ('A', 150f, 150f),
            ('B', 200f, 150f),
            ('C', 250f, 150f)
        };

        foreach (var (ch, x, y) in individualGlyphs)
        {
            var glyph = document.CreateGlyphs(font, 24f, x, y, ch.ToString());
            glyph.Fill = blackBrush;
            document.Add(glyph);
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
