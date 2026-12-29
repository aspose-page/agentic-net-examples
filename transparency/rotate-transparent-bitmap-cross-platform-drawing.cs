// Title: Rotate a transparent bitmap using the cross-platform drawing backend matrix before adding
// Description: Create a PS document, rotate a transparent bitmap using the cross-platform drawing backend matrix before adding, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "rotated_transparent.ps";
        string inputImagePath = Path.Combine("data", "sample.transparent.png");

        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap(inputImagePath))
            {
                Matrix matrix = new Matrix();
                // Rotate 45 degrees around the origin
                matrix.Rotate(45);
                // Optionally translate to position (e.g., 100,100)
                matrix.Translate(100, 100, MatrixOrder.Append);

                // Add the transparent image with full opacity (255)
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
