// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, set BidiLevel to 1 for right‑to‑left script, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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

        // Create a solid black brush for the text
        var blackBrush = document.CreateSolidColorBrush(Color.Black);

        // Create a font (using a common font family)
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs with right-to-left direction (BidiLevel = 1)
        var glyphs = document.CreateGlyphs(
            font,          // font resource
            24f,           // font size
            100f,          // origin X
            100f,          // origin Y
            ""             // language (optional)
        );

        glyphs.Fill = blackBrush;
        glyphs.BidiLevel = 1;

        // Add the glyphs to the active page
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
