// Title: Create a PsSaveOptions instance
// Description: Create a PsSaveOptions instance, then reuse it to convert multiple EMF images to EPS in a batch process.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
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
        string[] emfFiles = Directory.GetFiles(dataDir, "*.emf");
        if (emfFiles.Length == 0)
        {
            Console.WriteLine("No EMF files found.");
            return;
        }

        string outputDir = "output";
        Directory.CreateDirectory(outputDir);

        PsSaveOptions saveOptions = new PsSaveOptions();

        foreach (string emfPath in emfFiles)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(emfPath);
            string epsPath = Path.Combine(outputDir, fileNameWithoutExt + ".eps");

            PsDocument.SaveImageAsEps(emfPath, epsPath, saveOptions);
            Console.WriteLine($"Saved {epsPath}");
        }
    }
}
