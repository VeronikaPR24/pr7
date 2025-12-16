using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace pr7
{
    public class Doctor : INotifyPropertyChanged
    {
        private string _id;
        public string Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _middleName;
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _specialisation;
        public string Specialisation { 
            get => _specialisation;
            set
            {
                if(_specialisation != value)
                {
                    _specialisation = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _password;
        public string Password { 
            get => _password;
            set
            {
                if(_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                }
            }
                
        }

        public void SaveToFile()
        {
            if (string.IsNullOrEmpty(Id)) return;

            Directory.CreateDirectory("Doctors");
            string fileName = $"D_{Id}.json";
            string filePath = Path.Combine("Doctors", fileName);
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static Doctor LoadFromFile(string id)
        {
            string fileName = $"D_{id}.json";
            string filePath = Path.Combine("Doctors", fileName);

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var doctor = JsonSerializer.Deserialize<Doctor>(json);
                doctor.Id = id;
                return doctor;
            }
            return null;
        }

        public static bool Exists(string id)
        {
            string fileName = $"D_{id}.json";
            string filePath = Path.Combine("Doctors", fileName);
            return File.Exists(filePath);
        }

        public static int GetCount()
        {
            Directory.CreateDirectory("Doctors");
            var files = Directory.GetFiles("Doctors", "D_*.json");
            return files.Length;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
