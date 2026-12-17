using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brainrot.Services
{
    public static class AppFonts
    {
        private static PrivateFontCollection _collection;
        private static readonly Dictionary<string, FontFamily> _byName =
            new Dictionary<string, FontFamily>(StringComparer.OrdinalIgnoreCase);
        private static bool _attempted;

        public static void EnsureLoaded()
        {
            if (_attempted) return;
            _attempted = true;
            try
            {
                var asm = typeof(AppFonts).Assembly;
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Brainrot", "Fonts");
                Directory.CreateDirectory(dir);

                var collection = new PrivateFontCollection();
                foreach(string resource in asm.GetManifestResourceNames())
                {
                    if (!resource.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase)) continue;

                    int marker = resource.IndexOf(".Fonts.", StringComparison.OrdinalIgnoreCase);
                    string fileName = marker >= 0
                        ? resource.Substring(marker + ".Fonts.".Length)
                        : resource.Substring(resource.LastIndexOf('.', resource.Length - 5) + 1);
                    string path = Path.Combine(dir, fileName);

                    using(Stream src = asm.GetManifestResourceStream(resource))
                    {
                        if (src == null) continue;
                        byte[] bytes = new byte[src.Length];
                        int read = 0;
                        while (read < bytes.Length)
                        {
                            int n = src.Read(bytes, read, bytes.Length - read);
                            if (n <= 0) break;
                            read += n;
                        }

                        bool stale = true;
                        try { stale = !File.Exists(path) || new FileInfo(path).Length != bytes.Length; }
                        catch { stale = true; }
                        if (stale) File.WriteAllBytes(path, bytes);
                    }
                    collection.AddFontFile(path);
                }

                _collection = collection;
                foreach (FontFamily ff in _collection.Families)
                    if (!_byName.ContainsKey(ff.Name)) _byName[ff.Name] = ff;
            }
            catch
            {

            }
        }
        public static FontFamily GetFamily(string name)
        {
            if (name == null) return null;
            FontFamily ff;
            return _byName.TryGetValue(name, out ff) ? ff : null;
        }

        public static bool AnyLoaded
        {
            get { return _byName.Count > 0; }
        }
    }
}
