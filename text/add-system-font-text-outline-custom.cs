// Title: Add system font text
// Description: Create a PsDocument, add system font text, outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Initialize a single‑page PS document
        PsDocument document = new PsDocument(outputPath, options);

        // System font text (filled)
        Font sysFont = new Font("Times New Roman", 48, FontStyle.Bold);
        document.FillText("System Font Text", sysFont, 50, 100);

        // Custom font (DrFont) for outlining
        DrFont drFont = ExternalFontCache.FetchDrFont("Palatino Linotype", 48f, FontStyle.Regular);
        document.OutlineText("Custom Font Outline", drFont, 50, 200);

        // Finish the page and save
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
