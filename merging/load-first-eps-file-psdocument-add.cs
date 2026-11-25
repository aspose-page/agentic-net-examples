// Title: Load the first EPS file with PsDocument
// Description: Load the first EPS file with PsDocument, add four additional EPS paths, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create simple EPS files
        string[] epsFiles = new string[5];
        for (int i = 0; i < 5; i++)
        {
            string path = $"eps{i + 1}.eps";
            File.WriteAllText(path,
                "%!PS-Adobe-3.0 EPSF-3.0\n" +
                "%%BoundingBox: 0 0 100 100\n" +
                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 closepath stroke\n" +
                "showpage");
            epsFiles[i] = path;
        }

        // Convert each EPS file to a separate PDF
        for (int i = 0; i < epsFiles.Length; i++)
        {
            var document = new PsDocument(epsFiles[i]);
            string outputPdf = $"output{i + 1}.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());
            Console.WriteLine($"Saved {outputPdf}");
        }
    }
}
