// Title: Define a PS document with A3 landscape size using PageSize
// Description: Define a PS document with A3 landscape size using PageSize and PageConstants, then save as PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options and set A3 landscape page size
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = PageConstants.GetSize("A3", "Landscape");
        options.Margins = PageConstants.GetMargins("Zero");

        // Create output stream for the PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Close the opened page (no content added)
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
