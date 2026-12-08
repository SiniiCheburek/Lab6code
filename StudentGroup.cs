using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class StudentGroup
    {
        public string GroupName { get; set; }

        public ObservableCollection<Student> Students { get; set; }

        public StudentGroup()
        {
            GroupName = "КН-21";
            Students = new ObservableCollection<Student>();
        }
    }
}
