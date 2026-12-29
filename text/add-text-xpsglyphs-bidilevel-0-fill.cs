// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, set BidiLevel to 0 and fill with green brush, and save XPS file.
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

        var greenBrush = document.CreateSolidColorBrush(Color.Green);

        var glyphs = document.CreateGlyphs("Hello, Aspose!", 24f, FontStyle.Regular, 100f, 100f, "Arial");
        glyphs.BidiLevel = 0;
        glyphs.Fill = greenBrush;

        var canvas = document.AddCanvas();
        canvas.Add(glyphs);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
