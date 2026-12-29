// Title: Convert a PNG image to EPS by loading from a stream
// Description: Convert a PNG image to EPS by loading from a stream and saving to a stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Base64-encoded 1x1 pixel PNG (transparent)
        const string pngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";
        byte[] pngBytes = Convert.FromBase64String(pngBase64);

        try
        {
            using (var inputStream = new MemoryStream(pngBytes))
            using (var outputStream = new MemoryStream())
            {
                // Convert PNG to EPS
                PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());

                // Write EPS to file
                string epsPath = "output.eps";
                File.WriteAllBytes(epsPath, outputStream.ToArray());
                Console.WriteLine($"Saved {epsPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
