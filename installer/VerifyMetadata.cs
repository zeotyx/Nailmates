using System;
using System.Diagnostics;
using System.IO;

class VerifyMetadata {
    static int Main(string[] args) {
        var info = FileVersionInfo.GetVersionInfo(Path.GetFullPath(args[0]));
        var version = args[1];
        Console.WriteLine("{0} | {1} | {2} | {3}", info.CompanyName, info.ProductName, info.FileDescription, info.ProductVersion);
        if (info.CompanyName == "zeotyx" && info.ProductName == "Nailmates" &&
            info.FileDescription == "Nailmates Installer" && info.ProductVersion == version &&
            info.FileVersion == version + ".0" && info.OriginalFilename == Path.GetFileName(args[0])) return 0;
        Console.Error.WriteLine("Installer identity or version mismatch");
        return 1;
    }
}
