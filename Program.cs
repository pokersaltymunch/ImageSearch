using System;
using System.Windows.Forms;
using ImageSearch.Utils;

namespace ImageSearch
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Set high DPI awareness
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Configure logging
            Logger.Initialize();
            Logger.LogInfo("Application starting", "Program");
            
            try
            {
                Application.Run(new FormMain());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Program");
                
                // Show error dialog
                using (var errorDialog = new Utils.Logger.ErrorDialog(ex, "Fatal Error"))
                {
                    errorDialog.ShowDialog();
                }
            }
            finally
            {
                Logger.LogInfo("Application exiting", "Program");
            }
        }
    }
}