using DataLibrary;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace ProjetCS.Converters
{
    public class CouleurToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is Couleur c)
            {
                if(c == Couleur.Blanc) return "Blanc";
                else if(c == Couleur.Rouge) return "Rouge";
                else return "Rose";
            }

            return null;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is string s)
                if(s.ToUpper().Equals("ROUGE")) return Couleur.Rouge;
                else if(s.ToUpper().Equals("ROSE")) return Couleur.Rose;
                else return Couleur.Blanc;
            else return null;

        }
    }
}
