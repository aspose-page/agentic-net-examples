// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, keep default BidiLevel (0), then save XPS document.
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a font resource
        XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs (text) using the font
        XpsGlyphs glyphs = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello, XPS!");

        // Add the glyphs to a canvas on the page
        XpsCanvas canvas = document.AddCanvas();
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
