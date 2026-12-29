// Title: Add system font text
// Description: Create a PsDocument, add system font text, close current page, start new page, add more text, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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

        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a single‑page PS document (first page is opened automatically)
            PsDocument document = new PsDocument(outStream, options, false);

            // System font to use
            Font sysFont = new Font("Times New Roman", 48, FontStyle.Bold);

            // Add text to the first page
            document.FillText("First page text", sysFont, 50f, 100f);

            // Close the first page
            document.ClosePage();

            // Open a second page with a custom size
            document.OpenPage(400f, 700f);

            // Add text to the second page
            document.FillText("Second page text", sysFont, 50f, 100f);

            // Close the second page
            document.ClosePage();

            // Save the PS document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
