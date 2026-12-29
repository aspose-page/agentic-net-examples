// Title: Iterate over XPS files
// Description: Iterate over XPS files, load each with XpsDocument, and batch convert to PNG while using default settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        if (!Directory.Exists(dataDir))
        {
            Console.WriteLine($"Directory '{dataDir}' not found.");
            return;
        }

        string[] xpsFiles = Directory.GetFiles(dataDir, "*.xps");
        foreach (string xpsPath in xpsFiles)
        {
            XpsDocument document = new XpsDocument(xpsPath);
            var options = new PngSaveOptions(); // default settings

            byte[][][] pages = document.SaveAsImageBytes(options);

            for (int i = 0; i < pages.Length; i++)
            {
                for (int j = 0; j < pages[i].Length; j++)
                {
                    string outputFile = $"{Path.GetFileNameWithoutExtension(xpsPath)}_{i + 1}_{j + 1}.png";
                    File.WriteAllBytes(outputFile, pages[i][j]);
                    Console.WriteLine($"Saved {outputFile}");
                }
            }
        }
    }
}
