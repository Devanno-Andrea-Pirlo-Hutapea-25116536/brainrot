using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using UglyToad.PdfPig;

namespace Brainrot.Services
{
    public static class MaterialExtractor
    {
        public static string Extract(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new Exception("File materi tidak ditemukan: " + path);
            long size = new FileInfo(path).Length;
            if (size > 25L * 1024 * 1024)
                throw new Exception("File materi terlalu besar (" + (size / (1024 * 1024)) +
                    " MB). Maksimal 25 MB, potong materinya dulu.");

            string ext = Path.GetExtension(path).ToLowerInvariant();
            switch(ext)
            {
                case ".txt":
                    return File.ReadAllText(path);
                case ".pdf":
                    return ExtractPdf(path);
                case ".docx":
                    return ExtractDocx(path);
                case ".pptx":
                    return ExtractPptx(path);
                default:
                    throw new Exception("Format file '" + ext + "' belum didukung. Gunakan file .txt, .pdf, .docx, atau .pptx");
            }
        }

        private static string ExtractPdf(string path)
        {
            var sb = new StringBuilder();
            using (PdfDocument doc = PdfDocument.Open(path))
            {
                foreach (var page in doc.GetPages())
                {
                    sb.AppendLine(page.Text);
                }
            }
            string text = sb.ToString().Trim();
            if (text.Length == 0)
                throw new Exception("Tidak ada teks yang bisa dibaca dari PDF ini (kemungkinan PDF hasil scan/gambar).");
            return text;
        }

        private static string ExtractDocx(string path)
        {
            XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
            using (var zip = ZipFile.OpenRead(path))
            {
                var entry = zip.GetEntry("word/document.xml");
                if (entry == null) throw new Exception("File .docx tidak valid: word/document.xml tidak ditemukan.");
                using (var stream = entry.Open())
                {
                    var doc = XDocument.Load(stream);
                    var sb = new StringBuilder();
                    foreach (var p in doc.Descendants(w + "p"))
                    {
                        var line = new StringBuilder();
                        foreach (var t in p.Descendants(w + "t")) line.Append(t.Value);
                        sb.AppendLine(line.ToString());
                    }
                    string text = sb.ToString().Trim();
                    if (text.Length == 0) throw new Exception("Tidak ada teks yang bisa dibaca dari file .docx ini.");
                    return text;
                }
            }
        }

        private static string ExtractPptx(string path)
        {
            XNamespace a = "http://schemas.openxmlformats.org/drawingml/2006/main";
            using (var zip = ZipFile.OpenRead(path))
            {
                var slides = new List<(int Number, ZipArchiveEntry)>();
                foreach (var entry in zip.Entries)
                {
                    var m = Regex.Match(entry.FullName, @"^ppt/slides/slide(\d+)\.xml$");
                    if (m.Success) slides.Add((int.Parse(m.Groups[1].Value), entry));
                }
                slides.Sort((x, y) => x.Number.CompareTo(y.Number));
                if (slides.Count == 0)
                    throw new Exception("File .pptx tidak valid: tidak ditemukan slide (ppt/slides/slideN.xml).");

                var sb = new StringBuilder();
                foreach (var (number, entry) in slides)
                {
                    var runs = new List<string>();
                    using (var stream = entry.Open())
                    {
                        var doc = XDocument.Load(stream);
                        foreach (var t in doc.Descendants(a + "t"))
                            if (!string.IsNullOrWhiteSpace(t.Value)) runs.Add(t.Value.Trim());
                    }
                    if (sb.Length > 0) sb.AppendLine().AppendLine();
                    sb.AppendLine("--- Slide " + number + " ---");
                    sb.AppendLine(string.Join(" ", runs));
                }

                string text = sb.ToString().Trim();

                string withoutMarkers = Regex.Replace(text, @"--- Slide \d+ ---", "").Trim();
                if (withoutMarkers.Length == 0)
                    throw new Exception("PPTX tidak berisi teks yang bisa dibaca (slide mungkin hanya gambar).");
                return text;
            }
        }
    }
}
