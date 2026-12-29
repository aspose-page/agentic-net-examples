// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, set BidiLevel to 1 and fill with red brush, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, brush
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

        // Create a font (Arial, regular)
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Create a solid red brush
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Create glyphs with the text, size, position, and font
        var glyphs = document.CreateGlyphs(font, 24f, 100f, 100f, "Sample Text");

        // Set right-to-left direction
        glyphs.BidiLevel = 1;

        // Apply the red fill brush
        glyphs.Fill = redBrush;

        // Add a canvas to the active page and place the glyphs on it
        var canvas = document.AddCanvas();
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
