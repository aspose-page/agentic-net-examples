// Title: Add a page
// Description: Create a PsDocument, add a page, close it, add another page of different size, and persist file.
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
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a multi-page PS document
            PsDocument document = new PsDocument(outPsStream, options, true);

            // First page with default size (A4)
            document.OpenPage();
            document.ClosePage();

            // Second page with a different size (e.g., 400x600 points)
            document.OpenPage(400f, 600f);
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
