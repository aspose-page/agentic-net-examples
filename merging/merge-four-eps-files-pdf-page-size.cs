// Title: Merge four EPS files into a PDF with page size of 720x960 points
// Description: Merge four EPS files into a PDF with page size of 720x960 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create four simple EPS files if they do not exist
        string[] epsFiles = new string[]
        {
            Path.Combine(dataDir, "eps1.eps"),
            Path.Combine(dataDir, "eps2.eps"),
            Path.Combine(dataDir, "eps3.eps"),
            Path.Combine(dataDir, "eps4.eps")
        };

        string epsContentTemplate = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 200 200\nnewpath\n0 0 moveto\n200 0 lineto\n200 200 lineto\n0 200 lineto\nclosepath\n{0} setrgbcolor\nfill\nshowpage\n";

        // Use System.Drawing.Color explicitly to avoid ambiguity
        System.Drawing.Color[] colors = new System.Drawing.Color[] { System.Drawing.Color.Red, System.Drawing.Color.Green, System.Drawing.Color.Blue, System.Drawing.Color.Yellow };
        for (int i = 0; i < epsFiles.Length; i++)
        {
            if (!File.Exists(epsFiles[i]))
            {
                string rgb = $"{colors[i].R / 255.0} {colors[i].G / 255.0} {colors[i].B / 255.0}";
                string content = string.Format(epsContentTemplate, rgb);
                File.WriteAllText(epsFiles[i], content);
            }
        }

        // Prepare PDF save options with desired page size 720x960 points
        PdfSaveOptions pdfOptions = new PdfSaveOptions(new Aspose.Page.Drawing.Size(720, 960));

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Convert each EPS to PDF and concatenate the resulting PDFs into a single file
        using (FileStream outStream = new FileStream(outputPdf, FileMode.Create, FileAccess.Write))
        {
            foreach (string epsPath in epsFiles)
            {
                PsDocument epsDoc = new PsDocument(epsPath);
                // Save each EPS as PDF into a memory stream
                using (MemoryStream pdfStream = new MemoryStream())
                {
                    epsDoc.SaveAsPdf(pdfStream, pdfOptions);
                    pdfStream.Position = 0;
                    // Append the PDF bytes to the output file
                    pdfStream.CopyTo(outStream);
                }
            }
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
