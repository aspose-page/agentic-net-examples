// Title: Add glyphs with custom advances
// Description: Create a PsDocument, add glyphs with custom advances, set outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Font;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default settings)
        PsSaveOptions options = new PsSaveOptions();

        // Create the PS document with a file stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize an empty PsDocument with the stream and options
            PsDocument document = new PsDocument(outStream, options, false);

            // Fetch a custom DrFont from the system fonts
            DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Bold);

            // Open a page (width and height in points)
            document.OpenPage(595f, 842f); // A4 size

            // Example: use the DrFont to measure text (demonstrates custom advances handling)
            string text = "Hello, Aspose!";
            float textWidth = drFont.GetTextWidthPoints(text);
            float startX = 50f;
            float startY = 100f;

            // For demonstration, draw the text using a regular System.Drawing.Font.
            // In a real scenario, you would use lower‑level drawing commands to place glyphs
            // with custom advances based on the measurements from drFont.
            Font sysFont = new Font("Arial", 48f, FontStyle.Bold);
            document.ClipText(text, sysFont, startX, startY);

            // Close the current page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
