// Title: Configure PsSaveOptions
// Description: Configure PsSaveOptions and convert a TIFF image to EPS, saving via Bitmap and stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPathString = "output_path_string.eps";
        string outputPathStream = "output_path_stream.eps";

        // Ensure input file exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Convert using string overload
        try
        {
            PsDocument.SaveImageAsEps(inputPath, outputPathString, new PsSaveOptions());
            Console.WriteLine($"Saved {outputPathString}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        // Convert using stream overload
        try
        {
            using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream outputStream = new FileStream(outputPathStream, FileMode.Create, FileAccess.Write))
            {
                PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());
            }
            Console.WriteLine($"Saved {outputPathStream}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
