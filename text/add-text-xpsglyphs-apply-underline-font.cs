// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, apply underline font styling, then save XPS file.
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
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Create underlined glyphs
        var glyphs = document.CreateGlyphs(
            "Underlined Text",          // text
            24f,                        // font size
            FontStyle.Underline,        // underline style
            100f,                       // origin X
            100f,                       // origin Y
            "Arial");                   // font family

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
