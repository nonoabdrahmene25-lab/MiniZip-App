using Microsoft.Win32;
using System;
using System.Diagnostics;

namespace MiniZip
{
    public static class ExplorerIntegration
    {
        private const string CommandStore =
            @"Software\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell";

        private const string FileMenu =
            @"Software\Classes\*\shell\MiniZip";

        private const string FolderMenu =
            @"Software\Classes\Directory\shell\MiniZip";

        private const string ZipMenu =
            @"Software\Classes\SystemFileAssociations\.zip\shell\MiniZip";

        public static void Install()
        {
            string exePath =
                Process.GetCurrentProcess().MainModule?.FileName
                ?? Environment.ProcessPath
                ?? "";

            if (string.IsNullOrWhiteSpace(exePath))
                return;

            InstallCommands(exePath);
            InstallFileMenu(exePath);
            InstallFolderMenu(exePath);
            InstallZipMenu(exePath);
            InstallNewMenu(exePath);
        }

        private static void InstallCommands(string exePath)
        {
            CreateCommand(
                "MiniZip.CreateArchive",
                "Create Archive",
                exePath,
                "\"%1\" --create");

            CreateCommand(
                "MiniZip.AddToArchive",
                "Add to archive",
                exePath,
                "\"%1\" --create");

            CreateCommand(
                "MiniZip.ExtractHere",
                "Extract Here",
                exePath,
                "\"%1\" --extract-here");

            CreateCommand(
                "MiniZip.ExtractToFolder",
                "Extract to folder",
                exePath,
                "\"%1\" --extract-folder");
        }

        private static void CreateCommand(
            string name,
            string displayName,
            string exePath,
            string arguments)
        {
            using RegistryKey? command =
                Registry.CurrentUser.CreateSubKey(
                    CommandStore + "\\" + name);

            if (command == null)
                return;

            command.SetValue("MUIVerb", displayName);
            command.SetValue("Icon", exePath);

            using RegistryKey? commandKey =
                command.CreateSubKey("command");

            if (commandKey == null)
                return;

            commandKey.SetValue(
                "",
                $"\"{exePath}\" {arguments}");
        }

        private static void InstallFileMenu(string exePath)
        {
            using RegistryKey? menu =
                Registry.CurrentUser.CreateSubKey(FileMenu);

            if (menu == null)
                return;

            menu.SetValue("MUIVerb", "MiniZip");
            menu.SetValue("Icon", exePath);
            menu.SetValue(
                "SubCommands",
                "MiniZip.CreateArchive;" +
                "MiniZip.AddToArchive");
        }

        private static void InstallFolderMenu(string exePath)
        {
            using RegistryKey? menu =
                Registry.CurrentUser.CreateSubKey(FolderMenu);

            if (menu == null)
                return;

            menu.SetValue("MUIVerb", "MiniZip");
            menu.SetValue("Icon", exePath);
            menu.SetValue(
                "SubCommands",
                "MiniZip.CreateArchive;" +
                "MiniZip.AddToArchive");
        }

        private static void InstallZipMenu(string exePath)
        {
            using RegistryKey? menu =
                Registry.CurrentUser.CreateSubKey(ZipMenu);

            if (menu == null)
                return;

            menu.SetValue("MUIVerb", "MiniZip");
            menu.SetValue("Icon", exePath);
            menu.SetValue(
                "SubCommands",
                "MiniZip.ExtractHere;" +
                "MiniZip.ExtractToFolder");
        }

        private static void InstallNewMenu(string exePath)
        {
            using RegistryKey? extension =
                Registry.CurrentUser.CreateSubKey(
                    @"Software\Classes\.minizip");

            if (extension == null)
                return;

            extension.SetValue("", "MiniZipArchive");
            extension.SetValue(
                "Content Type",
                "application/zip");

            using RegistryKey? shellNew =
                extension.CreateSubKey("ShellNew");

            if (shellNew == null)
                return;

            shellNew.SetValue(
                "Command",
                $"\"{exePath}\" --new-archive \"%1\"");
        }

        public static void Uninstall()
        {
            Delete(FileMenu);
            Delete(FolderMenu);
            Delete(ZipMenu);
            Delete(@"Software\Classes\.minizip");

            Delete(
                CommandStore +
                @"\MiniZip.CreateArchive");

            Delete(
                CommandStore +
                @"\MiniZip.AddToArchive");

            Delete(
                CommandStore +
                @"\MiniZip.ExtractHere");

            Delete(
                CommandStore +
                @"\MiniZip.ExtractToFolder");
        }

        private static void Delete(string path)
        {
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(
                    path,
                    false);
            }
            catch
            {
            }
        }
    }
}