// Title: Extract specific metadata properties from XMP XML
// Description: Extract specific metadata properties from XMP XML and save them as key‑value pairs in a plain text file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Prepare a simple EPS file with some PS comments
        string epsPath = "sample.eps";
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                            "%%Creator: TestCreator\n" +
                            "%%CreateDate: D:20231101\n" +
                            "%%Title: Sample EPS\n" +
                            "%%BoundingBox: 0 0 100 100\n" +
                            "%%EndComments\n" +
                            "showpage\n";
        File.WriteAllText(epsPath, epsContent);

        // Open the EPS file
        using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);
            // Get XMP metadata (will be created from PS comments if absent)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Define the metadata keys we want to extract
            string[] keys = new[]
            {
                "xmp:CreatorTool",
                "xmp:CreateDate",
                "dc:format",
                "xmpMM:DocumentID",
                "dc:title",
                "dc:creator"
            };

            var lines = new List<string>();
            foreach (string key in keys)
            {
                if (xmp.Contains(key))
                {
                    var value = xmp[key];
                    string stringValue = value.ToStringValue();
                    lines.Add($"{key}={stringValue}");
                }
            }

            // Save key‑value pairs to a plain text file
            string outputPath = "metadata.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
