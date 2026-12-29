// Title: Save a PNG image as EPS using default PsSaveOptions with standard settings
// Description: Save a PNG image as EPS using default PsSaveOptions with standard settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/working-with-ps/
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
        string pngPath = "input.png";
        string epsPath = "output.eps";

        // Minimal 1x1 transparent PNG (base64 encoded)
        byte[] pngData = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");

        File.WriteAllBytes(pngPath, pngData);

        var options = new PsSaveOptions(); // default options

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
