// Title: Using default PsSaveOptions
// Description: Create a PsDocument using default PsSaveOptions, add three pages of distinct sizes, and persist the file.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions(); // default options
            // Create a multi-page PS document
            PsDocument document = new PsDocument(outStream, options, true);

            // First page (default A4 size)
            document.OpenPage();
            document.ClosePage();

            // Second page with custom size 400x600 points
            document.SetPageSize(400f, 600f);
            document.OpenPage();
            document.ClosePage();

            // Third page with custom size 200x300 points
            document.SetPageSize(200f, 300f);
            document.OpenPage();
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
