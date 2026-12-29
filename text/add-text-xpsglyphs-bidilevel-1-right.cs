// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, set BidiLevel to 1 for right‑to‑left script, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Add a page (default size) and activate it
        var page = document.AddPage();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Create a solid black brush for the text fill
        var brush = document.CreateSolidColorBrush(Color.Black);

        // Create glyphs with Arabic/Hebrew style text (example) and set right-to-left direction
        var glyphs = document.CreateGlyphs(
            "Arial",               // font family
            24f,                   // font size
            FontStyle.Regular,    // font style
            100f,                  // origin X
            100f,                  // origin Y
            "שלום"                // sample right‑to‑left text
        );

        // Apply the brush and set BidiLevel to 1 for RTL
        glyphs.Fill = brush;
        glyphs.BidiLevel = 1;

        // Add the glyphs to the canvas
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
