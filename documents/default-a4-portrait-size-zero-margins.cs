// Title: With default A4 portrait size
// Description: Generate a PS file with default A4 portrait size and zero margins, then close the page and save.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = PageConstants.GetSize(PageConstants.SIZE_A4, PageConstants.ORIENTATION_PORTRAIT);
            options.Margins = PageConstants.GetMargins(PageConstants.MARGINS_ZERO);
            PsDocument document = new PsDocument(outStream, options, false);
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
