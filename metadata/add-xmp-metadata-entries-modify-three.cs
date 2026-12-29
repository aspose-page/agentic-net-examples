// Title: Add new XMP metadata entries
// Description: Add new XMP metadata entries and modify three simple values before saving.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify three simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp["dc:title"] = new XmpValue("New Title");
            if (xmp.Contains("dc:creator"))
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            else
                xmp.AddArrayItem("dc:creator", new XmpValue("NewCreator"));

            // Add new array item
            if (xmp.Contains("dc:subject"))
                xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));
            else
                xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));

            // Add new property
            xmp.Add("xmp:Intg1", new XmpValue(123));

            // Add named value to existing structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
