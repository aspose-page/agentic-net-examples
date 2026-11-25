// Title: Stream for the EPS file
// Description: Open a FileStream for the EPS file, create PsDocument, and generate a formatted XML report of extracted metadata.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string epsPath = "sample.eps";
        if (!File.Exists(epsPath))
        {
            string[] epsContent = new[]
            {
                "%!PS-Adobe-3.0 EPSF-3.0",
                "%%Creator: SampleCreator",
                "%%Title: SampleTitle",
                "%%CreationDate: (D:20231118000000)",
                "%%EndComments",
                "%%BoundingBox: 0 0 100 100",
                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke",
                "showpage"
            };
            File.WriteAllLines(epsPath, epsContent);
        }

        try
        {
            using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
            {
                PsDocument document = new PsDocument(psStream);
                XmpMetadata xmp = document.GetXmpMetadata();

                XDocument xmlDoc = new XDocument(new XElement("Metadata"));
                foreach (string key in xmp.Keys)
                {
                    var value = xmp[key];
                    string valueString = ConvertXmpValueToString(value);
                    XElement propElement = new XElement("Property",
                        new XAttribute("Name", key),
                        new XAttribute("Value", valueString));
                    xmlDoc.Root.Add(propElement);
                }

                string xmlPath = "metadata_report.xml";
                xmlDoc.Save(xmlPath);
                Console.WriteLine($"Saved {xmlPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    static string ConvertXmpValueToString(object xmpValueObj)
    {
        // The actual type is Aspose.Page.EPS.XMP.XmpValue, but we treat it via reflection to avoid missing reference.
        if (xmpValueObj == null) return string.Empty;

        var type = xmpValueObj.GetType();

        var isArrayProp = type.GetProperty("IsArray");
        var isNamedValuesProp = type.GetProperty("IsNamedValues");
        var toStringValueMethod = type.GetMethod("ToStringValue");
        var toArrayMethod = type.GetMethod("ToArray");
        var toDictionaryMethod = type.GetMethod("ToDictionary");

        bool isArray = isArrayProp != null && (bool)isArrayProp.GetValue(xmpValueObj);
        bool isNamed = isNamedValuesProp != null && (bool)isNamedValuesProp.GetValue(xmpValueObj);

        if (isArray && toArrayMethod != null)
        {
            var array = (Array)toArrayMethod.Invoke(xmpValueObj, null);
            List<string> items = new List<string>();
            foreach (var item in array)
            {
                items.Add(ConvertXmpValueToString(item));
            }
            return string.Join(", ", items);
        }
        else if (isNamed && toDictionaryMethod != null)
        {
            var dict = (System.Collections.IDictionary)toDictionaryMethod.Invoke(xmpValueObj, null);
            List<string> parts = new List<string>();
            foreach (var key in dict.Keys)
            {
                var val = dict[key];
                parts.Add($"{key}={ConvertXmpValueToString(val)}");
            }
            return string.Join("; ", parts);
        }
        else if (toStringValueMethod != null)
        {
            return (string)toStringValueMethod.Invoke(xmpValueObj, null);
        }
        else
        {
            return xmpValueObj.ToString();
        }
    }
}
