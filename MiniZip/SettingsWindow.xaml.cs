using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MiniZip
{
    public partial class SettingsWindow : Window
    {
        private ComboBox? themeComboBox;

        public SettingsWindow()
        {
            InitializeComponent();

            ApplyTheme(AppSettings.Theme);

            General_Click(this, new RoutedEventArgs());
        }

        private void ClearSettings()
        {
            SettingsContent.Children.Clear();
        }

        private Border CreateCard(string title)
        {
            Border card = new Border
            {
                Background = GetCardBrush(),
                CornerRadius = new CornerRadius(12),
                BorderBrush = GetBorderBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(20),
                Margin = new Thickness(0, 0, 0, 15)
            };

            StackPanel panel = new StackPanel();

            panel.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = GetTextBrush()
            });

            card.Child = panel;

            return card;
        }

        private CheckBox CreateCheckBox(
            string text,
            Thickness? margin = null,
            bool isChecked = false)
        {
            return new CheckBox
            {
                Content = text,
                Foreground = GetTextBrush(),
                IsChecked = isChecked,
                Margin = margin ?? new Thickness(0)
            };
        }

        private void General_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "General";
            PageDescription.Text =
                "General MiniZip preferences.";

            ClearSettings();

            Border startup = CreateCard("Startup");
            StackPanel panel = (StackPanel)startup.Child;

            panel.Children.Add(CreateCheckBox(
                "Start MiniZip with Windows",
                new Thickness(0, 15, 0, 10)));

            panel.Children.Add(CreateCheckBox(
                "Check for updates automatically"));

            SettingsContent.Children.Add(startup);

            Border behavior =
                CreateCard("General behavior");

            StackPanel behaviorPanel =
                (StackPanel)behavior.Child;

            behaviorPanel.Children.Add(CreateCheckBox(
                "Remember the last used folder",
                new Thickness(0, 15, 0, 10)));

            behaviorPanel.Children.Add(CreateCheckBox(
                "Show notifications after operations"));

            SettingsContent.Children.Add(behavior);
        }

        private void Archives_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Archives";
            PageDescription.Text =
                "Configure archive creation.";

            ClearSettings();

            Border card = CreateCard("Archive format");

            StackPanel panel =
                (StackPanel)card.Child;

            panel.Children.Add(new TextBlock
            {
                Text = "Default archive format",
                Foreground = GetTextBrush(),
                Margin = new Thickness(0, 15, 0, 5)
            });

            ComboBox format = new ComboBox
            {
                Height = 35
            };

            format.Items.Add("ZIP");
            format.Items.Add("7Z");
            format.SelectedIndex = 0;

            panel.Children.Add(format);

            SettingsContent.Children.Add(card);

            Border compression =
                CreateCard("Compression");

            StackPanel compressionPanel =
                (StackPanel)compression.Child;

            compressionPanel.Children.Add(new TextBlock
            {
                Text = "Compression level",
                Foreground = GetTextBrush(),
                Margin = new Thickness(0, 15, 0, 5)
            });

            ComboBox level = new ComboBox
            {
                Height = 35
            };

            level.Items.Add("Store");
            level.Items.Add("Fast");
            level.Items.Add("Normal");
            level.Items.Add("Maximum");

            level.SelectedIndex = 2;

            compressionPanel.Children.Add(level);

            SettingsContent.Children.Add(compression);
        }

        private void Extraction_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Extraction";
            PageDescription.Text =
                "Configure extraction behavior.";

            ClearSettings();

            Border card =
                CreateCard("Extraction behavior");

            StackPanel panel =
                (StackPanel)card.Child;

            panel.Children.Add(CreateCheckBox(
                "Ask before overwriting files",
                new Thickness(0, 15, 0, 10),
                true));

            panel.Children.Add(CreateCheckBox(
                "Create a folder for extracted archives",
                new Thickness(0, 0, 0, 10),
                true));

            panel.Children.Add(CreateCheckBox(
                "Open destination folder after extraction"));

            SettingsContent.Children.Add(card);
        }

        private void Explorer_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Windows Explorer";
            PageDescription.Text =
                "Configure MiniZip right-click integration.";

            ClearSettings();

            Border card =
                CreateCard("Context menu");

            StackPanel panel =
                (StackPanel)card.Child;

            panel.Children.Add(CreateCheckBox(
                "Show MiniZip in Windows Explorer",
                new Thickness(0, 15, 0, 10),
                true));

            panel.Children.Add(CreateCheckBox(
                "Show Extract Here",
                new Thickness(0, 0, 0, 10),
                true));

            panel.Children.Add(CreateCheckBox(
                "Show Extract to folder",
                new Thickness(0, 0, 0, 10),
                true));

            panel.Children.Add(CreateCheckBox(
                "Show Add to archive",
                new Thickness(0),
                true));

            SettingsContent.Children.Add(card);
        }

        private void Appearance_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Appearance";
            PageDescription.Text =
                "Customize the MiniZip interface.";

            ClearSettings();

            Border card = CreateCard("Theme");

            StackPanel panel =
                (StackPanel)card.Child;

            panel.Children.Add(new TextBlock
            {
                Text = "Application theme",
                Foreground = GetTextBrush(),
                Margin = new Thickness(0, 15, 0, 5)
            });

            themeComboBox = new ComboBox
            {
                Height = 35
            };

            themeComboBox.Items.Add("Light");
            themeComboBox.Items.Add("Dark");
            themeComboBox.Items.Add("System default");

            if (AppSettings.Theme == "Dark")
            {
                themeComboBox.SelectedIndex = 1;
            }
            else if (AppSettings.Theme == "System")
            {
                themeComboBox.SelectedIndex = 2;
            }
            else
            {
                themeComboBox.SelectedIndex = 0;
            }

            themeComboBox.SelectionChanged +=
                ThemeComboBox_SelectionChanged;

            panel.Children.Add(themeComboBox);

            SettingsContent.Children.Add(card);

            Border animations =
                CreateCard("Interface");

            StackPanel animationPanel =
                (StackPanel)animations.Child;

            animationPanel.Children.Add(CreateCheckBox(
                "Enable interface animations",
                new Thickness(0, 15, 0, 10),
                true));

            animationPanel.Children.Add(CreateCheckBox(
                "Use compact file lists"));

            SettingsContent.Children.Add(animations);
        }

        private void Security_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Security";
            PageDescription.Text =
                "Configure archive security.";

            ClearSettings();

            Border card =
                CreateCard("Password protection");

            StackPanel panel =
                (StackPanel)card.Child;

            panel.Children.Add(CreateCheckBox(
                "Ask for password when creating encrypted archives",
                new Thickness(0, 15, 0, 10)));

            panel.Children.Add(CreateCheckBox(
                "Confirm password before extraction"));

            SettingsContent.Children.Add(card);
        }

        private void ThemeComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (themeComboBox == null)
                return;

            if (themeComboBox.SelectedIndex == 1)
            {
                AppSettings.Theme = "Dark";
            }
            else if (themeComboBox.SelectedIndex == 2)
            {
                AppSettings.Theme = "System";
            }
            else
            {
                AppSettings.Theme = "Light";
            }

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

                if (child is CheckBox checkBox)
                {
                    checkBox.Foreground =
                        new SolidColorBrush(
                            dark
                                ? Colors.White
                                : Color.FromRgb(17, 24, 39));
                }

                UpdateVisuals(child, dark);
            }
        }

        private SolidColorBrush GetTextBrush()
        {
            return AppSettings.Theme == "Dark"
                ? new SolidColorBrush(Colors.White)
                : new SolidColorBrush(
                    Color.FromRgb(17, 24, 39));
        }

        private SolidColorBrush GetCardBrush()
        {
            return AppSettings.Theme == "Dark"
                ? new SolidColorBrush(
                    Color.FromRgb(45, 45, 48))
                : new SolidColorBrush(Colors.White);
        }

        private SolidColorBrush GetBorderBrush()
        {
            return AppSettings.Theme == "Dark"
                ? new SolidColorBrush(
                    Color.FromRgb(70, 70, 75))
                : new SolidColorBrush(
                    Color.FromRgb(229, 231, 235));
        }

        private void Save_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Settings saved successfully!",
                "MiniZip",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            Close();
        }

        private void Cancel_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}