// Title: Add text
// Description: Create an XpsDocument, add text, then add individual glyphs with positions on a new page, and save XPS file.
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

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add first page and make it active
        document.AddPage(true);

        // Create a solid color brush for the text
        var blackBrush = document.CreateSolidColorBrush(Color.Black);

        // Add a line of text using a single XpsGlyphs element
        var lineGlyphs = document.CreateGlyphs("Arial", 36f, FontStyle.Regular, 50f, 100f, "Hello XPS");
        lineGlyphs.Fill = blackBrush;
        document.Add(lineGlyphs);

        // Add a new page and make it active
        document.AddPage(true);

        // Add individual glyphs with specific positions on the new page
        string text = "ABC";
        float x = 50f;
        float y = 100f;
        float spacing = 30f;

        foreach (char ch in text)
        {
            var glyph = document.CreateGlyphs("Arial", 36f, FontStyle.Regular, x, y, ch.ToString());
            glyph.Fill = blackBrush;
            document.Add(glyph);
            x += spacing;
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
