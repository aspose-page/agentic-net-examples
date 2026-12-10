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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        string nestedDir = Path.Combine(dataDir, "nested");
        Directory.CreateDirectory(nestedDir);

        string sourceFile = Path.Combine(dataDir, "sample.emf");
        string nestedFile = Path.Combine(nestedDir, "sample.emf");
        if (!File.Exists(nestedFile))
        {
            File.Copy(sourceFile, nestedFile, true);
        }

        string outputFile = Path.Combine(dataDir, "sample.eps");

        try
        {
            PsDocument.SaveImageAsEps(nestedFile, outputFile, new PsSaveOptions());
            Console.WriteLine($"Saved {outputFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
