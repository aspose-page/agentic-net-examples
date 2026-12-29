// Title: Instantiate PsSaveOptions
// Description: Instantiate PsSaveOptions, then create a PS document with three pages and save using those options.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a PS document with three pages (pages will be opened later)
            PsDocument document = new PsDocument(outStream, options, 3);

            // Page 1
            document.OpenPage(595f, 842f); // A4 size in points
            document.ClosePage();

            // Page 2
            document.OpenPage(595f, 842f);
            document.ClosePage();

            // Page 3
            document.OpenPage(595f, 842f);
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
