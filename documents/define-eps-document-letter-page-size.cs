// Title: Define an EPS document with Letter page size using PageConstants
// Description: Define an EPS document with Letter page size using PageConstants, retain zero margins, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        // Create save options
        var options = new PsSaveOptions();
        // Set page size to Letter (portrait) using PageConstants
        options.PageSize = PageConstants.GetSize("Letter", "Portrait");
        // Set zero margins using PageConstants
        options.Margins = PageConstants.GetMargins("Zero");

        // Create EPS document with one page (multiPaged = false)
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var document = new PsDocument(outStream, options, false);
            // Close the opened page (no drawing commands)
            document.ClosePage();
            // Save the EPS file
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
