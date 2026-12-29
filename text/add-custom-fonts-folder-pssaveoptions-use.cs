// Title: Add a custom fonts folder to PsSaveOptions
// Description: Create a PsDocument, add a custom fonts folder to PsSaveOptions, use DrFont text, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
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
        // Path to custom fonts folder (ensure it exists or create it)
        string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "fonts");
        if (!Directory.Exists(fontsFolder))
        {
            Directory.CreateDirectory(fontsFolder);
        }

        // Create PS save options and add custom fonts folder
        PsSaveOptions options = new PsSaveOptions();
        options.AdditionalFontsFolders = new[] { fontsFolder };

        // Output PS file path
        string outputPath = "output.ps";

        // Create PS document with one page
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Text to write
            string text = "Hello Aspose!";
            float fontSize = 48f;

            // Fetch custom font (example uses Arial, replace with a font present in the custom folder if needed)
            DrFont drFont = ExternalFontCache.FetchDrFont("Arial", fontSize, FontStyle.Regular);

            // Fill text using the custom DrFont
            document.FillText(text, drFont, 50f, 100f);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
