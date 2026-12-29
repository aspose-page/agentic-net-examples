// Title: Add text
// Description: Create a PsDocument, add text, then set custom fonts folder in PsSaveOptions, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
            // Create save options and set a custom fonts folder
            PsSaveOptions options = new PsSaveOptions();
            options.AdditionalFontsFolders = new string[] { "fonts" };

            // Create a new single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Add some text
            string text = "Hello, Aspose!";
            using (Font font = new Font("Arial", 36, FontStyle.Bold))
            {
                document.FillText(text, font, 100, 200);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
