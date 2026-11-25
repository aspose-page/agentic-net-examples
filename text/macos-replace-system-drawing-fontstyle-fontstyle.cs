// Title: On macOS
// Description: Create an XpsDocument on macOS, replace System.Drawing.FontStyle with FontStyle, add text, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document (default page is added)
        var document = new XpsDocument();

        // Create a font (Arial, regular style)
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs with the font, size 48, positioned at (100,100), displaying the text
        var glyphs = document.CreateGlyphs(font, 48f, 100f, 100f, "Hello, XPS!");

        // Set the fill brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Add the glyphs to the document's active page
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
