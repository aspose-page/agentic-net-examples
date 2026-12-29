// Title: Set page size to Letter
// Description: Create a PS document, set page size to Letter, set orientation to portrait, and save as PS.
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
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);
            // Letter size: 8.5in x 11in = 612pt x 792pt
            document.SetPageSize(612f, 792f);
            document.OpenPage();
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
