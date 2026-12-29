// Title: Use a red‑tinted image as opacity mask for a rectangular path
// Description: Load an XPS document, use a red‑tinted image as opacity mask for a rectangular path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a red‑tinted image to be used as opacity mask
        string maskPath = "mask.png";
        using (Bitmap bmp = new Bitmap(100, 100))
        {
            for (int y = 0; y < 100; y++)
            {
                for (int x = 0; x < 100; x++)
                {
                    int alpha = (int)(255f * x / 99f); // gradient left‑to‑right
                    bmp.SetPixel(x, y, Color.FromArgb(alpha, 255, 0, 0));
                }
            }
            bmp.Save(maskPath, ImageFormat.Png);
        }

        // Load existing XPS document
        using (var doc = new XpsDocument("data/sample.xps"))
        {
            // Create a rectangle geometry
            var rectGeom = doc.Utils.CreateRectangle(new RectangleF(100, 100, 200, 200));

            // Create the rectangle path and add it to the document (active page)
            var rectPath = doc.CreatePath(rectGeom);
            doc.Add(rectPath);
            rectPath.Fill = doc.CreateSolidColorBrush(Color.Red);

            // Create an image brush from the mask image and assign it as opacity mask
            var viewbox = new RectangleF(0, 0, 100, 100);
            var viewport = new RectangleF(0, 0, 100, 100);
            var opacityBrush = doc.CreateImageBrush(maskPath, viewbox, viewport);
            rectPath.OpacityMask = opacityBrush;

            // Save the modified XPS document
            string outPath = "output.xps";
            doc.Save(outPath);
            Console.WriteLine($"Saved {outPath}");
        }
    }
}
