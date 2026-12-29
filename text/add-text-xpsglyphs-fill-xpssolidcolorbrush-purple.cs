// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, fill with XpsSolidColorBrush purple, then save XPS file.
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

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Create a purple solid color brush
        XpsSolidColorBrush purpleBrush = document.CreateSolidColorBrush(Color.Purple);

        // Create a font (Times New Roman, regular)
        XpsFont font = document.CreateFont("Times New Roman", FontStyle.Regular);

        // Create glyphs with the text "Hello, XPS!"
        XpsGlyphs glyphs = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello, XPS!");

        // Apply the purple brush as fill
        glyphs.Fill = purpleBrush;

        // Add the glyphs to the canvas
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
