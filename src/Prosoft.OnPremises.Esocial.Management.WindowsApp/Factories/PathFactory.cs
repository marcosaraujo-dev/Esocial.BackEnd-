using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Factories
{


    [ExcludeFromCodeCoverage]
    internal static class PathFactory
    {
        public static string GetDirectoryPath(string currentPath, string path)
        {

            if (!string.IsNullOrWhiteSpace(currentPath))
            {
                return currentPath;

            }
            currentPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            currentPath = Path.Combine(currentPath, path);

            if (!Directory.Exists(currentPath))
            {
                   Directory.CreateDirectory(currentPath);
            }

            return currentPath;
        }
    }
}
