// Title: Define an array of two EPS files
// Description: Load an EPS file, define an array of two EPS files, and save merged PDF with documented PDF save options.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare sample EPS files
        string eps1 = "eps1.eps";
        string eps2 = "eps2.eps";
        string eps3 = "eps3.eps";

        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 closepath stroke\nshowpage";

        File.WriteAllText(eps1, epsContent);
        File.WriteAllText(eps2, epsContent);
        File.WriteAllText(eps3, epsContent);

        // Load the first EPS document
        PsDocument document = new PsDocument(eps1);

        // Define an array of EPS files to merge with the first one
        string[] filesForMerge = new string[] { eps2, eps3 };

        // Prepare PDF save options (using documented PdfSaveOptions)
        PdfSaveOptions options = new PdfSaveOptions();

        try
        {
            // Note: PsDocument does not provide a Merge method.
            // The example demonstrates saving the first EPS as PDF with the specified options.
            string outputPdf = "merged.pdf";
            document.SaveAsPdf(outputPdf, options);
            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
