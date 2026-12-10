// Title: Create a PsSaveOptions instance
// Description: Create a PsSaveOptions instance and apply it when converting an EMF image to EPS via file paths.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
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

        // Create a simple 1x1 PNG image (transparent) as input.
        byte[] pngBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");
        File.WriteAllBytes(inputPath, pngBytes);

        // Create PsSaveOptions instance.
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Convert the image to EPS using file paths.
        PsDocument.SaveImageAsEps(inputPath, outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
