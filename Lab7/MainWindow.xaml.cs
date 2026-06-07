using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lab7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    TreeViewItem item = new TreeViewItem();
                    item.Header = drive.Name;
                    item.Tag = drive.RootDirectory.FullName;
                    item.Items.Add(null);
                    item.Expanded += Folder_Expanded;
                    tvDirectories.Items.Add(item);
                }
            }
        }

        private void Folder_Expanded(object sender, RoutedEventArgs e)
        {
            TreeViewItem item = (TreeViewItem)sender;
            if (item.Items.Count == 1 && item.Items[0] == null)
            {
                item.Items.Clear();
                try
                {
                    string path = (string)item.Tag;
                    foreach (string dir in Directory.GetDirectories(path))
                    {
                        TreeViewItem subItem = new TreeViewItem();
                        subItem.Header = new DirectoryInfo(dir).Name;
                        subItem.Tag = dir;
                        subItem.Items.Add(null);
                        subItem.Expanded += Folder_Expanded;
                        item.Items.Add(subItem);
                    }
                }
                catch { }
            }
        }

        private void TvDirectories_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            TreeViewItem item = (TreeViewItem)tvDirectories.SelectedItem;
            if (item != null)
            {
                lbFiles.Items.Clear();
                try
                {
                    string path = (string)item.Tag;
                    string[] extensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff" };
                    foreach (string file in Directory.GetFiles(path))
                    {
                        if (extensions.Contains(Path.GetExtension(file).ToLower()))
                        {
                            lbFiles.Items.Add(file);
                        }
                    }
                }
                catch { }
            }
        }

        private void LbFiles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbFiles.SelectedItem != null)
            {
                try
                {
                    string imagePath = lbFiles.SelectedItem.ToString();
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    imgViewer.Source = bitmap;
                }
                catch { }
            }
        }

        private void CmbScaling_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (imgViewer != null && cmbScaling.SelectedItem != null)
            {
                ComboBoxItem selectedItem = (ComboBoxItem)cmbScaling.SelectedItem;
                string mode = selectedItem.Content.ToString();
                imgViewer.Stretch = (Stretch)Enum.Parse(typeof(Stretch), mode);
            }
        }
    }
}