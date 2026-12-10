// Title: Call SaveImageToEps with a FileStream output to convert a PNG image to EPS
// Description: Call SaveImageToEps with a FileStream output to convert a PNG image to EPS.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        // Create a simple 1x1 pixel PNG image (red) as a byte array.
        // This PNG data is generated beforehand and embedded here.
        byte[] pngData = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAADUlEQVR4nGMAAQAABQABDQottAAAAABJRU5ErkJggg==");

        string inputPath = "input.png";
        string outputPath = "output.eps";

        // Write the PNG data to a file.
        File.WriteAllBytes(inputPath, pngData);

        // Prepare streams for input image and output EPS.
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Use default save options.
            PsSaveOptions options = new PsSaveOptions();

            // Convert the PNG image to EPS.
            PsDocument.SaveImageAsEps(inputStream, outputStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
