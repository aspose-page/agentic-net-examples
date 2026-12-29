// Title: Iterate over EPS files
// Description: Iterate over EPS files, set AdditionalFontsFolders, and batch export each to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string dataFolder = "data";
        if (!Directory.Exists(dataFolder))
            throw new DirectoryNotFoundException($"Folder '{dataFolder}' not found.");

        string[] epsFiles = Directory.GetFiles(dataFolder, "*.eps");
        foreach (string epsPath in epsFiles)
        {
            // Load EPS document
            PsDocument document = new PsDocument(epsPath);

            // Configure PDF save options with additional fonts folder (current directory)
            PdfSaveOptions options = new PdfSaveOptions();
            options.AdditionalFontsFolders = new string[] { "." };

            // Determine output PDF path
            string pdfPath = Path.ChangeExtension(epsPath, ".pdf");

            // Save as PDF
            document.SaveAsPdf(pdfPath, options);

            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
