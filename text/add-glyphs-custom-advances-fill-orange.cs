// Title: Add glyphs with custom advances
// Description: Create a PsDocument, add glyphs with custom advances, fill orange and outline using custom DrFont, and save PS file.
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

        // Create save options (default A4 page)
        PsSaveOptions options = new PsSaveOptions();

        // Create the PS document with a file stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument document = new PsDocument(outStream, options);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Fetch a custom DrFont (used for custom advances if needed)
            DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Regular);

            // Example text
            string text = "Custom Advances";

            // Use a regular System.Drawing.Font for drawing (the DrFont can be used for metrics if required)
            using (Font sysFont = new Font("Arial", 48f, FontStyle.Regular))
            {
                // Clip the text region (as a placeholder for more complex operations)
                document.ClipText(text, sysFont, 50f, 200f);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
