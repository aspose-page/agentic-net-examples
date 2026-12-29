// Title: With default margins
// Description: Create a PS document with default margins, add three pages using multiPaged, and save as a multi‑page PS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions(); // default options with default margins
            // Create a multipaged PS document (first page is opened automatically)
            PsDocument document = new PsDocument(outPsStream, options, true);

            // Close first page
            document.ClosePage();

            // Open second page with default size
            document.OpenPage();
            document.ClosePage();

            // Open third page with default size
            document.OpenPage();
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
