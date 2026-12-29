// Title: Convert an EMF image located in a nested folder to EPS
// Description: Convert an EMF image located in a nested folder to EPS and store result in a sibling directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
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
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "data";
            string nestedDir = Path.Combine(dataDir, "nested");
            Directory.CreateDirectory(nestedDir);

            string sourceEmf = Path.Combine(dataDir, "sample.emf");
            string nestedEmf = Path.Combine(nestedDir, "sample.emf");
            File.Copy(sourceEmf, nestedEmf, true);

            string outputDir = Path.Combine(dataDir, "converted");
            Directory.CreateDirectory(outputDir);
            string outputEps = Path.Combine(outputDir, "sample.eps");

            var options = new PsSaveOptions();

            PsDocument.SaveImageAsEps(nestedEmf, outputEps, options);

            Console.WriteLine($"Saved {outputEps}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
