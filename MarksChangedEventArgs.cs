using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class MarksChangedEventArgs : EventArgs
    {
        public int StudentId { get; set; }
        public double PreviousAverage { get; set; }
        public double NewAverage { get; set; }
        public DateTime EventTime { get; set; }

        public MarksChangedEventArgs(
            int studentId,
            double previousAverage,
            double newAverage)
        {
            StudentId = studentId;
            PreviousAverage = previousAverage;
            NewAverage = newAverage;
            EventTime = DateTime.Now;
        }
    }
}
