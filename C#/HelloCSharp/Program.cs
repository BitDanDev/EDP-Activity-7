using System;
using System.IO;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();

Application.ThreadException += (sender, args) =>
{
    LogCrash(args.Exception);
    MessageBox.Show(
        "The program found an error and saved the details to crash-log.txt.",
        "Application Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    );
};

AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
{
    if (args.ExceptionObject is Exception ex)
    {
        LogCrash(ex);
    }
};

Application.Run(new MainForm());

static void LogCrash(Exception ex)
{
    try
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash-log.txt");
        File.AppendAllText(
            path,
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine +
            ex + Environment.NewLine +
            new string('-', 80) + Environment.NewLine
        );
    }
    catch
    {
    }
}
