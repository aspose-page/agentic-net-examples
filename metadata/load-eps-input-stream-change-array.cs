// Title: Load EPS using input stream
// Description: Load EPS using input stream, change array items, save file, then add simple XMP properties and overwrite EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Paths
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output.eps";

        // Convert an image to EPS to ensure XMP placeholders exist
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Load EPS from stream
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Ensure array fields exist, then change their first items
            xmp.AddArrayItem("dc:title", new XmpValue("OriginalTitle"));
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));

            xmp.AddArrayItem("dc:creator", new XmpValue("OriginalCreator"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save EPS after changing array items
            using (FileStream outStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }

            // Add simple XMP properties
            xmp.Add("xmp:CustomString", new XmpValue("HelloWorld"));
            xmp.Add("xmp:CustomInt", new XmpValue(123));

            // Overwrite EPS with added properties
            using (FileStream outStream2 = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream2);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
