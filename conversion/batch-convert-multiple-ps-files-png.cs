// Title: Batch convert multiple PS files to PNG while using default ImageSaveOptions settings
// Description: Batch convert multiple PS files to PNG while using default ImageSaveOptions settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataFolder = "data";
        if (!Directory.Exists(dataFolder))
            throw new DirectoryNotFoundException($"Folder '{dataFolder}' not found.");

        string[] psFiles = Directory.GetFiles(dataFolder, "*.ps");
        if (psFiles.Length == 0)
            throw new FileNotFoundException("No PS files found in the data folder.");

        foreach (string psPath in psFiles)
        {
            // Load the PostScript document
            var document = new PsDocument(psPath);

            // Use default image save options (PNG format)
            var options = new ImageSaveOptions();

            // Convert all pages to PNG byte arrays
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page as a separate PNG file
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outputFileName = $"{Path.GetFileNameWithoutExtension(psPath)}_page{i + 1}.png";
                File.WriteAllBytes(outputFileName, imagesBytes[i]);
                Console.WriteLine($"Saved {outputFileName}");
            }
        }
    }
}
