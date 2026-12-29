// Title: Set page size A4 using PsSaveOptions
// Description: Create a PsDocument, set page size A4 using PsSaveOptions, add system font text, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options with A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create output stream for the PS document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a single‑page PS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Open the page
            document.OpenPage();

            // Prepare system font
            string text = "Hello, Aspose!";
            Font font = new Font("Times New Roman", 48, FontStyle.Bold);

            // Add text at position (100, 200)
            document.FillText(text, font, 100, 200);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
