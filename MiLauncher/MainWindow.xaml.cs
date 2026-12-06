
using System;
using System.Windows;
using System.Windows.Controls;

namespace MiLauncher
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            VersionBox.Items.Add("1.21.11");
            VersionBox.Items.Add("1.21.10");
            VersionBox.Items.Add("1.21.9");
            VersionBox.SelectedIndex = 0;
        }

        private void RefreshVersions_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Обновление списка версий пока не подключено.",
                "MiLauncher",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            string nickname = NicknameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(nickname))
            {
                MessageBox.Show("Введи никнейм!");
                return;
            }

            MessageBox.Show(
                "Интерфейс работает. Установка Minecraft ещё не подключена.",
                "MiLauncher");
        }
    }
}
