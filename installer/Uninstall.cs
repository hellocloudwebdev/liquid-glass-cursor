using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AppleLiquidGlassCursorUninstall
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
                string[] all = {
                    "Arrow", "Help", "AppStarting", "Wait", "Crosshair", "IBeam", "NWPen",
                    "No", "SizeNS", "SizeWE", "SizeNWSE", "SizeNESW", "SizeAll", "UpArrow", "Hand"
                };

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Cursors", true))
                {
                    if (key != null)
                    {
                        key.SetValue("", "");
                        key.SetValue("Scheme Source", 0, RegistryValueKind.DWord);
                        foreach (string name in all)
                        {
                            key.SetValue(name, "");
                        }
                        using (RegistryKey schemes = key.OpenSubKey("Schemes", true))
                        {
                            if (schemes != null)
                            {
                                schemes.DeleteValue("Apple Liquid Glass (Arrow Only)", false);
                                schemes.DeleteValue("Apple Liquid Glass", false);
                            }
                        }
                    }
                }

                SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);

                string destDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AppleLiquidGlassCursor"
                );
                if (Directory.Exists(destDir))
                {
                    Directory.Delete(destDir, true);
                }

                MessageBox.Show(
                    "Windows Default cursors have been restored.",
                    "Apple Liquid Glass Cursor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uninstall failed:\n" + ex.Message,
                    "Apple Liquid Glass Cursor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
