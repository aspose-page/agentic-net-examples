// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, use glyph origin coordinates for placement, and save XPS output.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        // Create a new XPS document with a default page
        XpsDocument document = new XpsDocument();
        XpsPage page = document.Page;

        // Optionally set page size (in points)
        page.Width = 600;
        page.Height = 800;

        // Create a font resource
        XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

        // Create glyphs with specified origin coordinates
        XpsGlyphs glyphs = document.CreateGlyphs(font, 36f, 100f, 200f, "Hello, XPS!");

        // Set fill brush for the text
        glyphs.Fill = document.CreateSolidColorBrush(Color.DarkGreen);

        // Add the glyphs to a canvas on the page
        XpsCanvas canvas = document.AddCanvas();
        canvas.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
