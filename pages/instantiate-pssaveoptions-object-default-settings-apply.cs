// Title: Instantiate a PsSaveOptions object with default settings
// Description: Instantiate a PsSaveOptions object with default settings and apply it while saving a multi‑page PS document.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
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
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Instantiate PsSaveOptions with default settings
            PsSaveOptions options = new PsSaveOptions();

            // Create a multi‑page PS document (multiPaged = true)
            PsDocument document = new PsDocument(outPsStream, options, true);

            // First page (default A4 size)
            document.OpenPage();
            document.ClosePage();

            // Second page with custom size
            document.OpenPage(400f, 700f);
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
