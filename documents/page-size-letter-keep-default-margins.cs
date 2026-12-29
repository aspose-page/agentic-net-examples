// Title: Set page size to Letter
// Description: Generate a PS document, set page size to Letter, keep default margins, and save as PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        string outputPath = "output.ps";
        try
        {
            using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                PsSaveOptions options = new PsSaveOptions();
                // Create a single-page PS document (multiPaged = false)
                PsDocument document = new PsDocument(outPsStream, options, false);
                // Set page size to Letter (8.5in x 11in) => 612pt x 792pt
                document.SetPageSize(612f, 792f);
                // Open the page with the default size (now Letter)
                document.OpenPage();
                // No additional content required
                document.ClosePage();
                // Save the document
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
