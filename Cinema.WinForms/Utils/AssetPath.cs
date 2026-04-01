using System;
using System.IO;

namespace Cinemaa.Utils
{
    internal static class AssetPath
    {
        public static string BaseAssetsDir =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");

        public static string Resolve(string relativeOrDbPath)
        {
            if (string.IsNullOrWhiteSpace(relativeOrDbPath)) return null;

            string p = relativeOrDbPath.Trim();

            if (Path.IsPathRooted(p)) return p;

            p = p.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            while (p.StartsWith("" + Path.DirectorySeparatorChar)) p = p.Substring(1);

            // Common DB values are like "Img\foo.png" or "Img2\bar.jpg".
            // They should resolve under the runtime Assets folder.
            return Path.Combine(BaseAssetsDir, p);
        }
    }
}

