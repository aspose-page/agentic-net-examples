// Title: Add glyphs with custom advances
// Description: Create a PsDocument, add glyphs with custom advances, set outline using custom DrFont, and save PS file.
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

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Initialize a new PostScript document with the output file and options
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page (default size)
        document.OpenPage();

        // Fetch a custom font (ensure the font is available on the system)
        DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Regular);

        // Text to render
        string text = "Hello";

        // Starting position
        float x = 50f;
        float y = 200f;

        // Outline each character with custom advances based on the font's character width
        foreach (char c in text)
        {
            // Get the advance width for the character in points
            float advance = drFont.GetCharWidthPoints(c);

            // Outline the character using the custom DrFont and a blue pen
            document.OutlineText(c.ToString(), drFont, x, y, new Pen(Color.Blue, 1));

            // Move to the next character position (add a small extra spacing)
            x += advance + 2f;
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
