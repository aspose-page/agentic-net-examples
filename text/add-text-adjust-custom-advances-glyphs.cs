// Title: Add text
// Description: Create a PsDocument, add text, then adjust custom advances for glyphs, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "custom_advances.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create a new single‑page PS document
        PsDocument document = new PsDocument(outputPath, options);

        // Open the first (and only) page
        document.OpenPage();

        // Define the text and custom advances (in points)
        string text = "HELLO";
        float[] advances = new float[] { 0f, 20f, 15f, 25f, 10f }; // advance after each glyph

        // Starting position
        float startX = 50f;
        float startY = 100f;

        // Create a system font
        Font font = new Font("Times New Roman", 48f, FontStyle.Bold);

        // Move to the starting point
        document.Translate(startX, startY);

        // Draw each glyph with the specified advance
        for (int i = 0; i < text.Length; i++)
        {
            // Draw the current character at the current origin (0,0)
            document.FillText(text[i].ToString(), font, 0f, 0f);

            // Advance to the next position using the custom advance value
            // (skip advance after the last glyph)
            if (i < advances.Length - 1)
            {
                document.Translate(advances[i + 1], 0f);
            }
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
