// Title: Initialize a PsDocument with the PS file
// Description: Initialize a PsDocument with the PS file, merge PS files, and use default Flate compression for PDF output.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };
        var document = new PsDocument(inputs[0]);

        var options = new PdfSaveOptions(); // default Flate compression

        try
        {
            document.MergeToPdf("merged.pdf", new[] { inputs[1] }, options);
            Console.WriteLine("Saved merged.pdf");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
