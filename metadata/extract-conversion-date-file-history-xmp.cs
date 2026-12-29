// Title: Extract the conversion date from file history in XMP metadata
// Description: Extract the conversion date from file history in XMP metadata and write it to an XML element.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Xml;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            string conversionDate = null;
            const string historyKey = "xmpMM:History";

            if (xmp.Contains(historyKey))
            {
                var historyVal = xmp[historyKey];
                if (historyVal.IsArray)
                {
                    foreach (var item in historyVal.ToArray())
                    {
                        if (item.IsNamedValues)
                        {
                            var dict = item.ToDictionary();
                            if (dict.ContainsKey("stEvt:action") &&
                                dict["stEvt:action"].ToStringValue().Equals("converted", StringComparison.OrdinalIgnoreCase))
                            {
                                if (dict.ContainsKey("stEvt:when"))
                                {
                                    conversionDate = dict["stEvt:when"].ToStringValue();
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("Metadata");
            xmlDoc.AppendChild(root);
            XmlElement dateElem = xmlDoc.CreateElement("ConversionDate");
            dateElem.InnerText = conversionDate ?? string.Empty;
            root.AppendChild(dateElem);

            string outputPath = "conversion_date.xml";
            xmlDoc.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
