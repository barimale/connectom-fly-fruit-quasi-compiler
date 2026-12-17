using ConnectomQuasiCompiler.Model;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace ConnectomQuasiCompiler.Services.ApplicationLoader
{
    public static class ApplicationLoader
    {
        public static void OpenFileExplorer(string path)
        {
            if (Directory.Exists(path))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"\"{path}\"", // Cudzysłowy chronią ścieżki ze spacjami
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("Podany folder nie istnieje.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        public static void ExecuteMainApp(Workspace Workspace)
        {
            string exePath = Environment.ProcessPath!; 

            var arguments = new List<string>
                {
                    "--i",
                    Path.Combine(Workspace.InputsWorkspacePath, Workspace.InputsFileName),
                    "--o",
                    Path.Combine(Workspace.InputsWorkspacePath, Workspace.OutputsFileName),
                    "--c",
                    Path.Combine(Workspace.InputsWorkspacePath, Workspace.MainFileName),
                };

            var startInfo = new ProcessStartInfo
            {
                FileName = Environment.ProcessPath!,
                UseShellExecute = true
            };

            foreach (var arg in arguments)
            {
                startInfo.ArgumentList.Add(arg);
            }

            Process.Start(startInfo);
        }
    }
}
