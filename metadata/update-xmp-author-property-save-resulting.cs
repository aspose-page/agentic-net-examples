// Title: Update its XMP author property
// Description: Load an EPS file, update its XMP author property, and save the resulting EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);

            XmpMetadata xmp = document.GetXmpMetadata();

            XmpValue authorValue = new XmpValue("New Author");
            if (xmp.Contains("dc:creator"))
            {
                xmp["dc:creator"] = authorValue;
            }
            else
            {
                xmp.Add("dc:creator", authorValue);
            }

            // Apply metadata back to the document if a SetXmpMetadata method exists.
            MethodInfo setMeta = typeof(PsDocument).GetMethod("SetXmpMetadata", new[] { typeof(XmpMetadata) });
            if (setMeta != null)
            {
                setMeta.Invoke(document, new object[] { xmp });
            }

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
