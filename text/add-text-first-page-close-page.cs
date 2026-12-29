// Title: Add text on first page
// Description: Create a PsDocument, add text on first page, close page, add text on second page with different font, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 2‑page PS document
            PsDocument document = new PsDocument(outStream, options, 2);

            // ----- First page -----
            document.OpenPage(); // default size from options
            Font font1 = new Font("Times New Roman", 48, FontStyle.Bold);
            document.FillText("First page text", font1, 100, 200);
            document.ClosePage();

            // ----- Second page with different size -----
            document.OpenPage(400f, 600f);
            Font font2 = new Font("Arial", 36, FontStyle.Italic);
            document.FillText("Second page text", font2, 100, 200);
            document.ClosePage();

            // Save the PS document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
