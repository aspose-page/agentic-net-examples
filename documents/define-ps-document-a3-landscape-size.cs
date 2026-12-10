// Title: Define a PS document with A3 landscape size using PageSize
// Description: Define a PS document with A3 landscape size using PageSize and PageConstants, then save as PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = PageConstants.GetSize(PageConstants.SIZE_A3, PageConstants.ORIENTATION_LANDSCAPE);
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
