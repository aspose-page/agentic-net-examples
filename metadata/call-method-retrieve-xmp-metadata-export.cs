// Title: Call method to retrieve XMP metadata
// Description: Load an EPS file, call method to retrieve XMP metadata, and export it to a structured XML file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Xml;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string epsPath = "input.eps";
        string xmlPath = "metadata.xml";

        // Create a minimal EPS file if it does not exist
        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\n";
            File.WriteAllText(epsPath, epsContent);
        }

        FileStream epsStream = null;
        try
        {
            epsStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read);
            PsDocument document = new PsDocument(epsStream);

            // Retrieve XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Build XML representation
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("XmpMetadata");
            xmlDoc.AppendChild(root);

            foreach (string key in xmp.Keys)
            {
                var value = xmp[key]; // XmpValue
                string valueString = value.ToStringValue();

                XmlElement prop = xmlDoc.CreateElement("Property");
                prop.SetAttribute("Name", key);
                prop.InnerText = valueString;
                root.AppendChild(prop);
            }

            xmlDoc.Save(xmlPath);
            Console.WriteLine($"Saved {xmlPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
        finally
        {
            if (epsStream != null)
                epsStream.Close();
        }
    }
}
