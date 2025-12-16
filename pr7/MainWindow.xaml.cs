using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private Random rnd = new Random();
        private Doctor _currentDoctor;
        public Doctor CurrentDoctor
        {
            get => _currentDoctor;
            set
            {
                _currentDoctor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsDoctorActive));
            }
        }

        private Doctor _newDoctor;
        public Doctor NewDoctor
        {
            get => _newDoctor;
            set
            {
                _newDoctor = value;
                OnPropertyChanged();
            }
        }

        private Pacient _currentPacient;
        public Pacient CurrentPacient
        {
            get => _currentPacient;
            set
            {
                _currentPacient = value;
                OnPropertyChanged();
            }
        }

        private Pacient _newPacient;
        public Pacient NewPacient
        {
            get => _newPacient;
            set
            {
                _newPacient = value;
                OnPropertyChanged();
            }
        }

        private string _loginId;
        public string LoginId
        {
            get => _loginId;
            set
            {
                _loginId = value;
                OnPropertyChanged();
            }
        }

        private string _loginPassword;
        public string LoginPassword
        {
            get => _loginPassword;
            set
            {
                _loginPassword = value;
                OnPropertyChanged();
            }
        }

        private string _searchPacientId;
        public string SearchPacientId
        {
            get => _searchPacientId;
            set
            {
                _searchPacientId = value;
                OnPropertyChanged();
            }
        }

        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        private string _systemStatus;
        public string SystemStatus
        {
            get => _systemStatus;
            set
            {
                _systemStatus = value;
                OnPropertyChanged();
            }
        }

        private string _generatedDoctorId;
        public string GeneratedDoctorId
        {
            get => _generatedDoctorId;
            set
            {
                _generatedDoctorId = value;
                OnPropertyChanged();
            }
        }

        private string _generatedPacientId;
        public string GeneratedPacientId
        {
            get => _generatedPacientId;
            set
            {
                _generatedPacientId = value;
                OnPropertyChanged();
            }
        }

        public bool IsDoctorActive => CurrentDoctor != null && !string.IsNullOrEmpty(CurrentDoctor.Id);

        public MainWindow()
        {
            InitializeComponent();
            CurrentDoctor = new Doctor();
            NewDoctor = new Doctor();
            CurrentPacient = new Pacient();
            NewPacient = new Pacient();
            GeneratedDoctorId = "";
            GeneratedPacientId = "";
            UpdateStatus();
            DataContext = this;
        }

        private void UpdateStatus()
        {
            int doctors = Doctor.GetCount();
            int pacients = Pacient.GetCount();
            int total = doctors + pacients;
            SystemStatus = $"Всего файлов: {total}; Докторов: {doctors}; Пациентов: {pacients}";
        }

        private void ClearDoctorForm()
        {
            NewDoctor = new Doctor();
            ConfirmPassword = "";
            GeneratedDoctorId = "";
        }
        private void ClearPacientForm()
        {
            NewPacient = new Pacient();
            GeneratedPacientId = "";
        }

        private string GenerateDoctorId()
        {
            string newId = "";
            bool idExists = true;
            int maxAttempts = 100;

            for (int i = 0; i < maxAttempts && idExists; i++)
            {
                newId = rnd.Next(10000, 99999).ToString();
                idExists = Doctor.Exists(newId);
            }
            return newId;
        }
        private string GeneratePacientId()
        {
            string newId = "";
            bool idExists = true;
            int maxAttempts = 100;

            for (int i = 0; i < maxAttempts && idExists; i++)
            {
                newId = rnd.Next(1000000, 9999999).ToString();
                idExists = Pacient.Exists(newId);
            }
            return newId;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private void AddDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewDoctor.LastName) || string.IsNullOrEmpty(NewDoctor.Name) || string.IsNullOrEmpty(NewDoctor.MiddleName) || string.IsNullOrEmpty(NewDoctor.Specialisation) || string.IsNullOrEmpty(NewDoctor.Password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка");
                return;
            }

            if (NewDoctor.Password != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка");
                return;
            }

            string newId = GenerateDoctorId();
            NewDoctor.Id = newId;
            NewDoctor.SaveToFile();
            GeneratedDoctorId = $"{newId}";
            MessageBox.Show($"ID: {newId}\nФайл: D_{newId}.json", "Доктор успешно зарегистрирован");
            ClearDoctorForm();
            UpdateStatus();
        }

        private void LoginDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginId) || string.IsNullOrEmpty(LoginPassword))
            {
                MessageBox.Show("Введите ID и пароль", "Ошибка");
                return;
            }
            var doctor = Doctor.LoadFromFile(LoginId);

            if (doctor == null)
            {
                MessageBox.Show("Доктор с таким ID не найден", "Ошибка");
                return;
            }

            if (doctor.Password != LoginPassword)
            {
                MessageBox.Show("Неверный пароль", "Ошибка");
                return;
            }

            CurrentDoctor = doctor;
            MessageBox.Show($"{doctor.LastName} {doctor.Name}", "Вход выполнен");

            LoginId = "";
            LoginPassword = "";
            OnPropertyChanged(nameof(LoginId));
            OnPropertyChanged(nameof(LoginPassword));
        }

        private void AddPacient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewPacient.LastName) ||
                string.IsNullOrEmpty(NewPacient.Name) ||
                string.IsNullOrEmpty(NewPacient.MiddleName))
            {
                MessageBox.Show("Заполните все поля", "Ошибка");
                return;
            }

            string newId = GeneratePacientId();
            NewPacient.LastDoctorId = CurrentDoctor.Id;
            NewPacient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            NewPacient.Id = newId;
            NewPacient.SaveToFile();
            GeneratedPacientId = $"{newId}";
            MessageBox.Show($"ID: {newId}\nФайл: P_{newId}.json", "Пациент успешно добавлен");
            ClearPacientForm();
            UpdateStatus();
        }

        private void EditPacient_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPacient == null || string.IsNullOrEmpty(CurrentPacient.Id))
            {
                MessageBox.Show("Сначала найдите пациента", "Ошибка");
                return;
            }
            CurrentPacient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            CurrentPacient.LastDoctorId = CurrentDoctor.Id;
            CurrentPacient.SaveToFile();
            MessageBox.Show("Изменения сохранены", "Изменения");
            UpdateStatus();
        }

        private void ResetPacient_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPacient == null || string.IsNullOrEmpty(CurrentPacient.Id))
            {
                MessageBox.Show("Сначала найдите пациента", "Ошибка");
                return;
            }
            string currentDiagnosis = CurrentPacient.Diagnosis;
            string currentRecomendations = CurrentPacient.Recomendations;

            Pacient original = Pacient.LoadFromFile(CurrentPacient.Id);
            if (original != null)
            {
                CurrentPacient.LastName = original.LastName;
                CurrentPacient.Name = original.Name;
                CurrentPacient.MiddleName = original.MiddleName;
                CurrentPacient.Birthday = original.Birthday;
                CurrentPacient.Diagnosis = currentDiagnosis;
                CurrentPacient.Recomendations = currentRecomendations;
                CurrentPacient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
                CurrentPacient.LastDoctorId = CurrentDoctor.Id;
            }
            MessageBox.Show("Данные сброшены к исходным из файла\nИнформация о приеме сохранена", "Изменения");
        }

        private void SearchPacient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchPacientId))
            {
                MessageBox.Show("Введите ID пациента", "Ошибка");
                return;
            }

            if (SearchPacientId.Length != 7)
            {
                MessageBox.Show("ID пациента должен состоять из 7 цифр", "Ошибка");
                return;
            }

            var paсient = Pacient.LoadFromFile(SearchPacientId);

            if (paсient == null)
            {
                MessageBox.Show("Пациент с таким ID не найден", "Ошибка");
                return;
            }

            CurrentPacient = paсient;
            MessageBox.Show($"{paсient.LastName} {paсient.Name}", "Пациент найден");

            SearchPacientId = "";
            OnPropertyChanged(nameof(SearchPacientId));
        }

        private void SafePacient_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPacient == null || string.IsNullOrEmpty(CurrentPacient.Id))
            {
                MessageBox.Show("Сначала найдите пациента", "Ошибка");
                return;
            }
            CurrentPacient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            CurrentPacient.LastDoctorId = CurrentDoctor.Id;
            CurrentPacient.SaveToFile();
            MessageBox.Show("Даннные сохранены", "Сохранение");
            UpdateStatus();
        }
    }
}