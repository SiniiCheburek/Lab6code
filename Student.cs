using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class Student : INotifyPropertyChanged
    {
        private int id;
        private string name;
        private int age;
        private double mass;

        private List<double> marks = new List<double>();

        public event PropertyChangedEventHandler PropertyChanged;

        public event EventHandler<MarksChangedEventArgs> MarksChanged;

        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged("Id");
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged("Name");
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                age = value;
                OnPropertyChanged("Age");
            }
        }

        public double Mass
        {
            get { return mass; }
            set
            {
                mass = value;
                OnPropertyChanged("Mass");
            }
        }

        public IReadOnlyList<double> Marks
        {
            get { return marks.AsReadOnly(); }
        }

        public double Mark
        {
            get
            {
                if (marks.Count == 0)
                    return 0;

                return marks.Average();
            }
            set
            {
                SetMarks(new double[] { value });
            }
        }

        public Student()
        {
            name = "";
        }

        public void AddMark(double mark)
        {
            List<double> newMarks = new List<double>(marks);
            newMarks.Add(mark);
            SetMarks(newMarks);
        }

        public void SetMarks(IEnumerable<double> newMarks)
        {
            List<double> updatedMarks = new List<double>(newMarks);

            if (marks.SequenceEqual(updatedMarks))
                return;

            double previousAverage = Mark;

            marks = updatedMarks;

            OnPropertyChanged("Marks");
            OnPropertyChanged("Mark");

            OnMarksChanged(new MarksChangedEventArgs(
                Id,
                previousAverage,
                Mark
            ));
        }

        protected virtual void OnMarksChanged(
            MarksChangedEventArgs eventArgs)
        {
            MarksChanged?.Invoke(this, eventArgs);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }
}