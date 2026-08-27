using System;
using System.IO;

namespace MiniZip
{
    public static class AppSettings
    {
        private static readonly string Folder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MiniZip");

        private static readonly string ThemeFile =
            Path.Combine(Folder, "theme.txt");

        public static string Theme
        {
            get
            {
                try
                {
                    if (!File.Exists(ThemeFile))
                        return "Light";

                    string theme =
                        File.ReadAllText(ThemeFile).Trim();

                    if (theme == "Dark" ||
                        theme == "Light" ||
                        theme == "System")
                    {
                        return theme;
                    }
                }
                catch
                {
                }

                return "Light";
            }

            set
            {
                try
                {
                    Directory.CreateDirectory(Folder);
                    File.WriteAllText(ThemeFile, value);
                }
                catch
                {
                }
            }
        }
    }
}