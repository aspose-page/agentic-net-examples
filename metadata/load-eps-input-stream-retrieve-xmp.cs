// Title: Load an EPS input stream
// Description: Load an EPS input stream, retrieve XMP property values, and save those values in a local text report.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        string epsPath = "sample.eps";
        if (!File.Exists(epsPath))
        {
            string[] epsContent = new string[]
            {
                "%!PS-Adobe-3.0 EPSF-3.0",
                "%%Creator: SampleCreator",
                "%%Title: Sample EPS",
                "%%CreationDate: D:20231118000000",
                "%%BoundingBox: 0 0 100 100",
                "%%EndComments",
                "newpath",
                "0 0 moveto",
                "100 0 lineto",
                "100 100 lineto",
                "0 100 lineto",
                "closepath",
                "stroke",
                "showpage",
                "%%EOF"
            };
            File.WriteAllLines(epsPath, epsContent);
        }

        using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            List<string> lines = new List<string>();
            foreach (string key in xmp.Keys)
            {
                var value = xmp[key];
                string valueString;
                try
                {
                    // Attempt to get a readable string representation
                    valueString = value.ToStringValue();
                }
                catch
                {
                    valueString = value.ToString();
                }
                lines.Add($"{key}: {valueString}");
            }

            string reportPath = "xmp_report.txt";
            File.WriteAllLines(reportPath, lines);
            Console.WriteLine($"Saved {reportPath}");
        }
    }
}
