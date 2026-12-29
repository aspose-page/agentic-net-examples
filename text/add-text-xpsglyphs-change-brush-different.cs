// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, then change brush to a different color, and save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, brush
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
        var document = new XpsDocument();

        // Ensure there is at least one page
        document.AddPage();

        // Create a canvas on the active page
        var canvas = document.AddCanvas();

        // Create a red solid color brush
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Create a font
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Add text with red brush
        var glyphsRed = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello, Red!");
        glyphsRed.Fill = redBrush;
        canvas.Add(glyphsRed);

        // Change brush to blue and add another text
        var blueBrush = document.CreateSolidColorBrush(Color.Blue);
        var glyphsBlue = document.CreateGlyphs(font, 24f, 100f, 150f, "Hello, Blue!");
        glyphsBlue.Fill = blueBrush;
        canvas.Add(glyphsBlue);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
