using System;
using System.IO;
using System.IO.Compression;
using System.Windows;

namespace MiniZip
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ExplorerIntegration.Install();

            if (e.Args.Length > 0)
            {
                HandleExplorerCommand(e.Args);
                return;
            }

            MainWindow window = new MainWindow();

            MainWindow = window;
            window.Show();
        }

        private void HandleExplorerCommand(string[] args)
        {
            string? target = null;
            string command = "";

            foreach (string arg in args)
            {
                if (arg.Equals("--create", StringComparison.OrdinalIgnoreCase))
                {
                    command = "create";
                }
                else if (arg.Equals("--extract-here", StringComparison.OrdinalIgnoreCase))
                {
                    command = "extract-here";
                }
                else if (arg.Equals("--extract-folder", StringComparison.OrdinalIgnoreCase))
                {
                    command = "extract-folder";
                }
                else if (arg.Equals("--new-archive", StringComparison.OrdinalIgnoreCase))
                {
                    command = "new-archive";
                }
                else if (!arg.StartsWith("--"))
                {
                    target = arg;
                }
            }

            try
            {
                switch (command)
                {
                    case "create":
                        OpenCreateArchive(target);
                        break;

                    case "new-archive":
                        CreateNewArchive(target);
                        break;

                    case "extract-here":
                        if (!string.IsNullOrWhiteSpace(target))
                        {
                            ExtractHere(target);
                        }

                        Shutdown();
                        break;

                    case "extract-folder":
                        if (!string.IsNullOrWhiteSpace(target))
                        {
                            ExtractToFolder(target);
                        }

                        Shutdown();
                        break;

                    default:
                        OpenMainWindow();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "MiniZip could not complete the operation.\n\n" +
                    ex.Message,
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }

        private void OpenCreateArchive(string? target)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                OpenMainWindow();
                return;
            }

            CreateArchiveWindow window =
                new CreateArchiveWindow(
                    new[] { target });

            MainWindow = window;
            window.Show();
        }

        private void CreateNewArchive(string? target)
        {
            string archivePath;

            if (!string.IsNullOrWhiteSpace(target))
            {
                archivePath = target;
            }
            else
            {
                string desktop =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.DesktopDirectory);

                archivePath = Path.Combine(
                    desktop,
                    "New Archive.zip");
            }

            string? directory =
                Path.GetDirectoryName(archivePath);

            if (string.IsNullOrWhiteSpace(directory))
            {
                directory = Environment.CurrentDirectory;
            }

            Directory.CreateDirectory(directory);

            if (!File.Exists(archivePath))
            {
                using (ZipArchive archive =
                       ZipFile.Open(
                           archivePath,
                           ZipArchiveMode.Create))
                {
                }
            }

            CreateArchiveWindow window =
                new CreateArchiveWindow(
                    Array.Empty<string>(),
                    archivePath);

            MainWindow = window;
            window.Show();
            }

        private void OpenMainWindow()
        {
            MainWindow window =
                new MainWindow();

            MainWindow = window;
            window.Show();
        }

        private void ExtractHere(string zipFile)
        {
            if (!File.Exists(zipFile))
            {
                throw new FileNotFoundException(
                    "The ZIP file was not found.",
                    zipFile);
            }

            string? directory =
                Path.GetDirectoryName(zipFile);

            if (string.IsNullOrWhiteSpace(directory))
            {
                directory =
                    Environment.CurrentDirectory;
            }

            ZipFile.ExtractToDirectory(
                zipFile,
                directory,
                true);
        }

        private void ExtractToFolder(string zipFile)
        {
            if (!File.Exists(zipFile))
            {
                throw new FileNotFoundException(
                    "The ZIP file was not found.",
                    zipFile);
            }

            string? directory =
                Path.GetDirectoryName(zipFile);

            if (string.IsNullOrWhiteSpace(directory))
            {
                directory =
                    Environment.CurrentDirectory;
            }

            string folderName =
                Path.GetFileNameWithoutExtension(
                    zipFile);

            string destination =
                Path.Combine(
                    directory,
                    folderName);

            Directory.CreateDirectory(destination);

            ZipFile.ExtractToDirectory(
                zipFile,
                destination,
                true);
        }
    }
}