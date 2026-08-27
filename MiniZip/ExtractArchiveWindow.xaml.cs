using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Windows;
using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace MiniZip
{
    public partial class ExtractArchiveWindow : Window
    {
        public ExtractArchiveWindow()
        {
            InitializeComponent();
        }

        private void BrowseArchive_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select archive",
                Filter = "ZIP Archive (*.zip)|*.zip"
            };

            if (dialog.ShowDialog() == true)
            {
                ArchivePath.Text = dialog.FileName;
            }
        }

        private void BrowseDestination_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new CommonOpenFileDialog())
            {
                dialog.IsFolderPicker = true;
                dialog.Title = "Select destination folder";

                if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
                {
                    DestinationPath.Text = dialog.FileName;
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Extract_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArchivePath.Text))
            {
                MessageBox.Show(
                    "Please select an archive.",
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(DestinationPath.Text))
            {
                MessageBox.Show(
                    "Please select a destination folder.",
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            try
            {
                string destination = DestinationPath.Text;

                if (CreateFolderCheck.IsChecked == true)
                {
                    string folderName =
                        Path.GetFileNameWithoutExtension(
                            ArchivePath.Text);

                    destination =
                        Path.Combine(destination, folderName);

                    Directory.CreateDirectory(destination);
                }

                ZipFile.ExtractToDirectory(
                    ArchivePath.Text,
                    destination,
                    true);

                if (OpenFolderCheck.IsChecked == true)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = destination,
                        UseShellExecute = true
                    });
                }

                MessageBox.Show(
                    "Archive extracted successfully!",
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not extract the archive.\n\n" +
                    ex.Message,
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}