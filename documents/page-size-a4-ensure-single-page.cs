// Title: Set page size to A4
// Description: Create an EPS document, set page size to A4, ensure single page, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        // Create save options for EPS format
        PsSaveOptions options = new PsSaveOptions();
        options.SaveFormat = PsSaveFormat.EPS; // EPS format (single page)

        // Create EPS document with a single page (multiPaged = false)
        PsDocument document = new PsDocument(outputPath, options, false);

        // Open the default page (A4 size) and then close it
        document.OpenPage();
        document.ClosePage();

        // Save the EPS file
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
