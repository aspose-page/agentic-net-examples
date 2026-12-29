// Title: Add a page to the PsDocument using the second documented approach
// Description: Add a page to the PsDocument using the second documented approach, close it, and persist the file.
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
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            bool multiPaged = true;

            // Create a multi-paged PS document; the first page is opened by default
            PsDocument document = new PsDocument(outPsStream, options, multiPaged);

            // Close the first page
            document.ClosePage();

            // Open the second page with a custom size
            document.OpenPage(500f, 300f);

            // Close the second page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
