// Title: Retrieve XMP metadata
// Description: Retrieve XMP metadata, modify multiple values, and save the EPS with changes to update information.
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
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Simple value changes
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = now;
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("dc:title", new XmpValue("NewTitle"));

            // Array modifications
            if (!xmp.Contains("dc:subject"))
            {
                xmp.Add("dc:subject", new XmpValue("InitialSubject"));
            }
            xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));

            // Named value modifications in a structure
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            // Custom namespace and property
            if (!xmp.Contains("ex:Reviewer"))
            {
                xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
                xmp.Add("ex:Reviewer", new XmpValue("QA"));
            }

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
