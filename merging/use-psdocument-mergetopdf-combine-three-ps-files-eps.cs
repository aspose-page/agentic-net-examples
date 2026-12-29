// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine three PS files and EPS files into a PDF with size of 720x960 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps", "data/sample.eps" };
        string firstFile = inputs[0];
        string[] otherFiles = new string[inputs.Length - 1];
        Array.Copy(inputs, 1, otherFiles, 0, otherFiles.Length);

        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(720, 960));
        string outputPdf = "merged.pdf";

        var document = new PsDocument(firstFile);
        document.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
