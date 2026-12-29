// Title: Load a JPG image via FileStream
// Description: Load a JPG image via FileStream, convert to EPS, embed XMP metadata, and write the EPS to a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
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
        string inputJpgPath = "data/sample.jpg";
        string outputEpsPath = "output.eps";

        // Load JPG via FileStream and convert to EPS in a memory stream
        using (FileStream jpgStream = new FileStream(inputJpgPath, FileMode.Open, FileAccess.Read))
        using (MemoryStream epsMemory = new MemoryStream())
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(jpgStream, epsMemory, saveOptions);

            // Prepare the EPS stream for reading
            epsMemory.Position = 0;

            // Open the generated EPS as a PsDocument
            PsDocument epsDoc = new PsDocument(epsMemory);

            // Get (or create) XMP metadata and add a title
            XmpMetadata xmp = epsDoc.GetXmpMetadata();
            xmp.Add("dc:title", new XmpValue("Converted JPG"));

            // Save the EPS with embedded XMP metadata to a file stream
            using (FileStream outStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
