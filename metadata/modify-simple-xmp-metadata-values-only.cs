// Title: Modify simple XMP metadata values only
// Description: Modify simple XMP metadata values only and save EPS with changed metadata.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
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
        // Paths
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output_modified.eps";

        // Convert image to EPS to ensure proper structure
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify simple metadata values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("dc:title", new XmpValue("NewTitle"));

            // Save EPS with updated metadata
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
