// Title: Add a page
// Description: Generate a PS document, add a page, close it, add a second page of larger size, and save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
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

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, 2);
            document.OpenPage(); // first page with default size
            document.ClosePage();
            document.OpenPage(600, 800); // second page with larger size
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
