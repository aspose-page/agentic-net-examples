// Title: Load EPS
// Description: Load EPS, modify several XMP metadata entries, and save the updated EPS file with new information.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;

            if (!xmp.Contains("dc:creator"))
                xmp.Add("dc:creator", new XmpValue("NewCreator"));
            else
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            if (!xmp.Contains("dc:title"))
                xmp.Add("dc:title", new XmpValue("NewTitle"));
            else
                xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));

            // Add an item to dc:subject array
            if (!xmp.Contains("dc:subject"))
                xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));
            else
                xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));

            // Change named values in a structure
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
