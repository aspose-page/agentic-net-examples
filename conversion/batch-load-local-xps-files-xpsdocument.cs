// Title: Batch load local XPS files with XpsDocument
// Description: Batch load local XPS files with XpsDocument, render each to BMP using image save options, and save the BMP files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, image, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;
using Aspose.Page.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        string dataDir = Path.Combine("data");
        if (!Directory.Exists(dataDir))
            throw new DirectoryNotFoundException($"Data directory not found: {dataDir}");

        string[] xpsFiles = Directory.GetFiles(dataDir, "*.xps");
        if (xpsFiles.Length == 0)
            throw new FileNotFoundException("No XPS files found in data directory.");

        foreach (string xpsPath in xpsFiles)
        {
            // Load XPS document
            XpsDocument document = new XpsDocument(xpsPath, new XpsLoadOptions());

            // Set BMP save options (default options are sufficient)
            BmpSaveOptions options = new BmpSaveOptions();

            // Render to BMP byte arrays
            byte[][][] bmpData = document.SaveAsImageBytes(options);

            // Save each page as a BMP file
            for (int partition = 0; partition < bmpData.Length; partition++)
            {
                for (int page = 0; page < bmpData[partition].Length; page++)
                {
                    byte[] bmpBytes = bmpData[partition][page];
                    string outputFileName = $"{Path.GetFileNameWithoutExtension(xpsPath)}_p{partition + 1}_{page + 1}.bmp";
                    string outputPath = Path.Combine(".", outputFileName);
                    File.WriteAllBytes(outputPath, bmpBytes);
                    Console.WriteLine($"Saved {outputPath}");
                }
            }
        }
    }
}
