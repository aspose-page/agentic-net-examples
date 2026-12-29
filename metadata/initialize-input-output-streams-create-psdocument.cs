// Title: Initialize input
// Description: Initialize input and output streams, create PsDocument, add simple XMP properties, then save updated EPS.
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
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Paths
        string inputImagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output.eps";

        // Convert image to EPS to obtain a proper EPS structure
        PsDocument.SaveImageAsEps(inputImagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            // Create PsDocument from input stream
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates new if absent)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add simple XMP properties
            xmp.Add("dc:title", new XmpValue("Sample EPS"));
            xmp.Add("dc:creator", new XmpValue("Aspose"));
            xmp.Add("xmp:CreateDate", new XmpValue(DateTime.UtcNow));

            // Save updated EPS to output stream
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        // Clean up temporary file
        if (File.Exists(tempEpsPath))
        {
            File.Delete(tempEpsPath);
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
