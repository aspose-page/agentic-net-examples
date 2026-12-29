// Title: With A3 landscape dimensions via PageSize
// Description: Create an EPS document with A3 landscape dimensions via PageSize and PageConstants, saving the result as EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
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

        var options = new PsSaveOptions();
        options.SaveFormat = PsSaveFormat.EPS;
        options.PageSize = PageConstants.GetSize("A3", "Landscape");
        options.Margins = PageConstants.GetMargins("Zero");

        var document = new PsDocument(outputPath, options, false);
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
