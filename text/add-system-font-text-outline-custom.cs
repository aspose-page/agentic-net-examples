// Title: Add system font text
// Description: Create a PsDocument, add system font text, outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.Font;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            // Add text using a system font
            var sysFont = new Font("Times New Roman", 48, FontStyle.Bold);
            document.FillText("System Font Text", sysFont, 50, 100);

            // Outline text using a custom DrFont
            DrFont drFont = ExternalFontCache.FetchDrFont("Palatino Linotype", 48, FontStyle.Regular);
            document.OutlineText("Custom Font Outline", drFont, 50, 200);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
