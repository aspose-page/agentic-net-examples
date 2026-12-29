// Title: Stream objects for an EMF source
// Description: Create FileStream objects for an EMF source and EPS destination, then call SaveImageToEps.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string sourcePath = "data/sample.emf";
        string destPath = "output.eps";

        using (FileStream srcStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
        using (FileStream destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(srcStream, destStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {destPath}");
    }
}
