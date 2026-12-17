using Brainrot.Forms;
using Brainrot.Services;

namespace Brainrot
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Font tema (Bungee + Inter) DITANAM di aplikasi: muat dari
            // resource SEBELUM form apa pun dibuat dan sebelum UiTheme
            // disentuh, agar resolver font UiTheme langsung memakai
            // family tertanam (tampilan sama seperti rancangan di mesin
            // mana pun). Gagal muat tidak fatal — UiTheme jatuh ke font
            // sistem (lihat AppFonts).
            AppFonts.EnsureLoaded();

            Application.ThreadException += (sender, e) =>
            {
                ErrorLog.Write("Program.ThreadException", e.Exception);
                MessageBox.Show("Terjadi kesalahan: " + e.Exception.Message,
                    "Brainrot", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                ErrorLog.Write("Program.UnhandledException", ex);
                MessageBox.Show("Terjadi kesalahan tak terduga: " + (ex != null ? ex.Message : "unknown"),
                    "Brainrot", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            ApplicationConfiguration.Initialize();
            // Satu jendela: ShellForm (sidebar navigasi kiri + panel konten);
            // Semua layar ditanam di panel konten Shell.
            Application.Run(new ShellForm());
        }
    }
}