// Title: Load a PNG image from a stream
// Description: Load a PNG image from a stream, map dimensions, and save to EPS using default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // A minimal 1x1 pixel PNG (transparent) encoded in base64
        const string base64Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";
        byte[] pngBytes = Convert.FromBase64String(base64Png);

        using (var pngStream = new MemoryStream(pngBytes))
        {
            pngStream.Position = 0;
            string epsPath = "output.eps";
            using (var epsStream = new FileStream(epsPath, FileMode.Create, FileAccess.Write))
            {
                var options = new PsSaveOptions(); // default options
                PsDocument.SaveImageAsEps(pngStream, epsStream, options);
            }
            Console.WriteLine($"Saved {epsPath}");
        }
    }
}
