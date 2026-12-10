// Title: With PsDocument
// Description: Load a PS file with PsDocument, enable ConvertFontsToTTF in save options, and save PDF output using PdfSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string psPath = "sample.ps";
        string pdfPath = "output.pdf";

        if (!File.Exists(psPath))
        {
            string psContent = "%!PS-Adobe-3.0\n/Helvetica findfont 12 scalefont setfont\n72 720 moveto (Hello, PDF!) show\nshowpage";
            File.WriteAllText(psPath, psContent);
        }

        PsDocument document = new PsDocument(psPath);
        PdfSaveOptions options = new PdfSaveOptions();
        options.ConvertFontsToTTF = true;

        document.SaveAsPdf(pdfPath, options);
        Console.WriteLine($"Saved {pdfPath}");
    }
}
