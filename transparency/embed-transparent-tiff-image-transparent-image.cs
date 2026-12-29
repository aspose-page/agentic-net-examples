// Title: Embed a transparent TIFF image using the transparent-image drawing operation
// Description: Create a PS document, embed a transparent TIFF image using the transparent-image drawing operation and align to page margin, close the page, and save…
// Prompt: Create a PS document, embed a transparent TIFF image using the transparent-image drawing operation and align to page margin, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, tiff, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options);

            document.WriteGraphicsSave();
            // Align to page margin (e.g., 50 units from left and bottom)
            document.Translate(50f, 50f);

            using (Bitmap image = new Bitmap("data/sample.transparent.tif"))
            {
                // Identity matrix; image will be placed at the current origin (margin)
                Matrix matrix = new Matrix();
                // 255 indicates full opacity threshold for transparent handling
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
