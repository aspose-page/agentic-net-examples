// Title: With an italic font
// Description: Create an XPS document with an italic font, add glyph text, and save the XPS file locally.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, font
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

        // Create an italic TrueType font (using a common font family)
        var italicFont = document.CreateFont("Times New Roman", FontStyle.Italic);

        // Create glyphs with the italic font
        var glyphs = document.CreateGlyphs(italicFont, 48f, 100f, 100f, "Italic Text");

        // Set a solid color brush for the glyphs
        glyphs.Fill = document.CreateSolidColorBrush(Color.Black);

        // Add a canvas to the active page and place the glyphs on it
        var canvas = document.AddCanvas();
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "italic_text.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
