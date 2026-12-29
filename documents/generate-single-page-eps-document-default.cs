// Title: Generate a single‑page EPS document using default page size
// Description: Generate a single‑page EPS document using default page size and save the output as an EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.SaveFormat = PsSaveFormat.EPS;

            // false indicates single-page EPS
            PsDocument document = new PsDocument(outStream, options, false);

            // Close the automatically opened page (if any)
            document.ClosePage();

            // Save the EPS document to the stream
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
