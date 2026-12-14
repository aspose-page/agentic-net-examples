// Title: Convert an EMF image located in a nested folder to EPS
// Description: Convert an EMF image located in a nested folder to EPS and store result in a sibling directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare nested input folder and copy the sample EMF there
        string nestedDir = Path.Combine("data", "nested");
        Directory.CreateDirectory(nestedDir);
        string sourceEmf = Path.Combine("data", "sample.emf");
        if (!File.Exists(sourceEmf))
        {
            Console.WriteLine($"Source EMF not found: {sourceEmf}");
            return;
        }
        string nestedEmf = Path.Combine(nestedDir, "sample.emf");
        File.Copy(sourceEmf, nestedEmf, true);

        // Prepare sibling output folder
        string outputDir = Path.Combine("data", "converted");
        Directory.CreateDirectory(outputDir);
        string outputEps = Path.Combine(outputDir, "sample.eps");

        try
        {
            // Convert EMF to EPS
            PsDocument.SaveImageAsEps(nestedEmf, outputEps, new PsSaveOptions());
            Console.WriteLine($"Saved {outputEps}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
