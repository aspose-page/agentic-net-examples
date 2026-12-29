// Title: Add system font text
// Description: Create a PsDocument, add system font text, specify System.Drawing.Color for fill, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();

            // Create a new PostScript document with the output stream and options
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with a custom size (width, height) in points
            document.OpenPage(600f, 800f);

            // Define a system font
            Font font = new Font("Times New Roman", 48f, FontStyle.Bold);

            // Add text filled with a specific color
            document.FillText("Hello Aspose!", font, 50f, 100f, new SolidBrush(Color.Blue));

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
