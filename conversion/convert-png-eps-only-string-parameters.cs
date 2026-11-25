// Title: Convert PNG to EPS using only string parameters while applying default PsSaveOptions
// Description: Convert PNG to EPS using only string parameters while applying default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.png";
        string outputPath = "output.eps";

        // Create a minimal PNG file if it does not exist.
        if (!File.Exists(inputPath))
        {
            // 1x1 pixel transparent PNG.
            byte[] pngBytes = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK2cAAAAASUVORK5CYII=");
            File.WriteAllBytes(inputPath, pngBytes);
        }

        try
        {
            PsSaveOptions options = new PsSaveOptions(); // default options
            PsDocument.SaveImageAsEps(inputPath, outputPath, options);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
