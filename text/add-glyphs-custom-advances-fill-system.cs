// Title: Add glyphs with custom advances
// Description: Create a PsDocument, add glyphs with custom advances, set fill using System.Drawing.Color, and save PS file.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create a new PostScript document
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page (origin at 0,0)
        document.OpenPage(0, 0);

        // Set fill color using System.Drawing.Color
        document.SetPaint(new SolidBrush(Color.DarkGreen));

        // Text to render as individual glyphs
        string text = "Glyphs";
        Font font = new Font("Arial", 48, FontStyle.Bold);

        // Starting position
        float x = 50f;
        float y = 100f;

        // Custom advance between glyphs
        float advance = 35f;

        // Render each character with custom advance
        foreach (char ch in text)
        {
            document.FillText(ch.ToString(), font, x, y);
            x += advance;
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
