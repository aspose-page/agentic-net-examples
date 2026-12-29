// Title: Add multiple pages
// Description: Create a PsDocument, add multiple pages, each with custom DrFont text, close pages, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create a PS document with 2 pages
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, 2);

            // First page (default size)
            document.OpenPage();

            // Fetch a custom font (e.g., Arial, 48pt, bold)
            DrFont drFont = ExternalFontCache.FetchDrFont("Arial", 48f, FontStyle.Bold);
            document.FillText("First page text", drFont, 50f, 100f);

            // Close first page
            document.ClosePage();

            // Second page with custom size
            document.OpenPage(400f, 700f);

            // Use the same custom font for second page
            document.FillText("Second page text", drFont, 50f, 100f);

            // Close second page
            document.ClosePage();

            // Save the PS document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
