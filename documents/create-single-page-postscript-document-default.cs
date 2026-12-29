// Title: Create a single‑page PostScript document with default settings
// Description: Create a single‑page PostScript document with default settings and save it as a PS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, postscript, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create default save options
            PsSaveOptions options = new PsSaveOptions();

            // Single‑page document (multiPaged = false)
            bool multiPaged = false;

            // Create the PS document with the stream, options and paging flag
            PsDocument document = new PsDocument(outPsStream, options, multiPaged);

            // Open a page with default A4 size (595 x 842 points)
            document.OpenPage(595f, 842f);

            // Close the page
            document.ClosePage();

            // Save the document to the provided stream
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
