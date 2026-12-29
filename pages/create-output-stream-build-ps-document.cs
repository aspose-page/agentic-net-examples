// Title: Create an output stream
// Description: Create an output stream, build a PS document with a single page, close it, and save.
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
        try
        {
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                PsSaveOptions options = new PsSaveOptions();
                PsDocument document = new PsDocument(outPsStream, options, false);
                document.OpenPage();
                document.ClosePage();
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
