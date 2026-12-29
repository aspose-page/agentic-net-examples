// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, then apply underline font styling, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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

        // Create a font with underline style
        XpsFont font = document.CreateFont("Arial", FontStyle.Underline);

        // Create glyphs (text) using the font, size, position, and string
        XpsGlyphs glyphs = document.CreateGlyphs(font, 24f, 100f, 100f, "Underlined Text");

        // Set the fill brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Black);

        // Add the glyphs to the active page
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
