// Title: Iterate over EPS files
// Description: Iterate over EPS files, apply AdditionalFontsFolders, and batch convert each to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string dataDir = "data";
        string[] epsFiles = Directory.GetFiles(dataDir, "*.eps");
        string outputDir = "output";
        Directory.CreateDirectory(outputDir);

        foreach (string epsPath in epsFiles)
        {
            var document = new PsDocument(epsPath);
            var options = new ImageSaveOptions(true);
            options.ImageFormat = ImageFormat.Tiff;
            options.AdditionalFontsFolders = new string[] { dataDir };

            string fileNameTemplate = Path.GetFileNameWithoutExtension(epsPath) + "_{0}.tiff";

            document.SaveAsImage(options, outputDir, fileNameTemplate);
            Console.WriteLine($"Saved TIFF for {epsPath}");
        }
    }
}
