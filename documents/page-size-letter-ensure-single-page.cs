// Title: Set page size to Letter
// Description: Create an EPS document, set page size to Letter, ensure single page, and save the EPS output.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        var saveOptions = new PsSaveOptions();
        // Ensure the document is saved as EPS
        saveOptions.SaveFormat = PsSaveFormat.EPS;

        // Create EPS document with the specified options
        var document = new PsDocument(outputPath, saveOptions);

        // Open a single page with Letter size (8.5in x 11in = 612pt x 792pt)
        document.OpenPage(612f, 792f);

        // Close the page to finalize it
        document.ClosePage();

        // Save the EPS file
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
