// Title: Using PsDocument
// Description: Create a PS document using PsDocument, insert text, and save to a stream.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();

            // Create a single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open the first (and only) page with default size
            document.OpenPage();

            // Define a system font
            Font font = new Font("Times New Roman", 48, FontStyle.Bold);

            // Add text to the page
            document.FillText("Hello, Aspose!", font, 100, 200);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
