// Title: Rotate a transparent bitmap using the cross-platform drawing backend matrix before adding
// Description: Create a PS document, rotate a transparent bitmap using the cross-platform drawing backend matrix before adding, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (licensed)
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            // Load a transparent bitmap from the data folder
            using (Bitmap image = new Bitmap("data/sample.png"))
            {
                // Create a rotation matrix (45 degrees)
                Matrix matrix = new Matrix();
                matrix.Rotate(45);

                // Add the transparent image with the rotation applied
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
