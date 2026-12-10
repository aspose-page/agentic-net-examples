// Title: Specify a portrait PDF page size in save options
// Description: Load an EPS file, specify a portrait PDF page size in save options, and save the PDF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        // Prepare a simple EPS file
        string epsPath = "input.eps";
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage\n";
        File.WriteAllText(epsPath, epsContent);

        // Load the EPS document
        PsDocument document = new PsDocument(epsPath);

        // Specify portrait PDF page size (A4: 595x842 points) in save options
        PdfSaveOptions options = new PdfSaveOptions(true, new Size(595, 842));

        // Save as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
