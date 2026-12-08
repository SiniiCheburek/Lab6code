using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class Logger
    {
        public ObservableCollection<LogEntry> Logs { get; set; }

        public Logger()
        {
            Logs = new ObservableCollection<LogEntry>();
        }

        public void Subscribe(Student student)
        {
            student.MarksChanged += OnMarksChanged;
        }

        public void Unsubscribe(Student student)
        {
            student.MarksChanged -= OnMarksChanged;
        }

        private void OnMarksChanged(
            object sender,
            MarksChangedEventArgs e)
        {
            string message =
                "Середній бал змінено з " +
                e.PreviousAverage.ToString("F2") +
                " на " +
                e.NewAverage.ToString("F2");

            Logs.Add(new LogEntry(
                e.StudentId,
                message,
                "Зміна оцінок"
            ));
        }
    }
}