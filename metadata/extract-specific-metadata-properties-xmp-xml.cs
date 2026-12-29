// Title: Extract specific metadata properties from XMP XML
// Description: Extract specific metadata properties from XMP XML and save them as key‑value pairs in a plain text file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "metadata.txt";

        // Open EPS file
        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Load document
            PsDocument document = new PsDocument(psStream);

            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Define keys to extract
            string[] keys = new string[]
            {
                "xmp:CreatorTool",
                "xmp:CreateDate",
                "dc:format",
                "xmpMM:DocumentID",
                "dc:title",
                "dc:creator"
            };

            List<string> lines = new List<string>();

            foreach (string key in keys)
            {
                if (xmp.Contains(key))
                {
                    // Convert value to string representation
                    string value = xmp[key].ToStringValue();
                    lines.Add($"{key}={value}");
                }
                else
                {
                    lines.Add($"{key}=<not present>");
                }
            }

            // Write key-value pairs to text file
            File.WriteAllLines(outputPath, lines);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
