// Title: Convert a JPG image to EPS
// Description: Convert a JPG image to EPS, deriving its physical dimensions from pixel dimensions and resolution.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Text;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.eps";

        int widthPixels = 0;
        int heightPixels = 0;
        int dpiX = 72;
        int dpiY = 72;

        using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (BinaryReader br = new BinaryReader(fs))
        {
            // Verify SOI marker
            if (br.ReadByte() != 0xFF || br.ReadByte() != 0xD8)
                throw new InvalidDataException("Not a JPEG file.");

            bool foundSOF = false;
            while (!foundSOF && br.BaseStream.Position < br.BaseStream.Length)
            {
                // Find next marker
                byte b;
                do
                {
                    b = br.ReadByte();
                } while (b != 0xFF);

                // Skip any fill bytes (0xFF)
                byte marker;
                do
                {
                    marker = br.ReadByte();
                } while (marker == 0xFF);

                // EOI
                if (marker == 0xD9)
                    break;

                // Read segment length
                ushort length = (ushort)((br.ReadByte() << 8) | br.ReadByte());
                int dataLen = length - 2;

                if (marker == 0xE0) // APP0 - possible JFIF
                {
                    byte[] data = br.ReadBytes(dataLen);
                    if (data.Length >= 14 && Encoding.ASCII.GetString(data, 0, 5) == "JFIF\0")
                    {
                        byte units = data[7];
                        ushort xDensity = (ushort)((data[8] << 8) | data[9]);
                        ushort yDensity = (ushort)((data[10] << 8) | data[11]);

                        if (units == 1) // DPI
                        {
                            if (xDensity != 0) dpiX = xDensity;
                            if (yDensity != 0) dpiY = yDensity;
                        }
                        else if (units == 2) // pixels per cm
                        {
                            if (xDensity != 0) dpiX = (int)Math.Round(xDensity * 2.54);
                            if (yDensity != 0) dpiY = (int)Math.Round(yDensity * 2.54);
                        }
                    }
                }
                else if (marker == 0xC0 || marker == 0xC2) // SOF0 or SOF2
                {
                    byte[] data = br.ReadBytes(dataLen);
                    // data[0] = precision
                    heightPixels = (data[1] << 8) | data[2];
                    widthPixels = (data[3] << 8) | data[4];
                    foundSOF = true;
                }
                else
                {
                    // Skip segment data
                    br.BaseStream.Seek(dataLen, SeekOrigin.Current);
                }
            }
        }

        if (widthPixels == 0 || heightPixels == 0)
            throw new InvalidDataException("Could not determine image dimensions.");

        // Compute page size in points (1 point = 1/72 inch)
        int pageWidthPoints = (int)Math.Round(widthPixels * 72.0 / dpiX);
        int pageHeightPoints = (int)Math.Round(heightPixels * 72.0 / dpiY);

        PsSaveOptions saveOptions = new PsSaveOptions();
        saveOptions.PageSize = new Size(pageWidthPoints, pageHeightPoints);

        PsDocument.SaveImageAsEps(inputPath, outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
