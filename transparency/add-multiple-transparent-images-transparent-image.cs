// Title: Add multiple transparent images using the transparent-image drawing operation
// Description: Create a PS document, add multiple transparent images using the transparent-image drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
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
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(0xFFFFFF);

            var document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            using (Bitmap img1 = new Bitmap("data/sample.transparent.png"))
            {
                var matrix1 = new Matrix(1, 0, 0, 1, 100, 0);
                document.DrawTransparentImage(img1, matrix1, 255);
            }

            using (Bitmap img2 = new Bitmap("data/sample.transparent.tif"))
            {
                var matrix2 = new Matrix(1, 0, 0, 1, 300, 0);
                document.DrawTransparentImage(img2, matrix2, 255);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
