// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, fill with XpsSolidColorBrush blue, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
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

        // Create a solid blue brush
        XpsSolidColorBrush blueBrush = document.CreateSolidColorBrush(Color.Blue);

        // Create glyphs for the text "Hello World" using Arial, size 48, at position (100,100)
        XpsGlyphs glyphs = document.CreateGlyphs(
            "Arial",               // font family
            48f,                   // font size
            FontStyle.Regular,    // font style
            100f,                  // origin X
            100f,                  // origin Y
            "Hello World");       // text

        // Apply the blue fill brush to the glyphs
        glyphs.Fill = blueBrush;

        // Add the glyphs to the document (to the active page)
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
