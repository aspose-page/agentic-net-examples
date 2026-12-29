// Title: Add a page to a PS document using the first documented approach
// Description: Add a page to a PS document using the first documented approach, close it, then save with defaults.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
            PsSaveOptions options = new PsSaveOptions();
            // Create a PS document with a single page (page will be opened later)
            PsDocument document = new PsDocument(outPsStream, options, 1);

            // Open the first (and only) page with default size
            document.OpenPage();

            // No drawing operations added

            // Close the page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
