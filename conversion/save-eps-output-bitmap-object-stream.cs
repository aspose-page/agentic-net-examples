// Title: Save EPS output using Bitmap object with stream after converting a PNG image
// Description: Save EPS output using Bitmap object with stream after converting a PNG image.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // A minimal 1x1 red PNG image (base64 encoded)
        const string pngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAADUlEQVR4nGMAAQAABQABDQottAAAAABJRU5ErkJggg==";
        byte[] pngBytes = Convert.FromBase64String(pngBase64);

        using (var pngStream = new MemoryStream(pngBytes))
        using (var epsStream = new MemoryStream())
        {
            // Ensure the input stream is positioned at the beginning
            pngStream.Position = 0;

            // Default options are sufficient for this example
            var options = new PsSaveOptions();

            // Convert the PNG image to EPS and write to the output stream
            PsDocument.SaveImageAsEps(pngStream, epsStream, options);

            // Save the EPS data to a file
            string epsPath = "output.eps";
            File.WriteAllBytes(epsPath, epsStream.ToArray());
            Console.WriteLine($"Saved {epsPath}");
        }
    }
}
