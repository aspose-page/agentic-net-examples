// Title: Load an EPS input stream
// Description: Load an EPS input stream, retrieve XMP property values, and save those values in a local text report.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string reportPath = "xmp_report.txt";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            using (StreamWriter writer = new StreamWriter(reportPath))
            {
                foreach (string key in xmp.Keys)
                {
                    var value = xmp[key];
                    string line;
                    if (value == null)
                    {
                        line = $"{key}=null";
                    }
                    else
                    {
                        line = $"{key}={value.ToStringValue()}";
                    }
                    writer.WriteLine(line);
                }
            }
        }

        Console.WriteLine($"Saved {reportPath}");
    }
}
