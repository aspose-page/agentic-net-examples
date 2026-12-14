// Title: Load a Type3 font from a path
// Description: Load a Type3 font from a path, convert to TTF, and save the TTF using a string file path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string fontPath = Path.Combine("data", "sample.type3.ps");
        string ttfPath = "sample3.ttf";

        using (FileStream ttfStream = new FileStream(ttfPath, FileMode.Create, FileAccess.Write))
        {
            new PsDocument().ConvertType3FontToTTF(fontPath, ttfStream);
        }

        Console.WriteLine($"Saved {ttfPath}");
    }
}
