using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;

namespace ProjetCS
{
    public abstract class Debug
    {
        public static void Trace([CallerMemberName] string member = null)
        {
            Console.WriteLine($"In {member}");
        }

        public static void DialogTrace([CallerMemberName] string member = null)
        {
            MessageBox.Show($"in {member}");
        }
    }
}
