// Title: Place individual glyph runs at origins calculated from custom advances
// Description: Create an XPS document, place individual glyph runs at origins calculated from custom advances, and save the XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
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

        // Configure page size
        var page = document.Page;
        page.Width = 600;
        page.Height = 200;

        // Define text and custom advances
        string text = "Hello";
        float fontSize = 48f;
        string fontFamily = "Arial";
        FontStyle fontStyle = FontStyle.Regular;
        float originY = 100f;
        float[] advances = new float[] { 30f, 35f, 28f, 33f, 30f }; // custom advance for each character

        // Create a solid color brush for the glyphs
        var brush = document.CreateSolidColorBrush(Color.Blue);

        // Place each character at a calculated origin based on advances
        float currentX = 0f;
        for (int i = 0; i < text.Length; i++)
        {
            string ch = text[i].ToString();
            var glyphs = document.CreateGlyphs(ch, fontSize, fontStyle, currentX, originY, fontFamily);
            glyphs.Fill = brush;
            document.Add(glyphs);
            currentX += advances[i];
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
