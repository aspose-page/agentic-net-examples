// Title: Draw images while omitting fully transparent source bitmaps
// Description: Create a PS document, draw images while omitting fully transparent source bitmaps, close the page, and save the PS file.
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
        string[] imagePaths = {
            "data/sample.bmp",
            "data/sample.emf",
            "data/sample.gif",
            "data/sample.jpg",
            "data/sample.png",
            "data/sample.tif"
        };

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(0, 0);

            foreach (string imgPath in imagePaths)
            {
                using (Bitmap bitmap = new Bitmap(imgPath))
                {
                    bool fullyTransparent = true;
                    for (int y = 0; y < bitmap.Height && fullyTransparent; y++)
                    {
                        for (int x = 0; x < bitmap.Width; x++)
                        {
                            if (bitmap.GetPixel(x, y).A != 0)
                            {
                                fullyTransparent = false;
                                break;
                            }
                        }
                    }

                    if (!fullyTransparent)
                    {
                        Matrix transform = new Matrix(); // identity matrix
                        document.DrawImage(bitmap, transform, Color.Empty);
                    }
                }
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
