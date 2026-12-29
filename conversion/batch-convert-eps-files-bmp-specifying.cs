// Title: Batch convert EPS files to BMP while specifying AdditionalFontsFolders for font accuracy
// Description: Batch convert EPS files to BMP while specifying AdditionalFontsFolders for font accuracy.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, bmp, convert, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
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
        string[] epsFiles = { "data/sample.eps", "data/sample.alt.eps" };
        string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "fonts");

        foreach (string epsPath in epsFiles)
        {
            using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
            {
                PsDocument document = new PsDocument(psStream);

                var options = new ImageSaveOptions(new Aspose.Page.Drawing.Size(595, 842));
                options.ImageFormat = Aspose.Page.Drawing.Imaging.ImageFormat.Bmp;
                options.AdditionalFontsFolders = new[] { fontsFolder };

                byte[][] imagesBytes = document.SaveAsImagesBytes(options);

                for (int i = 0; i < imagesBytes.Length; i++)
                {
                    string outputFileName = Path.GetFileNameWithoutExtension(epsPath);
                    if (imagesBytes.Length > 1)
                        outputFileName += $"_page{i + 1}";
                    string outputPath = $"{outputFileName}.bmp";

                    File.WriteAllBytes(outputPath, imagesBytes[i]);

                    Console.WriteLine($"Saved {outputPath}");
                }
            }
        }
    }
}
