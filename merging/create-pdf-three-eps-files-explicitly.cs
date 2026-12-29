// Title: Create a PDF from three EPS files
// Description: Create a PDF from three EPS files, explicitly setting custom page size to 720x960 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input EPS files (two provided samples, create a third copy)
        string eps1 = Path.Combine("data", "sample.eps");
        string eps2 = Path.Combine("data", "sample.alt.eps");
        string eps3 = "temp3.eps";
        File.Copy(eps2, eps3, true); // copy one of the samples to serve as the third file

        // Prepare PDF save options with custom page size 720x960 points
        var options = new PdfSaveOptions(true, new Size(720, 960));

        // Create PsDocument from the first EPS file
        var document = new PsDocument(eps1);

        // Merge the other EPS files into a single PDF
        document.MergeToPdf("merged.pdf", new[] { eps2, eps3 }, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
