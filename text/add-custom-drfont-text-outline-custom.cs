// Title: Add custom DrFont text
// Description: Create a PsDocument, add custom DrFont text, outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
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

        // Create save options (default A4 page size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS file
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a new PS document with the stream and options
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page (A4 size in points)
            document.OpenPage(595f, 842f);

            // Fetch a custom font (ensure the font is installed or placed in a custom fonts folder)
            DrFont drFont = ExternalFontCache.FetchDrFont("Palatino Linotype", 48f, FontStyle.Regular);

            // Fill text using the custom DrFont
            string fillText = "Custom Font Fill";
            document.FillText(fillText, drFont, 50f, 100f);

            // Outline text using the same custom DrFont
            string outlineText = "Custom Font Outline";
            document.OutlineText(outlineText, drFont, 50f, 200f);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
