// Title: Add custom DrFont text
// Description: Create a PsDocument, add custom DrFont text, fill default color, and save PS file.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Font;
using Aspose.Page;

class Program
{
    static void Main()
    {
        string outputPath = "custom_font_output.ps";

        // Prepare save options and add a fonts folder (if you have custom fonts)
        PsSaveOptions options = new PsSaveOptions();
        options.AdditionalFontsFolders = new string[] { "data" };

        // Create the PS document writing to a file stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (A4 size in points)
            document.OpenPage(595, 842);

            // Fetch a custom DrFont (using a system font name as example)
            DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Regular);

            // Fill text with the custom font using default color (black)
            string text = "Hello Aspose";
            document.FillText(text, drFont, 50f, 100f);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
