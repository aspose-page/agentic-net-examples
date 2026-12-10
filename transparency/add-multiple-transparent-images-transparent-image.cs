// Title: Add multiple transparent images using the transparent-image drawing operation
// Description: Create a PS document, add multiple transparent images using the transparent-image drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        string imagePath = Path.Combine("data", "sample.png");

        // Create save options and set a background color to see transparency effect
        PsSaveOptions options = new PsSaveOptions();
        options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(200, 200, 200);

        // Create the PS document with an output stream
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(20, 100);

            // First transparent image
            using (Bitmap img1 = new Bitmap(imagePath))
            {
                Matrix matrix1 = new Matrix(1, 0, 0, 1, 100, 0);
                document.DrawTransparentImage(img1, matrix1, 255);
            }

            // Second transparent image at a different position
            using (Bitmap img2 = new Bitmap(imagePath))
            {
                Matrix matrix2 = new Matrix(1, 0, 0, 1, 300, 0);
                document.DrawTransparentImage(img2, matrix2, 255);
            }

            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
