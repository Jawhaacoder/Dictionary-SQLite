using System;
using System.Threading;
using System.Windows.Forms;

namespace DictionaryApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // One editing process per Windows session avoids conflicting UI state.
            using (var mutex = new Mutex(true, @"Local\JawhaaDictionarySQLite", out bool first))
            {
                if (!first)
                {
                    MessageBox.Show("Толь бичиг аль хэдийн нээлттэй байна.", "Толь бичиг");
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                try { Application.Run(new MainForm()); }
                catch (Exception ex)
                {
                    MessageBox.Show("Программыг нээхэд алдаа гарлаа.\n" + ex.Message,
                        "Толь бичиг", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
