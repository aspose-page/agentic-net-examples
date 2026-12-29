// Title: Use a custom output stream to construct a multi‑page PsDocument
// Description: Use a custom output stream to construct a multi‑page PsDocument and persist it using PsSaveOptions.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "multi_page_output.ps";

        // Create output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 2‑page PS document using the stream, options, and page count
            PsDocument document = new PsDocument(outPsStream, options, 2);

            // First page (default size)
            document.OpenPage();
            // Add simple text to first page
            using (Font font = new Font("Arial", 24, FontStyle.Bold))
            {
                document.FillText("First Page", font, 100, 100);
            }
            document.ClosePage();

            // Second page with custom size
            document.OpenPage(400f, 700f);
            using (Font font = new Font("Times New Roman", 20, FontStyle.Italic))
            {
                document.FillText("Second Page", font, 50, 150);
            }
            document.ClosePage();

            // Persist the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
