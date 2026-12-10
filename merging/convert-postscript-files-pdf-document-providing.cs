// Title: Convert PostScript files to a PDF document
// Description: Convert PostScript files to a PDF document, providing an array of file paths and using default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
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
        // Prepare sample PostScript files in the data folder
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        string[] psFiles = new string[]
        {
            Path.Combine(dataDir, "sample1.ps"),
            Path.Combine(dataDir, "sample2.ps")
        };

        // Simple PostScript content
        string psContent = "%!PS-Adobe-3.0\n/Times-Roman findfont 24 scalefont setfont\n100 500 moveto (Hello, World!) show\nshowpage";

        // Write the sample files
        foreach (var path in psFiles)
        {
            File.WriteAllText(path, psContent);
        }

        // Convert each PostScript file to PDF using default page size
        foreach (var psPath in psFiles)
        {
            string pdfPath = Path.ChangeExtension(psPath, ".pdf");
            try
            {
                var document = new PsDocument(psPath);
                document.SaveAsPdf(pdfPath, new PdfSaveOptions());
                Console.WriteLine($"Saved {pdfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
