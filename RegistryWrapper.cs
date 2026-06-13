using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ProjetCS
{
    public class RegistryWrapper : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if(PropertyChanged != null) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public string DefaultImage
        {
            get { return AppParamManager.DefaultImage; }
            set { AppParamManager.DefaultImage = value; OnPropertyChanged(); }
        }

        public string DefaultFolder
        {
            get { return AppParamManager.DefaultFolder; }
            set { AppParamManager.DefaultFolder = value; OnPropertyChanged(); }
        }

        public RegistryWrapper()
        { }
    }
}
