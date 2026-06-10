using DataLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
            ListVin = new ObservableCollection<Vin>();
            ListVin.Add(CurrentVin = new Vin());
            ListVin.Add(new Vin("Paire rose", 120, 9, "Vins\\Defaut.png", Couleur.Rouge, "Chardonnay", 8008, "JSP"));

            ListIngredient = new ObservableCollection<Ingredient>();
            ListIngredient.Add(CurrentIngredient = new Ingredient());
            ListIngredient.Add(new Ingredient("Steak", 10, 5, "Plats\\Defaut.png", TypeIngredient.Viande, new DateTime(2026, 6, 20)));

            ListPlat = new ObservableCollection<Plat>();
            ListPlat.Add(CurrentPlat = new Plat());
            ListPlat.Add(new Plat("Curry", 0, 0, "Plats\\Defaut.png", ListIngredient[1]));

            SelectedIng = new ObservableCollection<IngredientWrapper>();

            foreach(Ingredient i in ListIngredient)
            {
                SelectedIng.Add(new IngredientWrapper(i == CurrentPlat.MainIng, i));
            }
        }
    }
}
