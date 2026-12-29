// Title: Create a multi‑page PS document
// Description: Create a multi‑page PS document, add pages of varying sizes, call ClosePage() after each, and save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
            PsSaveOptions options = new PsSaveOptions();
            // Create a multi‑page PS document with 3 pages (pages will be opened explicitly)
            PsDocument document = new PsDocument(outPsStream, options, 3);

            // First page with size 600 x 800 points
            document.OpenPage(600f, 800f);
            document.ClosePage();

            // Second page with size 400 x 600 points
            document.OpenPage(400f, 600f);
            document.ClosePage();

            // Third page with size 300 x 300 points
            document.OpenPage(300f, 300f);
            document.ClosePage();

            // Save the PS document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
