// Title: Create a PDF from five EPS files
// Description: Create a PDF from five EPS files, explicitly setting custom page size to 720x960 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Collections.Generic;
using System.IO;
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

        // Create five simple EPS files
        for (int i = 1; i <= 5; i++)
        {
            string epsPath = Path.Combine(dataDir, $"sample{i}.eps");
            File.WriteAllText(epsPath, GenerateSimpleEps(i));
        }

        // Prepare list of EPS file paths
        List<string> epsFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            epsFiles.Add(Path.Combine(dataDir, $"sample{i}.eps"));
        }

        // Convert each EPS to PDF with custom page size 720x960 points
        foreach (string epsPath in epsFiles)
        {
            // Load EPS document
            PsDocument document = new PsDocument(epsPath);

            // Set custom page size via PdfSaveOptions (size in points)
            Size pageSize = new Size(720, 960);
            PdfSaveOptions options = new PdfSaveOptions(false, pageSize);

            // Define output PDF path
            string pdfPath = Path.ChangeExtension(epsPath, ".pdf");

            // Save as PDF
            document.SaveAsPdf(pdfPath, options);

            Console.WriteLine($"Saved {pdfPath}");
        }
    }

    // Generates a minimal EPS content with a simple rectangle and page number
    static string GenerateSimpleEps(int pageNumber)
    {
        return $@"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 720 960
newpath
100 {100 + pageNumber * 10} moveto
200 0 rlineto
0 200 rlineto
-200 0 rlineto
closepath
0.5 setgray
fill
/Helvetica findfont 24 scalefont setfont
100 {200 + pageNumber * 10} moveto
({pageNumber}) show
showpage
";
    }
}
