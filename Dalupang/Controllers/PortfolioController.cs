using System.Collections.Generic;
using System.Web.Mvc;
using Dalupang.Models;

namespace Dalupang.Controllers
{
    public class PortfolioController : Controller
    {
        // GET: Portfolio/Profile
        public ActionResult Profile()
        {
            return View();
        }

        // GET: Portfolio/Subjects
        public ActionResult Subjects()
        {
            var semesters = new List<SemesterRecord>
            {
                new SemesterRecord
                {
                    SemesterLabel = "1st Year - 1st Semester",
                    AcademicYear = "2023-2024",
                    Subjects = new List<Subject>
                    {
                        new Subject { CourseCode = "GEC 001", CourseDescription = "Understanding the Self", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "GEC 002", CourseDescription = "Readings in Philippine History", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "GEC 003", CourseDescription = "The Contemporary World", Units = 3, Grade = 2.00 },
                        new Subject { CourseCode = "GEC 004", CourseDescription = "Mathematics in the Modern World", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "CC 101", CourseDescription = "Introduction to Computing", Units = 3, Grade = 1.25 },
                        new Subject { CourseCode = "CC 102", CourseDescription = "Computer Programming 1", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "PE 1", CourseDescription = "Physical Education 1", Units = 2, Grade = 1.25 },
                        new Subject { CourseCode = "NSTP 1", CourseDescription = "National Service Training Program 1", Units = 3, Grade = 1.00 }
                    }
                },
                new SemesterRecord
                {
                    SemesterLabel = "1st Year - 2nd Semester",
                    AcademicYear = "2023-2024",
                    Subjects = new List<Subject>
                    {
                        new Subject { CourseCode = "GEC 005", CourseDescription = "Purposive Communication", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "GEC 006", CourseDescription = "Art Appreciation", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "GEC 007", CourseDescription = "Science, Technology and Society", Units = 3, Grade = 2.00 },
                        new Subject { CourseCode = "GEC 008", CourseDescription = "Ethics", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "CC 103", CourseDescription = "Computer Programming 2", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "CC 104", CourseDescription = "Data Structures and Algorithms", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "PE 2", CourseDescription = "Physical Education 2", Units = 2, Grade = 1.50 },
                        new Subject { CourseCode = "NSTP 2", CourseDescription = "National Service Training Program 2", Units = 3, Grade = 1.00 }
                    }
                },
                new SemesterRecord
                {
                    SemesterLabel = "2nd Year - 1st Semester",
                    AcademicYear = "2024-2025",
                    Subjects = new List<Subject>
                    {
                        new Subject { CourseCode = "GEC 009", CourseDescription = "Life and Works of Rizal", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "CC 105", CourseDescription = "Information Management", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "CC 106", CourseDescription = "Application Development and Emerging Technologies", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "WS 101", CourseDescription = "Web Systems and Technologies", Units = 3, Grade = 1.25 },
                        new Subject { CourseCode = "PF 101", CourseDescription = "Object-Oriented Programming", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "PE 3", CourseDescription = "Physical Education 3", Units = 2, Grade = 1.25 }
                    }
                }
            };

            return View(semesters);
        }

        // GET: Portfolio/Skills
        public ActionResult Skills()
        {
            return View();
        }

        // GET: Portfolio/Contact
        public ActionResult Contact()
        {
            return View();
        }
    }
}
