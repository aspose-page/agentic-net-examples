// Title: With portrait orientation using PageConstants
// Description: Create a PS document with portrait orientation using PageConstants and default A4 size, then save the document.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
            options.PageSize = PageConstants.GetSize("A4", PageConstants.ORIENTATION_PORTRAIT);
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
