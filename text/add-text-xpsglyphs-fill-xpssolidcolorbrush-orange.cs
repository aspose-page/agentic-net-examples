// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, fill with XpsSolidColorBrush orange, then save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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

        XpsSolidColorBrush orangeBrush = document.CreateSolidColorBrush(Color.Orange);
        XpsGlyphs glyphs = document.CreateGlyphs("Arial", 48f, FontStyle.Regular, 100f, 100f, "Hello, XPS!");
        glyphs.Fill = orangeBrush;

        document.Add(glyphs);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
