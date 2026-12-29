// Title: Batch convert multiple XPS files to BMP while using default ImageSaveOptions
// Description: Batch convert multiple XPS files to BMP while using default ImageSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string dataFolder = "data";
        string[] xpsFiles = Directory.GetFiles(dataFolder, "*.xps");
        if (xpsFiles.Length == 0)
        {
            Console.WriteLine("No XPS files found in data folder.");
            return;
        }

        string outputFolder = "output";
        Directory.CreateDirectory(outputFolder);

        foreach (string xpsPath in xpsFiles)
        {
            var document = new XpsDocument(xpsPath);
            var options = new BmpSaveOptions(); // default options for BMP

            string baseName = Path.GetFileNameWithoutExtension(xpsPath);
            string template = $"{baseName}_{{0}}_{{1}}.bmp";

            document.SaveAsImage(options, outputFolder, template);
            Console.WriteLine($"Saved BMP images for {xpsPath} to {outputFolder}");
        }
    }
}
