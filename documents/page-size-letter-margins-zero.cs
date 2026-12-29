// Title: Set page size to Letter
// Description: Create a PS document, set page size to Letter, set margins zero, and save as PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options with zero margins
        PsSaveOptions options = new PsSaveOptions();
        options.Margins = new Margins(0, 0, 0, 0);

        // Create output stream for the PS file
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a single‑page PS document (multiPaged = false)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open the page with Letter size (612 x 792 points)
            document.OpenPage(612f, 792f);

            // Close the page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
