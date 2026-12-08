using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace WpfApp99
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Student> Students { get; set; }

        public Logger Logger { get; set; }

        public DeanOfficeNotifier DeanNotifier { get; set; }

        public ObservableCollection<LogEntry> Logs
        {
            get { return Logger.Logs; }
        }

        public ObservableCollection<string> Warnings
        {
            get { return DeanNotifier.Warnings; }
        }

        public ICollectionView StudentsView { get; }

        private readonly Repository<Student> repository = new();

        private readonly Dictionary<string, Comparison<Student>> sortMethods;

        private string searchText = "";
        private string sortType = "Name";
        private double minMark = 0;
        private string markSearchMode = "Усі";

        private Student? selectedStudent;

        private string newName = "";
        private int newAge = 18;
        private double newMass = 65;
        private double newMark = 80;

        private readonly string jsonFile = "students.json";

        public event PropertyChangedEventHandler? PropertyChanged;

        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
                StudentsView.Refresh();
            }
        }

        public string SortType
        {
            get => sortType;
            set
            {
                sortType = value;
                OnPropertyChanged();
                ApplySort();
            }
        }

        public double MinMark
        {
            get => minMark;
            set
            {
                minMark = value;
                OnPropertyChanged();
                StudentsView.Refresh();
            }
        }

        public string MarkSearchMode
        {
            get => markSearchMode;
            set
            {
                markSearchMode = value;
                OnPropertyChanged();
                StudentsView.Refresh();
            }
        }

        public Student? SelectedStudent
        {
            get => selectedStudent;
            set
            {
                selectedStudent = value;
                OnPropertyChanged();

                if (value != null)
                {
                    NewName = value.Name;
                    NewAge = value.Age;
                    NewMass = value.Mass;
                    NewMark = value.Mark;
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string NewName
        {
            get => newName;
            set
            {
                newName = value;
                OnPropertyChanged();
            }
        }

        public int NewAge
        {
            get => newAge;
            set
            {
                newAge = value;
                OnPropertyChanged();
            }
        }

        public double NewMass
        {
            get => newMass;
            set
            {
                newMass = value;
                OnPropertyChanged();
            }
        }

        public double NewMark
        {
            get => newMark;
            set
            {
                newMark = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand ComplexSortCommand { get; }

        public MainViewModel()
        {
            Students = new ObservableCollection<Student>();

            Logger = new Logger();
            DeanNotifier = new DeanOfficeNotifier();

            StudentsView =
                CollectionViewSource.GetDefaultView(Students);

            StudentsView.Filter = FilterStudent;

            sortMethods = new Dictionary<string, Comparison<Student>>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = delegate (Student a, Student b)
                {
                    return string.Compare(
                        a.Name,
                        b.Name,
                        true,
                        CultureInfo.GetCultureInfo("uk-UA"));
                },

                ["Age"] = delegate (Student a, Student b)
                {
                    return a.Age.CompareTo(b.Age);
                },

                ["Mass"] = delegate (Student a, Student b)
                {
                    return a.Mass.CompareTo(b.Mass);
                },

                ["Mark"] = delegate (Student a, Student b)
                {
                    return b.Mark.CompareTo(a.Mark);
                }
            };

            AddCommand = new RelayCommand(
                delegate
                {
                    AddStudent();
                });

            UpdateCommand = new RelayCommand(
                delegate
                {
                    UpdateStudent();
                },
                delegate
                {
                    return SelectedStudent != null;
                });

            RemoveCommand = new RelayCommand(
                delegate
                {
                    RemoveStudent();
                },
                delegate
                {
                    return SelectedStudent != null;
                });

            SaveCommand = new RelayCommand(
                delegate
                {
                    SaveData();
                });

            LoadCommand = new RelayCommand(
                delegate
                {
                    LoadData();
                });

            ExportCommand = new RelayCommand(
                delegate
                {
                    ExportCsv();
                });

            ClearCommand = new RelayCommand(
                delegate
                {
                    ClearSearch();
                });

            ComplexSortCommand = new RelayCommand(
                delegate
                {
                    ComplexSort();
                });

            AddTestStudents();

            SubscribeStudents();

            ApplySort();
        }


        private void SubscribeStudents()
        {
            foreach (Student student in Students)
            {
                SubscribeStudent(student);
            }
        }

        private void SubscribeStudent(Student student)
        {
            Logger.Subscribe(student);
            DeanNotifier.Subscribe(student);
        }

        private void UnsubscribeStudent(Student student)
        {
            Logger.Unsubscribe(student);
            DeanNotifier.Unsubscribe(student);
        }


        private void AddTestStudents()
        {
            AddToCollections(new Student
            {
                Id = 1,
                Name = "Андрій Дем'янчук",
                Age = 19,
                Mass = 70,
                Mark = 75
            });

            AddToCollections(new Student
            {
                Id = 2,
                Name = "Ярослав Кузненко",
                Age = 20,
                Mass = 65,
                Mark = 95
            });

            AddToCollections(new Student
            {
                Id = 3,
                Name = "Олександр Мільга",
                Age = 18,
                Mass = 75,
                Mark = 75
            });

            AddToCollections(new Student
            {
                Id = 4,
                Name = "Мирослава Землероб",
                Age = 19,
                Mass = 52,
                Mark = 90
            });
        }

        private void AddToCollections(Student student)
        {
            repository.Add(student);
            Students.Add(student);
        }


        private void AddStudent()
        {
            if (!ValidateInput())
                return;

            int id = Students.Count == 0
                ? 1
                : Students.Max(s => s.Id) + 1;

            Student student = new Student
            {
                Id = id,
                Name = NewName.Trim(),
                Age = NewAge,
                Mass = NewMass,
                Mark = NewMark
            };

            AddToCollections(student);

            SubscribeStudent(student);

            SearchText = "";
            ApplySort();
        }


        private void UpdateStudent()
        {
            if (SelectedStudent == null || !ValidateInput())
                return;

            Student student = SelectedStudent;

            student.Name = NewName.Trim();
            student.Age = NewAge;
            student.Mass = NewMass;

            student.Mark = NewMark;

            StudentsView.Refresh();
            ApplySort();
        }


        private void RemoveStudent()
        {
            if (SelectedStudent == null)
                return;

            Student student = SelectedStudent;

            UnsubscribeStudent(student);

            repository.Remove(student);
            Students.Remove(student);

            SelectedStudent = null;
        }


        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(NewName))
            {
                MessageBox.Show("Введіть ім'я студента!");
                return false;
            }

            if (NewAge < 16 || NewAge > 100)
            {
                MessageBox.Show("Некоректний вік!");
                return false;
            }

            if (NewMass <= 0 || NewMass > 300)
            {
                MessageBox.Show("Некоректна маса!");
                return false;
            }

            if (NewMark < 0 || NewMark > 100)
            {
                MessageBox.Show(
                    "Середній бал повинен бути від 0 до 100!");
                return false;
            }

            return true;
        }


        private bool NameMatches(Student student)
        {
            return string.IsNullOrWhiteSpace(SearchText) ||
                   student.Name.Contains(
                       SearchText,
                       StringComparison.OrdinalIgnoreCase);
        }

        private bool FilterStudentLess(Student student)
        {
            return student.Mark < MinMark;
        }

        private bool FilterStudentMore(Student student)
        {
            return student.Mark > MinMark;
        }

        private bool FilterStudent(object item)
        {
            if (item is not Student student)
                return false;

            bool nameMatches = NameMatches(student);

            bool markMatches = MarkSearchMode switch
            {
                "Менше" => FilterStudentLess(student),
                "Більше" => FilterStudentMore(student),
                _ => true
            };

            return nameMatches && markMatches;
        }


        private void ApplySort()
        {
            var view = StudentsView as ListCollectionView;

            if (view == null)
                return;

            view.CustomSort = null;
            view.SortDescriptions.Clear();

            if (sortMethods.TryGetValue(
                SortType, out var comparison))
            {
                view.CustomSort =
                    Comparer<Student>.Create(comparison);
            }

            view.Refresh();
        }

        private void ComplexSort()
        {
            var view = StudentsView as ListCollectionView;

            if (view == null)
                return;

            view.SortDescriptions.Clear();
            view.CustomSort = new StudentComparer();

            view.Refresh();
        }


        private void ClearSearch()
        {
            SearchText = "";
            MinMark = 0;
            MarkSearchMode = "Усі";
        }


        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    Students.ToList(),
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(
                    jsonFile,
                    json,
                    Encoding.UTF8);

                MessageBox.Show("Дані успішно збережено!");
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    "Помилка запису файлу: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    "Немає доступу до файлу: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                if (!File.Exists(jsonFile))
                {
                    MessageBox.Show(
                        "Файл students.json не знайдено.");
                    return;
                }

                string json = File.ReadAllText(
                    jsonFile, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(json))
                {
                    MessageBox.Show("Файл порожній.");
                    return;
                }

                List<Student>? loadedStudents =
                    JsonSerializer.Deserialize<List<Student>>(json);

                if (loadedStudents == null)
                {
                    MessageBox.Show(
                        "Файл не містить списку студентів.");
                    return;
                }

                if (loadedStudents.Any(s =>
                    s == null ||
                    s.Id <= 0 ||
                    string.IsNullOrWhiteSpace(s.Name) ||
                    s.Age < 0 ||
                    s.Mass < 0 ||
                    s.Mark < 0 ||
                    s.Mark > 100) ||
                    loadedStudents.Select(s => s.Id)
                    .Distinct().Count() != loadedStudents.Count)
                {
                    MessageBox.Show(
                        "Файл містить некоректні дані.");
                    return;
                }

                foreach (Student student in Students)
                {
                    UnsubscribeStudent(student);
                }

                Students.Clear();

                foreach (Student student in repository.GetAll())
                    repository.Remove(student);

                foreach (Student student in loadedStudents)
                {
                    AddToCollections(student);
                }

                SubscribeStudents();

                SelectedStudent = null;
                SearchText = "";
                MinMark = 0;
                MarkSearchMode = "Усі";

                ApplySort();

                MessageBox.Show("Дані успішно завантажено!");
            }
            catch (JsonException ex)
            {
                MessageBox.Show(
                    "Помилка формату JSON: " + ex.Message);
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    "Помилка читання файлу: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    "Немає доступу до файлу: " + ex.Message);
            }
        }

        private void ExportCsv()
        {
            try
            {
                StringBuilder csv = new StringBuilder();

                csv.AppendLine("Id;Name;Age;Mass;Mark");

                foreach (Student s in Students)
                {
                    csv.AppendLine(
                        $"{s.Id};{EscapeCsv(s.Name)};" +
                        $"{s.Age};" +
                        $"{s.Mass.ToString(CultureInfo.InvariantCulture)};" +
                        $"{s.Mark.ToString(CultureInfo.InvariantCulture)}");
                }

                File.WriteAllText(
                    "students.csv",
                    csv.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show("Експорт у CSV виконано!");
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    "Помилка експорту: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    "Немає доступу до файлу: " + ex.Message);
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
