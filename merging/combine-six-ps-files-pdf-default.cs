// Title: Combine six PS files into a PDF using default page size without custom settings
// Description: Combine six PS files into a PDF using default page size without custom settings.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.type3.ps",
            "data/sample.xmp.eps"
        };

        string firstFile = inputs[0];
        string[] otherFiles = new string[inputs.Length - 1];
        Array.Copy(inputs, 1, otherFiles, 0, otherFiles.Length);

        var options = new PdfSaveOptions(); // default settings, default page size
        var document = new PsDocument(firstFile);
        document.MergeToPdf("merged.pdf", otherFiles, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
