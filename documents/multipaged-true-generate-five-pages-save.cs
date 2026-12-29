// Title: With multiPaged set to true
// Description: Create a PS document with multiPaged set to true, generate five pages, and save as multi‑page PS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default settings)
            PsSaveOptions options = new PsSaveOptions();

            // Create a multi‑paged PS document (first page is opened automatically)
            PsDocument document = new PsDocument(outPsStream, options, true);

            // Close the first page
            document.ClosePage();

            // Add additional pages (total 5 pages)
            for (int i = 2; i <= 5; i++)
            {
                document.OpenPage();   // open a new page with default size
                // (optional content could be added here)
                document.ClosePage();  // close the current page
            }

            // Save the PS document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
