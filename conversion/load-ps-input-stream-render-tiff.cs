// Title: Load a PS input stream
// Description: Load a PS input stream, render TIFF image bytes, and persist them without intermediate document files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);
            ImageSaveOptions options = new ImageSaveOptions(Aspose.Page.Drawing.Imaging.ImageFormat.Tiff);
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outPath = $"output_page_{i}.tiff";
                File.WriteAllBytes(outPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outPath}");
            }
        }
    }
}
