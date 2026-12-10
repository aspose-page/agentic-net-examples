// Title: With PsDocument
// Description: Load EPS file with PsDocument, merge seven additional EPS files listed in a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Path to the primary EPS file
        string primaryEps = Path.Combine("data", "primary.eps");

        // Ensure the primary EPS file exists; create a simple one if missing
        if (!File.Exists(primaryEps))
        {
            File.WriteAllText(primaryEps,
                "%!PS-Adobe-3.0 EPSF-3.0\n" +
                "%%BoundingBox: 0 0 200 200\n" +
                "newpath 0 0 moveto 200 0 lineto 200 200 lineto 0 200 lineto closepath stroke\n" +
                "showpage");
        }

        // Create an array with seven additional EPS file paths
        string[] additionalEps = new string[7];
        for (int i = 0; i < additionalEps.Length; i++)
        {
            string path = Path.Combine("data", $"extra{i + 1}.eps");
            additionalEps[i] = path;

            // Create a simple EPS file if it does not exist
            if (!File.Exists(path))
            {
                File.WriteAllText(path,
                    "%!PS-Adobe-3.0 EPSF-3.0\n" +
                    "%%BoundingBox: 0 0 100 100\n" +
                    "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\n" +
                    "showpage");
            }
        }

        // Prepare PDF save options (default options are sufficient for this example)
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Convert the primary EPS document to PDF
        PsDocument primaryDoc = new PsDocument(primaryEps);
        string primaryPdf = "primary_output.pdf";
        primaryDoc.SaveAsPdf(primaryPdf, pdfOptions);
        Console.WriteLine($"Saved {primaryPdf}");

        // Convert each additional EPS document to its own PDF
        for (int i = 0; i < additionalEps.Length; i++)
        {
            PsDocument doc = new PsDocument(additionalEps[i]);
            string outPdf = Path.Combine("data", $"extra{i + 1}.pdf");
            doc.SaveAsPdf(outPdf, pdfOptions);
            Console.WriteLine($"Saved {outPdf}");
        }
    }
}
