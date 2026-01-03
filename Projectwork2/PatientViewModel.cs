 using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace Projectwork2
{
    public class PatientViewModel : INotifyPropertyChanged
    {


        public ICommand SearchPatientCommand { get; private set; }


        private string GenerateUniqueCode()
        {
            Random random = new Random();
            return $"PN-{random.Next(1000, 9999)}"; ;  // Example format: PN-636123170215423004-1234
        }


        private ObservableCollection<Patient> _patients ;
        private Patient _newPatient = new Patient();
        public Patient NewPatient
        {
            get => _newPatient;
            set
            {
                if (_newPatient != value)
                {
                    _newPatient = value;
                    OnPropertyChanged(nameof(NewPatient));
                    UpdateAge(); // Update age when DateOfBirth changes
                }
            }
        }
        public List<string> Genders { get; } = new List<string> { "Male", "Female", "Other" };

        public string SelectedGender { get; set; } // Bind this property to the ComboBox

        private string gender;
        public string Gender
        {
            get => gender;
            set
            {
                if (gender != value)
                {
                    gender = value;
                    OnPropertyChanged(nameof(Gender));
                }
            }
        }

        private string _searchCodeNumber;
        public string SearchCodeNumber
        {
            get { return _searchCodeNumber; }
            set
            {
                if (_searchCodeNumber != value)
                {
                    _searchCodeNumber = value;
                    OnPropertyChanged(nameof(SearchCodeNumber));
                }
            }
        }

        private Patient _selectedPatient;
        public Patient SelectedPatient
        {
            get => _selectedPatient;
            set
            {
                if (_selectedPatient != value)
                {
                    _selectedPatient = value;
                    OnPropertyChanged(nameof(SelectedPatient));
                }
            }
        }


        private void UpdateAge()
        {
            NewPatient.Age = DateTime.Today.Year - NewPatient.DateOfBirth.Year;
            if (NewPatient.DateOfBirth > DateTime.Today.AddYears(-NewPatient.Age)) NewPatient.Age--;
            OnPropertyChanged(nameof(NewPatient.Age));
        }


        public ObservableCollection<Patient> Patients
        {
            get => _patients;
            set
            {
                if (_patients != value)
                {
                    _patients = value;
                    OnPropertyChanged(nameof(Patients));
                }
            }
        }


        public ICommand AddPatientCommand { get; private set; }

        public PatientViewModel()


        {
            SearchPatientCommand = new RelayCommand(SearchPatient);

             void SearchPatient()
            {
                var foundPatient = Patients.FirstOrDefault(p => p.CodeNumber == SearchCodeNumber);
                SelectedPatient = foundPatient; // This will automatically update the UI if binding is set correctly.
            }

            Patients = new ObservableCollection<Patient>() {

                new Patient(){
                Name = "Ahmed",
                Address = "Budapest",
                DateOfBirth = new DateTime(2001, 8, 20),
                Age = 22,
                Gender = "Male",
                codeNumber = "PN-1022"
                },

                new Patient(){
                Name = "Dana",
                Address = "Szged",
                DateOfBirth = new DateTime(2000, 4, 3),
                Age = 22,
                Gender = "Male",
                codeNumber = "PN-1023"
                },


                new Patient(){
                Name = "Mohammed",
                Address = "Budapest",
                DateOfBirth = new DateTime(2001, 5, 10),
                Age = 22,
                Gender = "Male",
                codeNumber = "PN-1024"
                }



            };
            AddPatientCommand = new RelayCommand(AddPatient);
            NewPatient = new Patient
            {
                CodeNumber = NewPatient.CodeNumber
            };
        }

        private void AddPatient()
        {

          


            Patients.Add(new Patient
            {
                Name = NewPatient.Name,
                Address = NewPatient.Address,
                DateOfBirth = NewPatient.DateOfBirth,
                Age = NewPatient.Age,
                Gender = NewPatient.Gender,
                codeNumber = GenerateUniqueCode()
            });

            // Optionally reset NewPatient or clear fields
            NewPatient = new Patient(); // Reset or clear each field


        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


    }
}