// Title: Call SaveImageToEps for a GIF input stream
// Description: Call SaveImageToEps for a GIF input stream and EPS output stream, supplying a custom PsSaveOptions object.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Minimal 1x1 pixel GIF (transparent)
        const string base64Gif = "R0lGODdhAQABAIAAAAUEBAAAACwAAAAAAQABAAACAkQBADs=";
        byte[] gifBytes = Convert.FromBase64String(base64Gif);

        // Prepare input and output streams
        using (var inputStream = new MemoryStream(gifBytes))
        using (var outputStream = new FileStream("output.eps", FileMode.Create, FileAccess.Write))
        {
            // Create custom save options
            var options = new PsSaveOptions();
            // Example customizations (optional)
            options.Transparent = true;
            options.EmbedFonts = false;

            // Convert GIF to EPS
            PsDocument.SaveImageAsEps(inputStream, outputStream, options);
        }

        Console.WriteLine("Saved output.eps");
    }
}
