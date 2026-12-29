// Title: Set page size to A3 portrait using PageConstants
// Description: Create a PS document, set page size to A3 portrait using PageConstants, and save the file as PS.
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
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = PageConstants.GetSize(PageConstants.SIZE_A3, PageConstants.ORIENTATION_PORTRAIT);
            PsDocument document = new PsDocument(outStream, options, false);
            document.OpenPage();
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {outputPath}");
    }
}
