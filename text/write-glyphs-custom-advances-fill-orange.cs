// Title: Write glyphs with custom advances
// Description: Create a PsDocument, write glyphs with custom advances, fill orange and outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Font;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default)
        PsSaveOptions options = new PsSaveOptions();

        // Create a PostScript document
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page (size can be adjusted as needed)
        document.OpenPage(600f, 800f);

        // Fetch a custom font (DrFont)
        DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Regular);

        // Text and custom advances (in points)
        string text = "HELLO";
        float[] advances = { 0f, 20f, 30f, 25f, 35f }; // advance after each glyph
        float startX = 50f;
        float startY = 500f;
        float currentX = startX;

        // Brushes and pen for fill and stroke
        SolidBrush fillBrush = new SolidBrush(Color.Orange);
        Pen outlinePen = new Pen(Color.Blue, 2f);

        // Write each glyph with custom advance
        for (int i = 0; i < text.Length; i++)
        {
            string ch = text[i].ToString();
            document.FillAndStrokeText(ch, drFont, currentX, startY, fillBrush, outlinePen);
            currentX += advances[i];
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
