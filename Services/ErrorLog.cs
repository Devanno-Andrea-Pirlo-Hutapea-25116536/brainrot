using System.IO;

namespace Brainrot.Services
{
    // Catatan error senyap untuk diagnosa: setiap kegagalan yang
    // ditangkap handler UI ditulis ke %LOCALAPPDATA%\Brainrot\
    // error.log (timestamp + konteks + exception lengkap). Tidak
    // pernah melempar — kegagalan menulis log diabaikan agar tidak
    // pernah mengganggu alur pengguna.
    public static class ErrorLog
    {
        private static readonly System.Collections.Generic.Dictionary<string, DateTime> _lastWrite =
        new System.Collections.Generic.Dictionary<string, DateTime>();
        public static void Write(string context, Exception ex)
        {
            try
            {
                lock (_lastWrite)
                {
                    DateTime last;
                    if (_lastWrite.TryGetValue(context, out last) &&
                        (DateTime.Now - last).TotalSeconds < 60) return;
                    _lastWrite[context] = DateTime.Now;
                }

                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Brainrot");
                Directory.CreateDirectory(dir);
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    " [" + context + "] " + (ex != null ? ex.ToString() : "(tanpa exception)") +
                    Environment.NewLine;
                File.AppendAllText(Path.Combine(dir, "error.log"), line);
            }

            catch
            {
                // Diagnosa tidak boleh mengalahkan aplikasi.
            }
        }
    }
}
