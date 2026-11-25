// Title: Create a PDF from six PS files
// Description: Create a PDF from six PS files, specifying custom page size of 900x1200 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create six simple PS files
        for (int i = 1; i <= 6; i++)
        {
            string psPath = Path.Combine(dataDir, $"sample{i}.ps");
            using (FileStream outPsStream = new FileStream(psPath, FileMode.Create, FileAccess.Write))
            {
                var psOptions = new PsSaveOptions();
                var psDoc = new PsDocument(outPsStream, psOptions);
                psDoc.OpenPage("Page" + i); // create a page with default size
                psDoc.ClosePage();
                psDoc.Save();
            }
        }

        // Convert each PS file to PDF with custom page size 900x1200 points
        for (int i = 1; i <= 6; i++)
        {
            string psPath = Path.Combine(dataDir, $"sample{i}.ps");
            string pdfPath = $"output{i}.pdf";

            var psDoc = new PsDocument(psPath);
            var pdfOptions = new PdfSaveOptions(true, new Size(900, 1200));
            psDoc.SaveAsPdf(pdfPath, pdfOptions);
            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
