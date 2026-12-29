// Title: On macOS
// Description: Create an XpsDocument on macOS, replace System.Drawing.FontStyle with FontStyle, add text, and save XPS file.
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
using Aspose.Page;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Create a solid color brush for the text
        var brush = document.CreateSolidColorBrush(Color.Blue);

        // Create glyphs (text) with Aspose.Page.FontStyle instead of System.Drawing.FontStyle
        var glyphs = document.CreateGlyphs(
            "Arial",                // font family
            24f,                    // font size
            FontStyle.Regular,      // font style (Aspose.Page.FontStyle)
            100f,                   // origin X
            100f,                   // origin Y
            "Hello, Aspose!"        // text
        );

        // Apply the brush to the glyphs
        glyphs.Fill = brush;

        // Add the glyphs to the document's active page
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        // Confirmation message
        Console.WriteLine($"Saved {outputPath}");
    }
}
