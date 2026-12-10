// Title: Add a page
// Description: Create a new PsDocument, add a page, call ClosePage(), and save using default PsSaveOptions.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        try
        {
            // Create save options with default settings
            PsSaveOptions options = new PsSaveOptions();

            // Create a PS document with one page already opened (single-page document)
            using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                PsDocument document = new PsDocument(outPsStream, options, false);

                // Close the opened page
                document.ClosePage();

                // Save the document to the stream
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
