using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WPF_PR7_ZHEREBCEV
{
    class Pacient : INotifyPropertyChanged
    {

        private string? _pacientId;
        public string PacientId
        {
            get => _pacientId;
            set
            {
                if (_pacientId != value)
                {
                    _pacientId = value;
                    OnPropertyChanged("PacientId");
                }
            }
        }

        private string? _name ;
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged("Name");
                }
            }
        }
        private string? _lastname ;
      
        public string Lastname
        {
            get => _lastname;
            set
            {
                if (_lastname != value)
                {
                    _lastname = value;
                    OnPropertyChanged("LastName");
                }
            }
        }
        private string? _middleName ;
        
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged("MiddleName");
                }
            }
        }
        private DateTime _birthday;

        public string Birthday
        {
            get => _birthday.ToString("dd.MM.yyyy");
            set
            {
                if (DateTime.TryParse(value, out DateTime newbirthday))
                {
                    if (_birthday != newbirthday)
                    {
                        _birthday = newbirthday;
                        OnPropertyChanged("Birthday");
                    }
                }
            }
        }

        private DateTime _DayPriem;
        public string DayPriem
        {
            get => _DayPriem.ToString("dd.MM.yyyy");
            set
            {
                if (DateTime.TryParse(value, out DateTime New_DayPriem))
                {
                    if (_DayPriem != New_DayPriem)
                    {
                        _DayPriem = New_DayPriem;
                        OnPropertyChanged("lastDayPriem");
                    }
                }
            }
        }
        private int _lastDoctor;
      
        public int LastDoctor
        {
            get => _lastDoctor;
            set
            {
                if (_lastDoctor != value)
                {
                    _lastDoctor = value;
                    OnPropertyChanged("lastDoctor");
                }
            }
        }
        private string? _diagnosis ;
      
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                if (_diagnosis != value)
                {
                    _diagnosis = value;
                    OnPropertyChanged("diagnosis");
                }
            }
        }
        private string? _recomendations ;
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                if (_recomendations != value)
                {
                    _recomendations = value;
                    OnPropertyChanged("recomendations");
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
