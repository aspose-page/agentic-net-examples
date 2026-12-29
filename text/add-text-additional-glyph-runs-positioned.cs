// Title: Add text
// Description: Create an XPS document, add text and additional glyph runs positioned using custom advances, and save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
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

        // Create a solid black brush for the text
        var blackBrush = document.CreateSolidColorBrush(Color.Black);

        // Create a font (Arial, regular)
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // First glyph run: "Hello"
        var glyphs1 = document.CreateGlyphs(font, 24f, 0f, 0f, "Hello");
        glyphs1.Fill = blackBrush;
        document.Add(glyphs1);

        // Second glyph run: "World" positioned with a custom advance (offset on X axis)
        var glyphs2 = document.CreateGlyphs(font, 24f, 150f, 0f, "World");
        glyphs2.Fill = blackBrush;
        document.Add(glyphs2);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
