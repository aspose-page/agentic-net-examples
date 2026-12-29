// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, fill with XpsSolidColorBrush red, and save XPS file.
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a red solid color brush
        XpsSolidColorBrush redBrush = document.CreateSolidColorBrush(Color.Red);

        // Create a font (Arial, regular)
        XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs (text) with the font, size, position, and content
        XpsGlyphs glyphs = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello, World!");

        // Set the fill brush to red
        glyphs.Fill = redBrush;

        // Add the glyphs to the document (active page)
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
