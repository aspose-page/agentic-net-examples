// Title: From a PS file
// Description: Create a PsDocument from a PS file, configure ImageSaveOptions, and export to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        var document = new PsDocument(inputPath);

        var options = new ImageSaveOptions(true);
        options.ImageFormat = ImageFormat.Tiff;

        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outputPath = $"output{i}.tiff";
            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                fs.Write(imagesBytes[i], 0, imagesBytes[i].Length);
            }
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
