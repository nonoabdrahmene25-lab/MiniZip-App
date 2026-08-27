using System;
using System.IO;
using System.IO.Compression;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace MiniZip
{
    public partial class OpenArchiveWindow : Window
    {
        public OpenArchiveWindow()
        {
            InitializeComponent();
        }

        public OpenArchiveWindow(string archivePath)
        {
            InitializeComponent();

            if (!string.IsNullOrWhiteSpace(archivePath) &&
                File.Exists(archivePath))
            {
                ArchivePath.Text = archivePath;
                LoadArchive(archivePath);
            }
        }

        private void Browse_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog =
                new OpenFileDialog
                {
                    Title = "Open Archive",
                    Filter = "ZIP Archive (*.zip)|*.zip"
                };

            if (dialog.ShowDialog() != true)
                return;

            ArchivePath.Text = dialog.FileName;

            LoadArchive(dialog.FileName);
        }

        public void LoadArchive(string file)
        {
            FileList.Items.Clear();

            try
            {
                using ZipArchive archive =
                    ZipFile.OpenRead(file);

                foreach (ZipArchiveEntry entry
                         in archive.Entries)
                {
                    FileList.Items.Add(
                        entry.FullName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open the archive.\n\n" +
                    ex.Message,
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void FileList_PreviewMouseRightButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            DependencyObject? source =
                e.OriginalSource as DependencyObject;

            while (source != null)
            {
                if (source is System.Windows.Controls.ListBoxItem item)
                {
                    item.IsSelected = true;
                    item.Focus();
                    break;
                }

                source =
                    System.Windows.Media.VisualTreeHelper
                    .GetParent(source);
            }
        }

        private void ExtractSelected_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (FileList.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a file first.",
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string selectedEntry =
                FileList.SelectedItem.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(ArchivePath.Text))
                return;

            using var folderDialog =
                new System.Windows.Forms.FolderBrowserDialog();

            folderDialog.Description =
                "Select extraction folder";

            if (folderDialog.ShowDialog() !=
                System.Windows.Forms.DialogResult.OK)
                return;

            try
            {
                using ZipArchive archive =
                    ZipFile.OpenRead(
                        ArchivePath.Text);

                ZipArchiveEntry? entry =
                    archive.GetEntry(selectedEntry);

                if (entry == null)
                {
                    MessageBox.Show(
                        "The selected item was not found.",
                        "MiniZip",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    return;
                }

                string outputPath =
                    Path.Combine(
                        folderDialog.SelectedPath,
                        entry.FullName);

                string? directory =
                    Path.GetDirectoryName(outputPath);

                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (!string.IsNullOrEmpty(entry.Name))
                {
                    entry.ExtractToFile(
                        outputPath,
                        true);
                }
                else
                {
                    Directory.CreateDirectory(
                        outputPath);
                }

                MessageBox.Show(
                    "Extracted successfully!",
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not extract the item.\n\n" +
                    ex.Message,
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Close_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}