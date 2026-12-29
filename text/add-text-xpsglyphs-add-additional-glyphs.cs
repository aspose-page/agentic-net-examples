// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, then add additional glyphs with custom positions, and save XPS output.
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
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // First set of glyphs
        var brush1 = document.CreateSolidColorBrush(Color.Blue);
        var glyphs1 = document.CreateGlyphs("Hello, World!", 24f, FontStyle.Regular, 100f, 100f, "Arial");
        glyphs1.Fill = brush1;
        document.Add(glyphs1);

        // Second set of glyphs with custom position and style
        var brush2 = document.CreateSolidColorBrush(Color.Red);
        var glyphs2 = document.CreateGlyphs("Custom Position", 18f, FontStyle.Bold, 200f, 200f, "Times New Roman");
        glyphs2.Fill = brush2;
        glyphs2.BidiLevel = 1; // example of right‑to‑left direction
        document.Add(glyphs2);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
