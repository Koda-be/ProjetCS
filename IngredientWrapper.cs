using DataLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetCS
{
    public class IngredientWrapper
    {
        private Plat _currPlat;

        public bool InRecipee
        {
            get { return Ing == _currPlat.MainIng; }
            set { _currPlat.MainIng = Ing; }
        }

        private Ingredient _ing;

        public Ingredient Ing
        {
            get { return _ing; }
            set { _ing = value; }
        }

        public IngredientWrapper(Plat currPlat, Ingredient ing)
        {
            _currPlat = currPlat;
            Ing = ing;
        }
    }
}
