// Title: Read a JPG stream
// Description: Read a JPG stream, convert to EPS with PsSaveOptions, add XMP metadata, and write EPS to a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string jpgPath = "data/sample.jpg";
        string outputPath = "output.eps";

        // Convert JPG to EPS in a memory stream
        using (FileStream jpgStream = File.OpenRead(jpgPath))
        using (MemoryStream epsMemory = new MemoryStream())
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(jpgStream, epsMemory, saveOptions);
            epsMemory.Position = 0;

            // Load EPS document to add XMP metadata
            PsDocument psDoc = new PsDocument(epsMemory);
            XmpMetadata xmp = psDoc.GetXmpMetadata();

            // Add or modify metadata entries
            xmp["dc:title"] = new XmpValue("Converted from JPG");
            xmp["xmp:CreatorTool"] = new XmpValue("Aspose.Page Example");

            // Save the EPS with metadata to another memory stream
            using (MemoryStream finalEps = new MemoryStream())
            {
                psDoc.Save(finalEps);
                File.WriteAllBytes(outputPath, finalEps.ToArray());
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
