// Title: Load EPS
// Description: Load EPS, modify four simple XMP metadata values, then save updated EPS file.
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
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output.eps";

        // Convert image to EPS to ensure proper structure for XMP injection
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS, modify XMP metadata, and save the result
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify four simple metadata values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("dc:title", new XmpValue("NewTitle"));
            xmp.Add("xmp:CustomProp", new XmpValue("CustomValue"));

            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
