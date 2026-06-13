using DataLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProjetCS
{
    public class MyJsonSerializer<T>
    {
        public static void SerialiseToJson(T myData, String filename)
        {
            JsonSerializerOptions options = new()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };

            File.WriteAllText(filename, JsonSerializer.Serialize(myData, options));
        }

        public static T DeserialiseFromJson(String filename)
        {
            JsonSerializerOptions options = new()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };

            return JsonSerializer.Deserialize<T>(File.ReadAllText(filename), options);
        }
    }
}
