// Title: Wrap a PNG image in a PsDocument canvas
// Description: Wrap a PNG image in a PsDocument canvas and generate an EPS file preserving original size.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string pngPath = "input.png";
        string epsPath = "output.eps";

        // Create a minimal 1x1 pixel PNG (transparent) if it does not exist
        if (!File.Exists(pngPath))
        {
            byte[] pngBytes = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");
            File.WriteAllBytes(pngPath, pngBytes);
        }

        // Determine PNG dimensions without System.Drawing
        (int width, int height) = GetPngDimensions(pngPath);

        // Set page size matching the PNG dimensions
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Size(width, height);

        // Convert PNG to EPS preserving original size
        PsDocument.SaveImageAsEps(pngPath, epsPath, options);

        Console.WriteLine($"Saved {epsPath}");
    }

    // Reads PNG header to extract width and height (big‑endian 32‑bit integers)
    private static (int width, int height) GetPngDimensions(string filePath)
    {
        using (FileStream fs = File.OpenRead(filePath))
        using (BinaryReader br = new BinaryReader(fs))
        {
            // PNG signature (8 bytes)
            byte[] signature = br.ReadBytes(8);
            if (signature.Length != 8 ||
                signature[0] != 0x89 || signature[1] != 0x50 || signature[2] != 0x4E ||
                signature[3] != 0x47 || signature[4] != 0x0D || signature[5] != 0x0A ||
                signature[6] != 0x1A || signature[7] != 0x0A)
            {
                throw new InvalidDataException("Not a valid PNG file.");
            }

            // Read the first chunk length and type
            uint length = ReadBigEndianUInt32(br);
            string chunkType = new string(br.ReadChars(4));
            if (chunkType != "IHDR")
                throw new InvalidDataException("PNG IHDR chunk not found.");

            // Width and height are the next two 4‑byte big‑endian integers
            uint width = ReadBigEndianUInt32(br);
            uint height = ReadBigEndianUInt32(br);

            return ((int)width, (int)height);
        }
    }

    private static uint ReadBigEndianUInt32(BinaryReader br)
    {
        byte[] bytes = br.ReadBytes(4);
        if (bytes.Length != 4)
            throw new EndOfStreamException();
        return ((uint)bytes[0] << 24) |
               ((uint)bytes[1] << 16) |
               ((uint)bytes[2] << 8) |
               bytes[3];
    }
}
