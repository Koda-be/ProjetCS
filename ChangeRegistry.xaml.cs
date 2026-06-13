using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DataLibrary;
using ProjetCS;

namespace ProjetCS
{
    /// <summary>
    /// Interaction logic for ChangeRegistry.xaml
    /// </summary>
    public partial class ChangeRegistry : Window
    {
        private RegistryWrapper wrapper;
        public ChangeRegistry()
        {
            wrapper = new RegistryWrapper();
            DataContext = wrapper;
            InitializeComponent();
        }

        private void ChooseDefaultImage(object send, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Multiselect = false;
            dlg.DefaultDirectory = wrapper.DefaultFolder;
            dlg.DefaultExt = ".png";
            dlg.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            Nullable<bool> result = dlg.ShowDialog();
            if(result == true)
            {
                wrapper.DefaultImage = dlg.FileName;
                Produit.DefaultImage = wrapper.DefaultImage;
            }
        }

        private void ChooseDefaultFolder(object send, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog dlg = new Microsoft.Win32.OpenFolderDialog();
            dlg.Multiselect = false;
            dlg.DefaultDirectory = wrapper.DefaultFolder;

            Nullable<bool> result = dlg.ShowDialog();
            if(result == true)
            {
                wrapper.DefaultFolder= dlg.FolderName;
                Produit.DefaultFolder = wrapper.DefaultFolder;
            }
        }
    }

    
}
