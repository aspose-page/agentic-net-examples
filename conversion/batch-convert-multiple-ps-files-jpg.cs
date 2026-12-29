// Title: Batch convert multiple PS files to JPG while using default ImageSaveOptions configuration
// Description: Batch convert multiple PS files to JPG while using default ImageSaveOptions configuration.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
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
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };

        foreach (string inputPath in inputs)
        {
            // Load the PostScript document
            PsDocument document = new PsDocument(inputPath);

            // Create default image save options and set JPEG format
            ImageSaveOptions options = new ImageSaveOptions();
            options.ImageFormat = ImageFormat.Jpeg;

            // Convert each page to image bytes
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page as a separate JPG file
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + $"_page{i + 1}.jpg";
                File.WriteAllBytes(outputFileName, imagesBytes[i]);
                Console.WriteLine($"Saved {outputFileName}");
            }
        }
    }
}
