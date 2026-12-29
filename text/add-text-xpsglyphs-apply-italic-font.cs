// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, apply italic font styling, then save XPS document.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, font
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

        // Create an italic font
        XpsFont italicFont = document.CreateFont("Times New Roman", FontStyle.Italic);

        // Create glyphs with the italic font
        XpsGlyphs glyphs = document.CreateGlyphs(
            italicFont,          // font
            24f,                 // font size (em size)
            100f,                // origin X
            100f,                // origin Y
            "Italic Text");      // text to display

        // Apply a solid black brush to the glyphs
        glyphs.Fill = document.CreateSolidColorBrush(Color.Black);

        // Add the glyphs to the document (active page)
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
