using System.Collections.Generic;

namespace Dalupang.Models
{
    public class Subject
    {
        public string CourseCode { get; set; }
        public string CourseDescription { get; set; }
        public int Units { get; set; }
        public double Grade { get; set; }
    }

    public class SemesterRecord
    {
        public string SemesterLabel { get; set; }
        public string AcademicYear { get; set; }
        public List<Subject> Subjects { get; set; }
    }
}
