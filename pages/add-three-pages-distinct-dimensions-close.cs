// Title: Add three pages of distinct dimensions
// Description: Create a PsDocument, add three pages of distinct dimensions, close each with ClosePage(), and save output.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options);

            // First page with size 300x400 points
            document.OpenPage(300f, 400f);
            document.ClosePage();

            // Second page with size 500x200 points
            document.OpenPage(500f, 200f);
            document.ClosePage();

            // Third page with size 600x600 points
            document.OpenPage(600f, 600f);
            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
