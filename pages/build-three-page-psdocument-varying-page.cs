// Title: Build a three‑page PsDocument with varying page sizes
// Description: Build a three‑page PsDocument with varying page sizes, close each page, and save to a file.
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();

            // Create a PS document that will contain 3 pages
            PsDocument document = new PsDocument(outStream, options, 3);

            // Page 1: A4 portrait (595 x 842 points)
            document.OpenPage(595f, 842f);
            document.ClosePage();

            // Page 2: A4 landscape (842 x 595 points)
            document.OpenPage(842f, 595f);
            document.ClosePage();

            // Page 3: Square page (400 x 400 points)
            document.OpenPage(400f, 400f);
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
