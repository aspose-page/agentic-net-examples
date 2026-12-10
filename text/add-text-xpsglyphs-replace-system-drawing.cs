// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, replace System.Drawing.FontStyle with FontStyle on Linux, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";

        var document = new XpsDocument();

        // Create a solid color brush for the text
        var blackBrush = document.CreateSolidColorBrush(Color.Black);

        // Create a font
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs with text "Hello, XPS!"
        var glyphs = document.CreateGlyphs(font, 100f, 100f, 24f, "Hello, XPS!");

        // Set properties
        glyphs.Fill = blackBrush;

        // Add glyphs to the document (active page)
        document.Add(glyphs);

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
