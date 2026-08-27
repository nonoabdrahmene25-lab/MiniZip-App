using Microsoft.Win32;
using System;
using System.IO;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MiniZip
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ApplyTheme(AppSettings.Theme);
        }

        private void ApplyTheme(string theme)
        {
            bool dark = theme == "Dark";

            Background = new SolidColorBrush(
                dark
                    ? Color.FromRgb(30, 30, 30)
                    : Color.FromRgb(245, 247, 250));

            UpdateVisuals(this, dark);
        }

        private void UpdateVisuals(
            DependencyObject parent,
            bool dark)
        {
            for (int i = 0;
                 i < VisualTreeHelper.GetChildrenCount(parent);
                 i++)
            {
                DependencyObject child =
                    VisualTreeHelper.GetChild(parent, i);

                if (child is Border border)
                {
                    border.Background =
                        new SolidColorBrush(
                            dark
                                ? Color.FromRgb(45, 45, 48)
                                : Colors.White);

                    border.BorderBrush =
                        new SolidColorBrush(
                            dark
                                ? Color.FromRgb(70, 70, 75)
                                : Color.FromRgb(229, 231, 235));
                }

                if (child is TextBlock text)
                {
                    text.Foreground =
                        new SolidColorBrush(
                            dark
                                ? Colors.White
                                : Color.FromRgb(17, 24, 39));
                }

                UpdateVisuals(child, dark);
            }
        }

        private void Settings_Click(
            object sender,
            RoutedEventArgs e)
        {
            SettingsWindow settings =
                new SettingsWindow
                {
                    Owner = this
                };

            settings.ShowDialog();

            ApplyTheme(AppSettings.Theme);
        }

        private void CreateArchive_Click(
            object sender,
            RoutedEventArgs e)
        {
            CreateArchiveWindow window =
                new CreateArchiveWindow();

            window.Owner = this;
            window.ShowDialog();
        }

        private void ExtractFiles_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog =
                new OpenFileDialog
                {
                    Title = "Select ZIP Archive",
                    Filter =
                        "ZIP Archive (*.zip)|*.zip|" +
                        "All files (*.*)|*.*",
                    Multiselect = false
                };

            if (dialog.ShowDialog() != true)
                return;

            string zipFile = dialog.FileName;

            string? directory =
                Path.GetDirectoryName(zipFile);

            if (string.IsNullOrWhiteSpace(directory))
                return;

            string destination =
                Path.Combine(
                    directory,
                    Path.GetFileNameWithoutExtension(zipFile));

            try
            {
                Directory.CreateDirectory(destination);

                ZipFile.ExtractToDirectory(
                    zipFile,
                    destination,
                    true);

                MessageBox.Show(
                    "Files extracted successfully!",
                    "MiniZip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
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

        private void OpenArchive_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog =
                new OpenFileDialog
                {
                    Title = "Open Archive",
                    Filter =
                        "ZIP Archive (*.zip)|*.zip|" +
                        "All files (*.*)|*.*",
                    Multiselect = false
                };

            if (dialog.ShowDialog() != true)
                return;

            OpenArchiveWindow window =
                new OpenArchiveWindow();

            window.Owner = this;

            window.ArchivePath.Text =
                dialog.FileName;

            window.LoadArchive(
                dialog.FileName);

            window.ShowDialog();
        }

        private void DropArea_DragOver(
            object sender,
            DragEventArgs e)
        {
            if (e.Data.GetDataPresent(
                    DataFormats.FileDrop))
            {
                e.Effects =
                    DragDropEffects.Copy;
            }
            else
            {
                e.Effects =
                    DragDropEffects.None;
            }

            e.Handled = true;
        }

        private void DropArea_Drop(
            object sender,
            DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(
                    DataFormats.FileDrop))
                return;

            string[] files =
                (string[])e.Data.GetData(
                    DataFormats.FileDrop);

            if (files.Length == 0)
                return;

            CreateArchiveWindow window =
                new CreateArchiveWindow(files);

            window.Owner = this;
            window.ShowDialog();
        }

        private void Exit_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}