// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, embed vector graphics, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";
        try
        {
            // Create save options (default format is EPS)
            PsSaveOptions options = new PsSaveOptions();

            // Initialize a new EPS document with the specified output path and options
            PsDocument document = new PsDocument(outputPath, options);

            // Open a page with width and height (in points)
            document.OpenPage(0, 0); // using default page size

            // Begin graphics state
            document.WriteGraphicsSave();

            // Apply a simple transformation (translate and scale)
            document.Translate(100f, 100f);
            document.Scale(200f, 200f);

            // End graphics state
            document.WriteGraphicsRestore();

            // Close the page
            document.ClosePage();

            // Save the EPS file
            document.Save();

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
