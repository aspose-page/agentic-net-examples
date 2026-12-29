// Title: Save EPS generated from a PNG image to a file using a string path for output location
// Description: Save EPS generated from a PNG image to a file using a string path for output location.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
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
        string pngPath = "input.png";
        string epsPath = "output.eps";

        // Minimal 1x1 transparent PNG (base64 encoded)
        string base64Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/5+BFwAE/wJ/6VhZAAAAAElFTkSuQmCC";
        File.WriteAllBytes(pngPath, Convert.FromBase64String(base64Png));

        var options = new PsSaveOptions();

        try
        {
            PsDocument.SaveImageAsEps(pngPath, epsPath, options);
            Console.WriteLine($"Saved {epsPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
