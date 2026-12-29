// Title: Keep default A4 size
// Description: Generate a PS document, keep default A4 size, set multiPaged false, and save as single‑page PS.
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
            PsSaveOptions options = new PsSaveOptions(); // defaults to A4 size
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.ClosePage(); // close the single opened page
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
