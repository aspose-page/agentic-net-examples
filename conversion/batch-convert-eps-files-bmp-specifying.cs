// Title: Batch convert EPS files to BMP while specifying AdditionalFontsFolders for font accuracy
// Description: Batch convert EPS files to BMP while specifying AdditionalFontsFolders for font accuracy.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, bmp, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string dataFolder = Path.Combine("data");
        Directory.CreateDirectory(dataFolder);

        string sampleEpsPath = Path.Combine(dataFolder, "sample.eps");
        if (!File.Exists(sampleEpsPath))
        {
            File.WriteAllText(sampleEpsPath,
                "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 200 200\n/Helvetica findfont 24 scalefont setfont\n0 100 moveto (Hello EPS) show\nshowpage\n");
        }

        foreach (string epsFile in Directory.GetFiles(dataFolder, "*.eps"))
        {
            // PsDocument does not implement IDisposable, so we instantiate it without a using block
            var document = new PsDocument(epsFile);

            var options = new ImageSaveOptions(ImageFormat.Bmp);
            options.AdditionalFontsFolders = new[] { "fonts" };
            options.SupressErrors = true;

            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outputFileName = $"{Path.GetFileNameWithoutExtension(epsFile)}_{i}.bmp";
                string outputPath = Path.Combine(".", outputFileName);
                File.WriteAllBytes(outputPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
