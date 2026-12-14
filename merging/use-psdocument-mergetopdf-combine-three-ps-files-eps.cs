// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine three PS files and EPS files into a PDF with size of 720x960 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string firstFile = "data/sample.ps";
        string[] otherFiles = new string[]
        {
            "data/sample.alt.ps",
            "data/sample2.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };
        string outputPdf = "merged.pdf";

        var options = new PdfSaveOptions(true, new Size(720, 960));

        var document = new PsDocument(firstFile);
        document.MergeToPdf(outputPdf, otherFiles, options);
    }
}
