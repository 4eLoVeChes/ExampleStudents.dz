using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ExampleStudent.Models;
using ExampleStudent.Commands;

using Tmds.DBus.Protocol;

namespace ExampleStudent.MainViewModel
{
    
    public class MainViewModels : INotifyPropertyChanged
    {
        private const string ConnectionString = "Data Source=app.db";

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<Student> Students { get; set; }

        public ICommand LoadStudentCommand { get; }

        public MainViewModels()
        {
            LoadStudentCommand = new AsyncRelayCommand(LoadStudentAsync);           
            Students = new List<Student>();
        }
        
        private string _name = "";
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();

            }
        }
        private int _age;
        public int Age 
        {
            get => _age;
         set 
            {
               if (_age < 0)
                {
                    return;
                }
                OnPropertyChanged();
            }
        }
          
       private string _info = "";
        public string Info
        {
            get => _info;
            set
            {
                _info = value;
                OnPropertyChanged();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }


        private async Task LoadStudentAsync()
        {
            _isLoading = true;
            Info = "Загрузка данных...";
            Students.Clear();

            await Task.Delay(1500); 

            
            using (var context = new AppDbContext())
            {
               
                var result = context.Student
                    .OrderBy(e => e.Id)
                    .ToList();

               
                Students.AddRange(result);
            }
            Info = "Данные Загруженный!";
            _isLoading = false;

        }
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
