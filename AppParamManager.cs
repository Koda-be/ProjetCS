using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjetCS
{
    public class AppParamManager
    {
        private static RegistryKey appKey = Registry.CurrentUser.OpenSubKey("SOFTWARE",true).OpenSubKey("ProjetCS",true) ?? Registry.CurrentUser.OpenSubKey("SOFTWARE",true).CreateSubKey("ProjetCS", true);
        private const string defImageKey = "DefaultImage";
        private const string defFolderKey = "DefaultFolder";

        public static string DefaultImage 
        {
            get
            {
                return (string?) appKey.GetValue(defImageKey) ?? "images\\defaut.png";
            }
            set
            {
                appKey.SetValue(defImageKey, value) ;
            }
        }

        public static string DefaultFolder
        {
            get
            {
                return (string?) appKey.GetValue(defFolderKey) ?? "";
            }

            set
            {
                string prevDir = (!DefaultFolder.Equals(string.Empty) ? DefaultFolder : Directory.GetCurrentDirectory());
                if(!Directory.Exists(value)) Directory.CreateDirectory(value);
                foreach(string f in Directory.GetFiles(prevDir))
                {
                    string fn = Path.GetFileName(f);
                    File.Copy($@"{prevDir}\{fn}", $@"{value}\{fn}", true);
                }
                appKey.SetValue(defFolderKey, value);
            }
        }
    }
}
