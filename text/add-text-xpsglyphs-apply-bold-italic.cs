// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, apply bold and italic font styling, then save XPS file.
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

        // Create glyphs with bold and italic styling
        var glyphs = document.CreateGlyphs(
            "Arial",                // font family
            24f,                    // font size (em size)
            FontStyle.Bold | FontStyle.Italic, // style
            100f,                   // origin X
            100f,                   // origin Y
            "Bold Italic Text");    // text

        // Set the fill brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Black);

        // Add a canvas to the active page and place the glyphs on it
        var canvas = document.AddCanvas();
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
