using DataLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ProjetCS
{
    public class IngredientWrapper : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Plat _currPlat;

        public bool InRecipee
        {
            get { return _currPlat.MainIng != null ? Ing == _currPlat.MainIng : false; }
            set
            {
                if(_currPlat != null)
                {
                    if(value)
                    {
                        _currPlat.MainIng = Ing;
                    }
                    if(PropertyChanged != null)
                    {
                        PropertyChanged(this, new PropertyChangedEventArgs(nameof(InRecipee)));
                    }
                }
            }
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
            if(_currPlat != null) _currPlat.PropertyChanged += PlatPropertyChanged;
            Ing = ing;
        }

        public IngredientWrapper() : this(null, null)
        { }

        public void PlatPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            try
            {
                if(e != null && e.PropertyName.Equals(nameof(Plat.MainIng)))
                {
                    if(PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(nameof(InRecipee)));
                }
            }
            catch(NullReferenceException) { }
        }
    }
}
