// Title: Add multiple pages
// Description: Create a PsDocument, add multiple pages, each with glyphs having custom advances, close pages, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        string outputPath = "output.ps";

        // Create save options (default A4)
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Create output stream for the PS file
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a multipaged PS document (pages will be opened manually)
            PsDocument document = new PsDocument(outStream, saveOptions, true);

            // Define a font to use
            Font font = new Font("Times New Roman", 48, FontStyle.Bold);

            // First page (default size)
            document.OpenPage();
            AddTextWithCustomAdvances(document, font, 50, 200);
            document.ClosePage();

            // Second page with custom size
            document.OpenPage(400, 600);
            AddTextWithCustomAdvances(document, font, 30, 150);
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }

    static void AddTextWithCustomAdvances(PsDocument doc, Font font, float startX, float startY)
    {
        string text = "Hello";
        // Custom advances for each glyph (in points)
        float[] advances = { 20f, 30f, 25f, 35f, 40f };

        float x = startX;
        for (int i = 0; i < text.Length; i++)
        {
            string ch = text[i].ToString();
            doc.FillText(ch, font, x, startY);
            // Move x by the custom advance for next glyph
            x += advances[i];
        }
    }
}
