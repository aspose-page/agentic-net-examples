// Title: Add text on two pages using different fill brushes
// Description: Create an XPS document, add text on two pages using different fill brushes, and save the XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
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

        // First page with blue text
        document.AddPage(true);
        var canvas1 = document.AddCanvas();
        var blueBrush = document.CreateSolidColorBrush(Color.Blue);
        var glyphs1 = document.CreateGlyphs("Arial", 36f, FontStyle.Regular, 100f, 100f, "First Page");
        glyphs1.Fill = blueBrush;
        canvas1.Add(glyphs1);

        // Second page with red text
        document.AddPage(true);
        var canvas2 = document.AddCanvas();
        var redBrush = document.CreateSolidColorBrush(Color.Red);
        var glyphs2 = document.CreateGlyphs("Times New Roman", 48f, FontStyle.Bold, 100f, 150f, "Second Page");
        glyphs2.Fill = redBrush;
        canvas2.Add(glyphs2);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
