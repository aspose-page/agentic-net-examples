// Title: Generate EPS from a PNG image using default PsSaveOptions without additional parameters
// Description: Generate EPS from a PNG image using default PsSaveOptions without additional parameters.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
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

        // Minimal 1x1 pixel PNG (transparent)
        string base64Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";
        byte[] pngData = Convert.FromBase64String(base64Png);
        File.WriteAllBytes(inputPath, pngData);

        PsSaveOptions options = new PsSaveOptions();

        PsDocument.SaveImageAsEps(inputPath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
