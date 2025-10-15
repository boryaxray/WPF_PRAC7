using System.ComponentModel;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_PR7_ZHEREBCEV
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        bool login = false;
        Random random = new Random();
        private Doctor doctor = new Doctor();
        private Pacient pacient = new Pacient();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            UpdateStats();
        }

        private void Insert(object sender, RoutedEventArgs e)
        {
            if (!login)
            {
                MessageBox.Show("Вход обязателен");
            }
            else
            {
                var pacient = (Pacient)Resources["pacient"];
                string patientId = pacient.PacientId;
                string filePath = $"Pacients/P_{patientId}.json";
                string json = File.ReadAllText(filePath);
                var Pacient1 = JsonSerializer.Deserialize<Pacient>(json);
                if (Pacient1 != null)
                {
                    Pacient1.DayPriem = DateTime.Now.ToString("dd.MM.yyyy");
                    Pacient1.LastDoctor = doctor.DoctorId;
                    Pacient1.Diagnosis = pacient.Diagnosis;
                    Pacient1.Recomendations = pacient.Recomendations;
                    var Encoder = new JsonSerializerOptions//Кодировка для файла
                    {
                        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                        WriteIndented = true
                    };
                    string new_json = JsonSerializer.Serialize(pacient, Encoder);
                    File.WriteAllText(filePath, new_json);

                    MessageBox.Show("Данные приема внесены!");
                    UpdateStats();
                }
            }
        }

        private void Add_Pacient(object sender, RoutedEventArgs e)
        {
            if (!login)
            {
                MessageBox.Show("Вход обязателен");
            }
            else
            {
                var pacient = (Pacient)Resources["pacient"];
                string newId;
                do
                {
                    newId = random.Next(1, 100000).ToString();//Генерация ID
                } while (File.Exists($"Pacients/P_{newId}.json"));
                pacient.LastDoctor = doctor.DoctorId;
                var Encoder = new JsonSerializerOptions//Кодировка для файла
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                    WriteIndented = true
                };
                string json = JsonSerializer.Serialize(pacient, Encoder);
                File.WriteAllText($"Pacients/P_{newId}.json", json);

                MessageBox.Show($"ID пациента: {newId}");
                UpdateStats();
                ResetPacient(sender, e);
            }
        }

        private void Edit_Pacient(object sender, RoutedEventArgs e)
        {
            if (!login)
            {
                MessageBox.Show("Вход обязателен");
            }
            else
            {
                var pacient = (Pacient)Resources["pacient"];
                string patientId = pacient.PacientId;
                string filePath = $"Pacients/P_{patientId}.json";
                string json = File.ReadAllText(filePath);
                var Pacient1 = JsonSerializer.Deserialize<Pacient>(json);

                if (Pacient1 != null)
                {
                    pacient.LastDoctor = doctor.DoctorId;
                    // Обновляем данные
                    Pacient1.Name = pacient.Name;
                    Pacient1.Lastname = pacient.Lastname;
                    Pacient1.MiddleName = pacient.MiddleName;
                    Pacient1.LastDoctor= doctor.DoctorId;
                    Pacient1.Birthday = DateTime.Now.ToString("dd.MM.yyyy");
                    var Encoder = new JsonSerializerOptions//Кодировка для файла
                    {
                        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                        WriteIndented = true
                    };
                    // Сохраняем обратно
                    string new_json = JsonSerializer.Serialize(pacient, Encoder);
                    File.WriteAllText(filePath, new_json);

                    MessageBox.Show("Данные приема внесены!");
                    UpdateStats();
                }
            }
        }

        private void Auth(object sender, RoutedEventArgs e)
        {

            var doctor1 = (Doctor)Resources["doctor"];
            int doctorId = doctor1.DoctorId;
            string password = doctor1.Password;
            string filePath = $"Doctors/D_{doctorId}.json";
            string json = File.ReadAllText(filePath);
            var foundDoctor = JsonSerializer.Deserialize<Doctor>(json);

            if (foundDoctor != null && foundDoctor.Password == password)
            {
                login = true;
                doctor = foundDoctor; // Сохраняем данные авторизованного доктора

                // Обновляем UI с данными авторизованного доктора
                doctor1.Name = foundDoctor.Name;
                doctor1.Lastname = foundDoctor.Lastname;
                doctor1.MiddleName = foundDoctor.MiddleName;
                doctor1.Specialisation = foundDoctor.Specialisation;
            }
            }

        private void Register(object sender, RoutedEventArgs e)
        {
           
                var doctor = (Doctor)Resources["doctor"];
                string newId;
                do
                {
                    newId = random.Next(1, 100000).ToString();//Генерация ID
                } while (File.Exists($"Doctors/D_{newId}.json"));
                 var Encoder = new JsonSerializerOptions//Кодировка для файла
                 {
                 Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
                 };
                string json = JsonSerializer.Serialize(doctor, Encoder);
                File.WriteAllText($"Doctors/D_{newId}.json", json);

                MessageBox.Show($"Ваш ID: {newId}");
                UpdateStats();
                ResetDoctor(sender,e);
        }

        private void Search(object sender, RoutedEventArgs e)
        {
            if (!login)
            {
                MessageBox.Show("Вход обязателен");
            }
            else
            {
                var pacient = (Pacient)Resources["pacient"];
                string id = pacient.PacientId;
                if (string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Введите ID пациента");
                    return;
                }
                string filePath = $"Pacients/P_{id}.json";
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Пациент не найден");
                    return;
                }
                string json = File.ReadAllText(filePath);
                var foundPacient = JsonSerializer.Deserialize<Pacient>(json);
                if (foundPacient != null)
                {
                    pacient.Name = foundPacient.Name;
                    pacient.Lastname = foundPacient.Lastname;
                    pacient.MiddleName = foundPacient.MiddleName;
                    pacient.Birthday = foundPacient.Birthday;
                    pacient.DayPriem = foundPacient.DayPriem;
                    pacient.LastDoctor = foundPacient.LastDoctor;
                    pacient.Diagnosis = foundPacient.Diagnosis;
                    pacient.Recomendations = foundPacient.Recomendations;
                }
            }
        }
        private void UpdateStats()
        {
            int doctors = Directory.Exists("Doctors") ? Directory.GetFiles("Doctors", "D_*.json").Length : 0;
            int pacients = Directory.Exists("Pacients") ? Directory.GetFiles("Pacients", "P_*.json").Length : 0;

            DoctorCount = $"Количество докторов: {doctors}";
            PacientCount = $"Количество пациентов: {pacients}";
        }

        private void ResetDoctor(object sender, RoutedEventArgs e)
        {
            var doctor = (Doctor)Resources["doctor"];
            doctor.Name = "";
            doctor.MiddleName = "";
            doctor.Lastname = "";
            doctor.Specialisation = "";
            doctor.Password = "";
        }
        private void ResetPacient(object sender, RoutedEventArgs e)
        {
            var pacient = (Pacient)Resources["pacient"];
            pacient.Name = "";
            pacient.MiddleName = "";
            pacient.Lastname = "";
            pacient.Diagnosis = "";
            pacient.Birthday = DateTime.Now.ToString("dd.MM.yyyy");
            pacient.DayPriem = DateTime.Now.ToString("dd.MM.yyyy");
            pacient.Recomendations = "";
            pacient.PacientId = "";
        }


        private string? _pacientCount;
        public string PacientCount
        {
            get => _pacientCount;
            set
            {
                if (_pacientCount != value)
                {
                    _pacientCount = value;
                    OnPropertyChanged("PacientCount");
                }
            }
        }
        private string? _doctorCount;
        public string DoctorCount
        {
            get => _doctorCount;
            set
            {
                if (_doctorCount != value)
                {
                    _doctorCount = value;
                    OnPropertyChanged("DoctorCount");
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}