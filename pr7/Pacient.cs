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
    public class Pacient : INotifyPropertyChanged
    {
        private string _id;
        public string Id { 
            get => _id;
            set {
                if (_id != value){
                    _id = value;
                    OnPropertyChanged();
                }
            } 
        }

        private string _lastName;
        public string LastName { 
            get => _lastName;
            set
            {
                if(_lastName != value){
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _name;
        public string Name { 
            get => _name;
            set
            {
                if(_name != value){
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

        private string _birthday;
        public string Birthday { 
            get => _birthday;
            set{
                if (_birthday != value){
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastAppointment;
        public string LastAppointment
        {
            get => _lastAppointment;
            set
            {
                if (_lastAppointment != value)
                {
                    _lastAppointment = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastDoctorId;
        public string LastDoctorId
        {
            get => _lastDoctorId;
            set
            {
                if (_lastDoctorId != value)
                {
                    _lastDoctorId = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _diagnosis;
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                if (_diagnosis != value)
                {
                    _diagnosis = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _recomendations;
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                if (_recomendations != value)
                {
                    _recomendations = value;
                    OnPropertyChanged();
                }
            }
        }

        public void SaveToFile()
        {
            if (string.IsNullOrEmpty(Id)) return;

            Directory.CreateDirectory("Pacients");
            string fileName = $"P_{Id}.json";
            string filePath = Path.Combine("Pacients", fileName);
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static Pacient LoadFromFile(string id)
        {
            string fileName = $"P_{id}.json";
            string filePath = Path.Combine("Pacients", fileName);

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var pacient = JsonSerializer.Deserialize<Pacient>(json);
                pacient.Id = id;
                return pacient;
            }
            return null;
        }

        public void ResetFromFile(bool keepAppointmentInfo = true)
        {
            if (string.IsNullOrEmpty(Id)) return;

            var original = LoadFromFile(Id);
            if (original != null)
            {

                string currentLastAppointment = this.LastAppointment;
                string currentLastDoctorId = this.LastDoctorId;

                this.LastName = original.LastName;
                this.Name = original.Name;
                this.MiddleName = original.MiddleName;
                this.Birthday = original.Birthday;
                this.Diagnosis = original.Diagnosis;
                this.Recomendations = original.Recomendations;

                if (keepAppointmentInfo)
                {
                    this.LastAppointment = currentLastAppointment;
                    this.LastDoctorId = currentLastDoctorId;
                }
                else
                {
                    this.LastAppointment = original.LastAppointment;
                    this.LastDoctorId = original.LastDoctorId;
                }
            }
        }

        public static bool Exists(string id)
        {
            string fileName = $"P_{id}.json";
            string filePath = Path.Combine("Pacients", fileName);
            return File.Exists(filePath);
        }

        public static int GetCount()
        {
            Directory.CreateDirectory("Pacients");
            var files = Directory.GetFiles("Pacients", "P_*.json");
            return files.Length;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
