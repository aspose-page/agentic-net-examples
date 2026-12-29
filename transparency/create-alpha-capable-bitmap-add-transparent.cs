// Title: Create an alpha-capable bitmap
// Description: Create a PS document, create an alpha-capable bitmap, add with the transparent-image drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;
using AsposeColor = Aspose.Page.Drawing.Color;
using SystemColor = System.Drawing.Color;

class Program
{
    static void Main()
    {
        string outputPath = "transparent_image.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.BackgroundColor = AsposeColor.FromArgb(unchecked((int)0xFFFFFFFF));

            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(20, 100);

            int width = 100;
            int height = 100;
            using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        bitmap.SetPixel(x, y, SystemColor.FromArgb(128, 255, 0, 0));
                    }
                }

                Matrix transform = new Matrix(1, 0, 0, 1, 100, 0);
                document.DrawTransparentImage(bitmap, transform, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
