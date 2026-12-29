// Title: Add a page to a PS document using the second documented approach
// Description: Add a page to a PS document using the second documented approach, close it, and persist the file.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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

            // Create a multi‑paged PS document; the first page is opened by default (A4 size)
            PsDocument document = new PsDocument(outPsStream, options, true);

            // Close the first page
            document.ClosePage();

            // Open the second page with a custom size
            document.OpenPage(400, 700);

            // Close the second page
            document.ClosePage();

            // Save the document to the stream
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
