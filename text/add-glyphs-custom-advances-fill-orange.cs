// Title: Add glyphs with custom advances
// Description: Create a PsDocument, add glyphs with custom advances, fill orange and outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "custom_glyphs.ps";

        // Create save options (default A4 page)
        PsSaveOptions options = new PsSaveOptions();

        // Initialize a new PostScript document
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page (optional, defaults to A4 if not called)
        document.OpenPage(595f, 842f); // width and height in points (A4)

        // Fetch a custom font (ensure the font is available on the system)
        DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Regular);

        // Text to render and custom advances (in points)
        string text = "HELLO";
        float[] advances = { 30f, 40f, 35f, 45f, 30f }; // custom advance for each glyph

        float startX = 50f;
        float startY = 400f;
        float currentX = startX;

        // Render each glyph with its custom advance
        for (int i = 0; i < text.Length; i++)
        {
            string glyph = text[i].ToString();
            document.FillAndStrokeText(
                glyph,
                drFont,
                currentX,
                startY,
                new SolidBrush(Color.Orange),
                new Pen(Color.Blue, 2f));

            // Move to next position using custom advance
            currentX += advances[i];
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
