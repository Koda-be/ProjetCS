using DataLibrary;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows.Media;

namespace ProjetCS
{
    public class DataController
    {
        private ObservableCollection<Vin> _listVin = new();

        public ObservableCollection<Vin> ListVin
        {
            get { return _listVin; }
            set { _listVin = value; }
        }

        private Vin _currentVin;

        public Vin CurrentVin
        {
            get { return _currentVin; }
            set { _currentVin = value; }
        }


        private ObservableCollection<Plat> _listPlat = new();

        public ObservableCollection<Plat> ListPlat
        {
            get { return _listPlat; }
            set { _listPlat = value; }
        }

        private Plat _currentPlat;

        public Plat CurrentPlat
        {
            get { return _currentPlat; }
            set
            {
                _currentPlat = value;
                refreshSelectedIng();
            }
        }

        private ObservableCollection<IngredientWrapper> _selectedIng = new();

        public ObservableCollection<IngredientWrapper> SelectedIng
        {
            get { return _selectedIng; }
            set { _selectedIng = value; }
        }

        private ObservableCollection<Ingredient> _listIngredient = new();

        public ObservableCollection<Ingredient> ListIngredient
        {
            get { return _listIngredient; }
            set { _listIngredient = value; }
        }

        private Ingredient _currentIngredient;

        public Ingredient CurrentIngredient
        {
            get { return _currentIngredient; }
            set { _currentIngredient = value; }
        }


        public DataController()
        {
            Produit.DefaultImage = AppParamManager.DefaultImage;
            Produit.DefaultFolder = AppParamManager.DefaultFolder;

            if(File.Exists($@"{AppParamManager.DefaultFolder}\vins.json")) ListVin = MyJsonSerializer<ObservableCollection<Vin>>.DeserialiseFromJson("vins.json");
            else
            {
                ListVin = new ObservableCollection<Vin>();
                ListVin.Add(new Vin());
                ListVin.Add(new Vin("Paire rose", 120, 9, @$"{AppParamManager.DefaultFolder}\Defaut.png", Couleur.Rouge, "Chardonnay", 8008, "JSP"));
            }

            CurrentVin = ListVin[0];

            if(File.Exists("ingredients.json")) ListIngredient = MyJsonSerializer<ObservableCollection<Ingredient>>.DeserialiseFromJson("ingredients.json");
            else
            {
                ListIngredient = new ObservableCollection<Ingredient>();
                ListIngredient.Add(new Ingredient());
                ListIngredient.Add(new Ingredient("Steak", 10, 5, "images\\Plats\\Defaut.png", TypeIngredient.Viande, new DateTime(2026, 6, 20)));
            }

            CurrentIngredient = ListIngredient[0];

            if(File.Exists("plats.json")) ListPlat = MyJsonSerializer<ObservableCollection<Plat>>.DeserialiseFromJson("plats.json");
            else
            {
                ListPlat = new ObservableCollection<Plat>();
                ListPlat.Add(new Plat());
                ListPlat.Add(new Plat("Curry", 0, 0, "images\\Plats\\Defaut.png", ListIngredient[0]));
            }

            CurrentPlat = ListPlat[0];
            
            SelectedIng = new ObservableCollection<IngredientWrapper>();

            refreshSelectedIng();
        }

        public void refreshSelectedIng()
        {
            SelectedIng.Clear();

            foreach(Ingredient i in ListIngredient)
                SelectedIng.Add(new IngredientWrapper(CurrentPlat, i));
        }

        public void save()
        {
            MyJsonSerializer<ObservableCollection<Vin>>.SerialiseToJson(ListVin, "vins.json");
            MyJsonSerializer<ObservableCollection<Plat>>.SerialiseToJson(ListPlat, "plats.json");
            MyJsonSerializer<ObservableCollection<Ingredient>>.SerialiseToJson(ListIngredient, "ingredients.json");
        }
    }
}
