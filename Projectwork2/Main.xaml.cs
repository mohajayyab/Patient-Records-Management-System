using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using Newtonsoft.Json;
namespace Projectwork2
{
    /// <summary>
    /// Interaction logic for Main.xaml
    /// </summary>
    public partial class Main : Window, INotifyPropertyChanged
    {
        public ObservableCollection<Patient> Patients { get; private set; } = new ObservableCollection<Patient>();
        public ICommand AddPatientCommand { get; private set; }
        public ICommand ExportCommand { get; private set; }
        public ICommand ImportCommand { get; private set; }

        public Main()
        {
            InitializeComponent();

            // Initialize commands
            AddPatientCommand = new RelayCommand(AddPatient);
            ExportCommand = new RelayCommand(ExportData);
            ImportCommand = new RelayCommand(ImportData);

            // Set the DataContext to this instance of Main (optional)
            DataContext = this;
        }
        private int lastCodeNumber = 4579;
        private void AddPatient(object parameter)
        {
            lastCodeNumber++;
            // Add a new patient to the collection
            Patients.Add(new Patient { Name = "New Patient", Address = "123 New St", DateOfBirth = DateTime.Today , CodeNumber = $"PN-{lastCodeNumber}" });
            OnPropertyChanged(nameof(Patients));
            
        }

        private void ExportData(object parameter)
        {
            // Serialize the collection to JSON and write to a file
            string json = JsonConvert.SerializeObject(Patients);
            File.WriteAllText("patients.json", json);
        }

        private void ImportData(object parameter)
        {
            // Read JSON from a file and deserialize it to the collection
            string json = File.ReadAllText("patients.json");
            var patients = JsonConvert.DeserializeObject<ObservableCollection<Patient>>(json);
            Patients = patients ?? new ObservableCollection<Patient>();
            OnPropertyChanged(nameof(Patients));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
