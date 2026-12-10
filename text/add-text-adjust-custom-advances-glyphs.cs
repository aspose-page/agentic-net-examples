// Title: Add text
// Description: Create a PsDocument, add text, then adjust custom advances for glyphs, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4)
        PsSaveOptions options = new PsSaveOptions();

        // Create PS document writing to a file stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // The third parameter indicates whether the document is multi‑paged; false for single page
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (default size)
            document.OpenPage();

            // Text to render
            string text = "Hello";

            // System font
            Font font = new Font("Arial", 48, FontStyle.Bold);

            // Starting position
            float x = 50f;
            float y = 200f;

            // Custom advances for each glyph (in points)
            float[] advances = { 30f, 45f, 40f, 50f, 35f };

            for (int i = 0; i < text.Length; i++)
            {
                // Render single character
                document.FillText(text[i].ToString(), font, x, y);

                // Move x by custom advance for next glyph
                x += advances[i];
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
