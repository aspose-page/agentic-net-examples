// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, then apply combined FontStyle.Bold, Italic, and Underline, and save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create glyphs with combined Bold, Italic, and Underline styles
        var glyphs = document.CreateGlyphs(
            "Bold Italic Underline",          // text
            24f,                              // font size
            FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, // combined style
            50f,                              // origin X
            100f,                             // origin Y
            "en-us");                         // language

        // Set the fill brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Black);

        // Add the glyphs to the document (active page)
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        // Confirmation message
        Console.WriteLine($"Saved {outputPath}");
    }
}
