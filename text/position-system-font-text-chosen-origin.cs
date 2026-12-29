// Title: Position system-font text at chosen origin coordinates
// Description: Create a PS document, position system-font text at chosen origin coordinates, and save the PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Define system font
            Font font = new Font("Arial", 36, FontStyle.Bold);

            // Text and position
            string text = "Hello, Aspose!";
            float x = 100f;
            float y = 200f;

            // Fill the text at the specified coordinates
            document.FillText(text, font, x, y);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
