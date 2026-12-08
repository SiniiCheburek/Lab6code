using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class DeanOfficeNotifier
    {
        private HashSet<int> warnedStudents = new HashSet<int>();

        public ObservableCollection<string> Warnings { get; set; }

        public DeanOfficeNotifier()
        {
            Warnings = new ObservableCollection<string>();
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
            if (e.NewAverage < 3 && e.PreviousAverage > 0)
            {
                if (!warnedStudents.Contains(e.StudentId))
                {
                    warnedStudents.Add(e.StudentId);

                    string warning =
                        "ПОПЕРЕДЖЕННЯ! Студент №" +
                        e.StudentId +
                        ": середній бал знизився до " +
                        e.NewAverage.ToString("F2");

                    Warnings.Add(warning);
                }
            }
            else if (e.NewAverage >= 3)
            {
                warnedStudents.Remove(e.StudentId);
            }
        }
    }
}
