using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace SimpleImageViewer
{
    public partial class MainWindow : Window
    {
        private double currentZoom = 1.0;
        private string currentFilePath;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы (*.*)|*.*",
                Title = "Выберите изображение"
            };

            if (openDialog.ShowDialog() == true)
            {
                LoadImage(openDialog.FileName);
            }
        }

        private void LoadImage(string filePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(filePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                MainImage.Source = bitmap;
                currentFilePath = filePath;
                currentZoom = 1.0;

                UpdateImageInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateImageInfo()
        {
            if (MainImage.Source != null && currentFilePath != null)
            {
                string fileName = System.IO.Path.GetFileName(currentFilePath);
                FileNameText.Text = $"Файл: {fileName}";

                var bitmap = MainImage.Source as BitmapImage;
                if (bitmap != null)
                {
                    ImageSizeText.Text = $"Размер: {bitmap.PixelWidth} × {bitmap.PixelHeight}";
                }
            }
            else
            {
                FileNameText.Text = "Файл не выбран";
                ImageSizeText.Text = "Размер: -";
            }

            ZoomText.Text = $"Масштаб: {(currentZoom * 100):F0}%";
        }

        private void ZoomInButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainImage.Source != null)
            {
                currentZoom *= 1.2;
                ApplyZoom();
            }
        }

        private void ZoomOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainImage.Source != null && currentZoom > 0.1)
            {
                currentZoom /= 1.2;
                ApplyZoom();
            }
        }

        private void ResetZoomButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainImage.Source != null)
            {
                currentZoom = 1.0;
                ApplyZoom();
            }
        }

        private void ApplyZoom()
        {
            ImageContainer.Width = MainImage.Source.Width * currentZoom;
            ImageContainer.Height = MainImage.Source.Height * currentZoom;
            UpdateImageInfo();
        }

        private void RotateLeftButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainImage.Source != null)
            {
                ImageRotateTransform.Angle -= 90;
            }
        }

        private void RotateRightButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainImage.Source != null)
            {
                ImageRotateTransform.Angle += 90;
            }
        }
    }
}