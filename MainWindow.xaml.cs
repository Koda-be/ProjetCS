using DataLibrary;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ProjetCS.Converters;
using System.IO;
using System.Diagnostics;

namespace ProjetCS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    
    public partial class MainWindow : Window
    {
        private DataController controller;
        
        public MainWindow()
        {
            controller = new DataController();
            DataContext = controller;
            
            InitializeComponent();
        }

        private void SaveToJson(object sender, RoutedEventArgs e)
        {
            controller.save();
        }

        private void ImageButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Multiselect = false;
            dlg.DefaultDirectory = "images";
            dlg.DefaultExt = ".png";
            dlg.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            Nullable<bool> result = dlg.ShowDialog();

            if(result == true)
            {
                Produit? p = null;
                //Image i;
                if(sender == imageButtonVin)
                {
                    p = controller.CurrentVin;
                  //  i = imageVin;
                }
                else if(sender == imageButtonPlat)
                {
                    p = controller.CurrentPlat;
                    //i = imagePlat;
                }
                else if(sender == imageButtonIng)
                {
                    p = controller.CurrentIngredient;
                    //i = imageIng;
                }

                if(p != null)
                {
                    p.ImageName = dlg.FileName;
                }
            }
        }

        private void AjouterVin_Click(object sender, RoutedEventArgs e)
        {
            Vin newVin = new Vin();
            controller.ListVin.Add(newVin);
            controller.CurrentVin = newVin;
        }

        private void SupprimerVin_Click(object sender, RoutedEventArgs e)
        {
            int ID = controller.ListVin.IndexOf(controller.CurrentVin);
            controller.ListVin.Remove(controller.CurrentVin);
            try { controller.CurrentVin = controller.ListVin[0]; }
            catch { controller.CurrentVin = null; }
        }

        private void AjouterPlat_Click(object sender, RoutedEventArgs e)
        {
            Plat newPlat = new Plat();
            controller.ListPlat.Add(newPlat);
            controller.CurrentPlat = newPlat;
        }

        private void SupprimerPlat_Click(object sender, RoutedEventArgs e)
        {
            int ID = controller.ListPlat.IndexOf(controller.CurrentPlat);
            controller.ListPlat.Remove(controller.CurrentPlat);
            try { controller.CurrentPlat = controller.ListPlat[0]; }
            catch { controller.CurrentPlat = null; }
        }

        private void AjouterIng_Click(object sender, RoutedEventArgs e)
        {
            Ingredient newIng = new Ingredient();
            controller.ListIngredient.Add(newIng);
            controller.CurrentIngredient = newIng;
            controller.refreshSelectedIng();
        }

        private void SupprimerIng_Click(object sender, RoutedEventArgs e)
        {
            int ID = controller.ListIngredient.IndexOf(controller.CurrentIngredient);
            controller.ListIngredient.Remove(controller.CurrentIngredient);
            try { controller.CurrentIngredient = controller.ListIngredient[0]; }
            catch { controller.CurrentIngredient = null; }
            controller.refreshSelectedIng();
        }

        private void ChangeRegistry(object sender, RoutedEventArgs e)
        {
            ChangeRegistry cr = new ChangeRegistry();
            cr.Show();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveToJson(null, null);
        }
    }
}