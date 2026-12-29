// Title: Add a page
// Description: Create a PsDocument, add a page, close it, add another page of larger size, and save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default settings (A4 page size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a PS document with one page already opened (single-page document)
            PsDocument document = new PsDocument(outStream, options, false);

            // Close the first (default-sized) page
            document.ClosePage();

            // Open a second page with a larger size (e.g., 800x1200 points)
            document.OpenPage(800f, 1200f);

            // Close the second page
            document.ClosePage();

            // Save the document to the output stream
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
