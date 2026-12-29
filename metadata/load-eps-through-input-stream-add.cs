// Title: Load EPS through an input stream
// Description: Load EPS through an input stream, add five XMP properties, and save the updated EPS output stream.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string imagePath = "data/sample.png";
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output_with_xmp.eps";

        // Create an EPS file from an image to ensure it has the required structure.
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Load the generated EPS via a stream.
        FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            // Retrieve (or create) XMP metadata.
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add five properties.
            xmp.Add("xmp:IntProp", new XmpValue(123));
            xmp.Add("xmp:DateProp", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:DoubleProp", new XmpValue(3.1415));
            xmp.Add("xmp:StringProp", new XmpValue("Sample"));
            xmp.Add("dc:creator", new XmpValue("AsposeExample"));

            // Save the EPS with updated metadata.
            using (FileStream outStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
