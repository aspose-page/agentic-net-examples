// Title: Load a GIF image
// Description: Load a GIF image, convert it with default PsSaveOptions, and save the EPS file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string gifPath = "input.gif";
        string epsPath = "output.eps";

        // Create a minimal 1x1 GIF if it does not exist
        if (!File.Exists(gifPath))
        {
            byte[] gifBytes = Convert.FromBase64String(
                "R0lGODdhAQABAPAAAP///wAAACH5BAAAAAAALAAAAAABAAEAAAICRAEAOw==");
            File.WriteAllBytes(gifPath, gifBytes);
        }

        try
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(gifPath, epsPath, options);
            Console.WriteLine($"Saved {epsPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
