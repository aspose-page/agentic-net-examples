// Title: Embed a transparent image using the transparent-image drawing operation
// Description: Create a PS document, embed a transparent image using the transparent-image drawing operation and adjust its scaling factor, close the page, and save…
// Prompt: Create a PS document, embed a transparent image using the transparent-image drawing operation and adjust its scaling factor, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "transparent_image.ps";
        string imagePath = Path.Combine("data", "sample.png");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            Matrix matrix = new Matrix();
            matrix.Translate(100f, 100f);
            matrix.Scale(0.5f, 0.5f);

            using (Bitmap image = new Bitmap(imagePath))
            {
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
