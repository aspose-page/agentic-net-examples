// Title: Set ImageSaveOptions with default settings
// Description: Load an EPS file, set ImageSaveOptions with default settings, and save as JPG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output.jpg";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Set image save options to JPEG format (default settings)
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

        // Convert the EPS to image bytes
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        if (imagesBytes.Length > 0)
        {
            File.WriteAllBytes(outputPath, imagesBytes[0]);
            Console.WriteLine($"Saved {outputPath}");
        }
        else
        {
            Console.WriteLine("No image data generated.");
        }
    }
}
