// Title: Set SaveFormat to EPS
// Description: Create a PS document, set SaveFormat to EPS, and save as an EPS file respecting single‑page constraint.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.SaveFormat = PsSaveFormat.EPS; // EPS is single‑page by definition
            PsDocument document = new PsDocument(outStream, options, false);
            document.ClosePage(); // close the single page
            document.Save(); // write EPS content
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
