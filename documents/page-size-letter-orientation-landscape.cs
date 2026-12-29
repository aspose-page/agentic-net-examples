// Title: Set page size to Letter
// Description: Create a PS document, set page size to Letter, set orientation to landscape, and save as PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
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
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            // Create a single-page PS document (not multi-paged)
            var document = new PsDocument(outPsStream, options, false);
            // Set page size to Letter (8.5in x 11in) in landscape orientation (width > height)
            // 1 inch = 72 points, so width = 11in * 72 = 792, height = 8.5in * 72 = 612
            document.SetPageSize(792f, 612f);
            // Close the opened page
            document.ClosePage();
            // Save the document
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
