// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, use System.Drawing.Color for brush, and save XPS file.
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
        var document = new XpsDocument();
        document.AddPage();

        var brush = document.CreateSolidColorBrush(Color.Blue);
        var font = document.CreateFont("Arial", FontStyle.Regular);
        var glyphs = document.CreateGlyphs(font, 100f, 100f, 24f, "Hello, Aspose!");

        glyphs.Fill = brush;
        document.Add(glyphs);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
