// Title: Add multiple pages
// Description: Create a PsDocument, add multiple pages, place system font text on each page, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS file
        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 2‑page PS document
            PsDocument document = new PsDocument(outStream, options, 2);

            // Prepare a system font
            using (Font font = new Font("Arial", 36, FontStyle.Bold))
            {
                // First page (default size)
                document.OpenPage();
                document.FillText("Page 1", font, 100, 200);
                document.ClosePage();

                // Second page with custom size
                document.OpenPage(400, 600);
                document.FillText("Page 2", font, 100, 200);
                document.ClosePage();
            }

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
