// Title: Batch convert GIF files using one PsSaveOptions configuration
// Description: Batch convert GIF files using one PsSaveOptions configuration and the stream overload of SaveImageToEps for all files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        if (!Directory.Exists(dataDir))
        {
            Console.WriteLine($"Data directory '{dataDir}' not found.");
            return;
        }

        string[] gifFiles = Directory.GetFiles(dataDir, "*.gif");
        if (gifFiles.Length == 0)
        {
            Console.WriteLine("No GIF files found to convert.");
            return;
        }

        PsSaveOptions options = new PsSaveOptions();

        foreach (string gifPath in gifFiles)
        {
            string outputFileName = Path.GetFileNameWithoutExtension(gifPath) + ".eps";
            using (FileStream inputStream = new FileStream(gifPath, FileMode.Open, FileAccess.Read))
            using (FileStream outputStream = new FileStream(outputFileName, FileMode.Create, FileAccess.Write))
            {
                PsDocument.SaveImageAsEps(inputStream, outputStream, options);
            }
            Console.WriteLine($"Saved {outputFileName}");
        }
    }
}
