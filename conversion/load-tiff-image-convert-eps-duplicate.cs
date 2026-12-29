// Title: Load a TIFF image
// Description: Load a TIFF image, convert to EPS, duplicate the EPS file, and save both copies using file paths.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputTiff = Path.Combine("data", "sample.tif");
        string epsPath1 = "sample_converted.eps";
        string epsPath2 = "sample_converted_copy.eps";

        try
        {
            // Convert TIFF to EPS
            PsDocument.SaveImageAsEps(inputTiff, epsPath1, new PsSaveOptions());

            // Duplicate the EPS file
            File.Copy(epsPath1, epsPath2, true);

            Console.WriteLine($"Saved {epsPath1}");
            Console.WriteLine($"Saved {epsPath2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
