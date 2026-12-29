// Title: Iterate over EMF files in a folder
// Description: Iterate over EMF files in a folder, convert each to EPS with default PsSaveOptions, and save to folder.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputFolder = "data";
        string outputFolder = "output";

        Directory.CreateDirectory(outputFolder);

        foreach (string emfPath in Directory.GetFiles(inputFolder, "*.emf"))
        {
            string fileName = Path.GetFileNameWithoutExtension(emfPath);
            string epsPath = Path.Combine(outputFolder, fileName + ".eps");

            PsDocument.SaveImageAsEps(emfPath, epsPath, new PsSaveOptions());

            Console.WriteLine($"Saved {epsPath}");
        }
    }
}
