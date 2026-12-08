using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class LogEntry
    {
        public DateTime Time { get; set; }
        public int StudentId { get; set; }
        public string Message { get; set; }
        public string EventType { get; set; }

        public LogEntry(
            int studentId,
            string message,
            string eventType)
        {
            Time = DateTime.Now;
            StudentId = studentId;
            Message = message;
            EventType = eventType;
        }
    }
}
