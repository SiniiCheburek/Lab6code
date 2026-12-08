using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp99
{
    public class StudentComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (ReferenceEquals(x, y))
                return 0;

            if (x == null)
                return -1;

            if (y == null)
                return 1;

            Student s1 = (Student)x;
            Student s2 = (Student)y;

            int result = s2.Mark.CompareTo(s1.Mark);

            if (result == 0)
            {
                result = string.Compare(
                    s1.Name,
                    s2.Name,
                    StringComparison.OrdinalIgnoreCase);
            }

            return result;
        }
    }
}
