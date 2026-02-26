using Serilog;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using USeriesMachineTest;

static class Program
{
    [STAThread]
    static void Main()
    {
        var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        if (!Directory.Exists(logPath))
        {
            Directory.CreateDirectory(logPath);
        }

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.File( Path.Combine(logPath, $"Day-{DateTime.Now:yyyy-MM-dd}.log"),
            retainedFileCountLimit: 30, //keep last 30 days files
            encoding: Encoding.UTF8, //allow arabic char
            shared: true) 
            .WriteTo.Console()
            .CreateLogger();

        try
        {
            Log.Information("Application starting...");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());

            Log.Information("Application closed normally.");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application crashed.");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
