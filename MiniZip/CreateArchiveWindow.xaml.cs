using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;

namespace MiniZip
{
    public partial class CreateArchiveWindow : Window
    {
        private readonly List<string> selectedFiles = new();
        private string? initialArchivePath;

        public CreateArchiveWindow()
        {
            InitializeComponent();
            RefreshFileList();
        }

        public CreateArchiveWindow(string file)
        {
            InitializeComponent();

            if (!string.IsNullOrWhiteSpace(file) &&
                File.Exists(file))
            {
                selectedFiles.Add(file);
            }

            RefreshFileList();
        }

        public CreateArchiveWindow(string[] files)
        {
            InitializeComponent();

            if (files != null)
            {
                foreach (string file in files)
                {
                    if (File.Exists(file) &&
                        !selectedFiles.Contains(file))
                    {
                        selectedFiles.Add(file);
                    }
                }
            }

            RefreshFileList();
        }

        public CreateArchiveWindow(
            string[] files,
            string archivePath)
        {
            InitializeComponent();

            if (files != null)
            {
                foreach (string file in files)
                {
                    if (File.Exists(file) &&
                        !selectedFiles.Contains(file))
                    {
                        selectedFiles.Add(file);
                    }
                }
            }

            initialArchivePath = archivePath;

            RefreshFileList();
        }

        private void AddFiles_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select files",
                Multiselect = true,
                Filter = "All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            foreach (string file in dialog.FileNames)
            {
                if (!selectedFiles.Contains(file))
                {
                    selectedFiles.Add(file);
                }
            }

            RefreshFileList();
        }

        private void AddFolder_Click(
            object sender,
            RoutedEventArgs e)
        {
            System.Windows.Forms.FolderBrowserDialog dialog =
                new System.Windows.Forms.FolderBrowserDialog();

            if (dialog.ShowDialog() !=
                System.Windows.Forms.DialogResult.OK)
            {
                return;
            }

            string folder = dialog.SelectedPath;

            foreach (string file in
                     Directory.GetFiles(
                         folder,
                         "*",
                         SearchOption.AllDirectories))
            {
                if (!selectedFiles.Contains(file))
                {
                    selectedFiles.Add(file);
                }
            }

            RefreshFileList();
        }

        private void RemoveFile_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is string file)
            {
                selectedFiles.Remove(file);
            }

            RefreshFileList();
        }

        private void CreateArchive_Click(
            object sender,
            RoutedEventArgs e)
        {
            string archivePath =
                initialArchivePath ?? string.Empty;

            if (string.IsNullOrWhiteSpace(archivePath))
            {
                SaveFileDialog dialog =
                    new SaveFileDialog
                    {
                        Title = "Create Archive",
                        Filter =
                            "ZIP Archive (*.zip)|*.zip",
                        FileName =
                            string.IsNullOrWhiteSpace(
                                ArchiveName.Text)
                                ? "New Archive.zip"
                                : ArchiveName.Text,
                        DefaultExt = ".zip",
                        AddExtension = true
                    };

                if (dialog.ShowDialog() != true)
                    return;

                archivePath = dialog.FileName;
            }

            try
            {
                string? directory =
                    Path.GetDirectoryName(archivePath);

                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (File.Exists(archivePath))
                {
                    File.Delete(archivePath);
                }

                using FileStream stream =
                    new FileStream(
                        archivePath,
                        FileMode.Create,
                        FileAccess.Write);

                using ZipArchive archive =
                    new ZipArchive(
                        stream,
                        ZipArchiveMode.Create);

                foreach (string file in selectedFiles)
                {
                    if (!File.Exists(file))
                        continue;

                    archive.CreateEntryFromFile(
                        file,
                        Path.GetFileName(file),
                        CompressionLevel.Optimal);
                }

                MessageBox.Show(
                    "Archive created successfully!\n\n" +
                    archivePath,
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to create archive:\n\n" +
                    ex.Message,
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }

        private void RefreshFileList()
        {
            FileList.Items.Clear();

            foreach (string file in selectedFiles)
            {
                FileList.Items.Add(file);
            }

            if (selectedFiles.Count == 0)
            {
                EmptyText.Visibility =
                    Visibility.Visible;

                FileList.Visibility =
                    Visibility.Collapsed;
            }
            else
            {
                EmptyText.Visibility =
                    Visibility.Collapsed;

                FileList.Visibility =
                    Visibility.Visible;
            }
        }
    }
}