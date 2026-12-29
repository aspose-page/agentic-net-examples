// Title: Add images through the documented transparency-aware drawing operation
// Description: Create a PS document, add images through the documented transparency-aware drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        string transparentImagePath = Path.Combine("data", "sample.png");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a new 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(20, 100);

            // Add opaque image
            using (Bitmap image = new Bitmap(transparentImagePath))
            {
                Matrix matrix = new Matrix(1, 0, 0, 1, 100, 0);
                document.DrawImage(image, matrix, Color.Empty);
            }

            // Add transparent image
            using (Bitmap image = new Bitmap(transparentImagePath))
            {
                Matrix matrix = new Matrix(1, 0, 0, 1, 350, 0);
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
