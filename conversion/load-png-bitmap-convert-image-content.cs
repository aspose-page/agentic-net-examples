// Title: Load a PNG bitmap
// Description: Load a PNG bitmap, convert its image content to EPS, and save the EPS output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string pngPath = "input.png";
        string epsPath = "output.eps";

        // Create a simple 1x1 pixel PNG if it does not exist
        if (!File.Exists(pngPath))
        {
            // This is a 1x1 transparent PNG
            byte[] pngBytes = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAADUlEQVR4nGMAAQAABQABDQottAAAAABJRU5ErkJggg==");
            File.WriteAllBytes(pngPath, pngBytes);
        }

        // Convert the PNG image to EPS
        var options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(pngPath, epsPath, options);

        Console.WriteLine($"Saved {epsPath}");
    }
}
