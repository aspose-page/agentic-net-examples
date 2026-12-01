// Title: Add a bitmap with a supplied alpha mask using the transparent-image drawing operation
// Description: Create a PS document, add a bitmap with a supplied alpha mask using the transparent-image drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string dataDir = "data";
        string imagePath = Path.Combine(dataDir, "sample.png");
        string outputPath = "output.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            // optional: set background color if desired
            // options.BackgroundColor = Color.FromArgb(211, 8, 48);

            var document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(20, 100);

            using (Bitmap image = new Bitmap(imagePath))
            {
                Matrix transform = new Matrix(1, 0, 0, 1, 350, 0);
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
