// Title: Define a PS document with Letter page size via PageConstants
// Description: Define a PS document with Letter page size via PageConstants, keep default margins, and save as PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();

            // Set Letter page size (portrait orientation) using predefined constants
            options.PageSize = PageConstants.GetSize(PageConstants.SIZE_LETTER, PageConstants.ORIENTATION_PORTRAIT);
            // Default margins are kept (zero)

            bool multiPaged = false;
            PsDocument document = new PsDocument(outPsStream, options, multiPaged);

            // Close the opened page
            document.ClosePage();

            // Save the document
            document.Save();
        }
        Console.WriteLine($"Saved {outputPath}");
    }
}
