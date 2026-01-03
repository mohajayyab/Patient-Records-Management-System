using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Projectwork2
{
    public class Patient : INotifyPropertyChanged
    {
        private string name;
        private string address;
        private DateTime dateOfBirth;
        private string gender;
        private int age;
        public string codeNumber;

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }
        public string Address
        {
            get => address;
            set { address = value; OnPropertyChanged(); }
        }
        public DateTime DateOfBirth
        {
            get => dateOfBirth;
            set
            {
                if (dateOfBirth != value)
                {
                    dateOfBirth = value;
                    OnPropertyChanged();
                    UpdateAge();
                }
            }
        }
        public int Age
        {
            get => age;
            set
            {
                if (age != value)
                {
                    age = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Gender
        {
            get => gender;
            set { gender = value; OnPropertyChanged(); }
        }
        public string CodeNumber
        {
            get => codeNumber;
            set
            {
               
                    codeNumber = GenerateUniqueCode();
                    OnPropertyChanged();
               
            }
        }

        private string GenerateUniqueCode()
        {
            Random random = new Random();
            return $"PN-{random.Next(1000, 9999)}"; ;  // Example format: PN-636123170215423004-1234
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void UpdateAge()
        {
            var today = DateTime.Today;
            Age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-Age)) Age--;
        }
    }
}
