using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AppleLiquidGlassCursorSetup
{
    static class Program
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        private const uint SPI_SETCURSORS = 0x0057;
        private const uint SPIF_UPDATEINIFILE = 0x01;
        private const uint SPIF_SENDCHANGE = 0x02;

        [STAThread]
        static void Main()
        {
            try
            {
                string destDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AppleLiquidGlassCursor"
                );
                Directory.CreateDirectory(destDir);

                string arrowPath = Path.Combine(destDir, "Arrow.cur");
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream res = asm.GetManifestResourceStream("Arrow.cur"))
                {
                    if (res == null)
                        throw new Exception("Embedded Arrow.cur resource not found.");
                    using (FileStream fs = new FileStream(arrowPath, FileMode.Create, FileAccess.Write))
                    {
                        res.CopyTo(fs);
                    }
                }

                string[] others = {
                    "Help", "AppStarting", "Wait", "Crosshair", "IBeam", "NWPen",
                    "No", "SizeNS", "SizeWE", "SizeNWSE", "SizeNESW", "SizeAll", "UpArrow", "Hand"
                };

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Cursors", true))
                {
                    if (key == null)
                        throw new Exception("Unable to open Cursors registry key.");

                    key.SetValue("", "Apple Liquid Glass (Arrow Only)");
                    key.SetValue("Scheme Source", 1, RegistryValueKind.DWord);
                    key.SetValue("Arrow", arrowPath);
                    foreach (string name in others)
                    {
                        key.SetValue(name, "");
                    }

                    using (RegistryKey schemes = key.CreateSubKey("Schemes"))
                    {
                        schemes.SetValue("Apple Liquid Glass (Arrow Only)", arrowPath + new string(',', 14));
                    }
                }

                SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);

                MessageBox.Show(
                    "Apple Liquid Glass Arrow is now active!\n\nAll other Windows cursors remain default.",
                    "Apple Liquid Glass Cursor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Installation failed:\n" + ex.Message,
                    "Apple Liquid Glass Cursor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
