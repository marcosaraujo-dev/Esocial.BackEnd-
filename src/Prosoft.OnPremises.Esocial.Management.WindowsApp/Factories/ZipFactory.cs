using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Factories
{

    [ExcludeFromCodeCoverage]
    internal static class ZipFactory
    {
        public static string Unzip(string webRoot)
        {
            webRoot = PathFactory.GetDirectoryPath(webRoot, "wwwroot");
            _ = Directory.EnumerateFiles(webRoot, "*.zip").All(zipFile =>
             {
                 try
                 {
                     using (var zip = ZipFile.Open(zipFile, ZipArchiveMode.Update))
                     {
                         foreach (var entry in zip.Entries)
                         {
                             if (string.IsNullOrEmpty(entry.Name))
                             {
                                 var dir = Path.Combine(webRoot, entry.FullName);
                                 if (!Directory.Exists(dir))
                                 {
                                     Directory.CreateDirectory(dir);
                                 }
                                 continue;
                             }
                             entry.ExtractToFile(Path.Combine(webRoot, entry.FullName), true);
                         }
                     }

                     File.SetAttributes(zipFile, FileAttributes.Normal);
                     File.Delete(zipFile);
                 }
                 catch (Exception ex)
                 {
                     Console.WriteLine(ex.ToString());
                 }

                 return true;
             });

            return webRoot;
        }
    }
}
