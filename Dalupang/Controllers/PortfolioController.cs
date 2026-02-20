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
                    AcademicYear = "2024-2025",
                    Subjects = new List<Subject>
                    {
                        new Subject { CourseCode = "CC 102", CourseDescription = "Fundamentals of Programming", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "GEE 1", CourseDescription = "Gender and Society", Units = 3, Grade = 1.25 },
                        new Subject { CourseCode = "CC 101", CourseDescription = "Introduction to Computing", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "MATH 1", CourseDescription = "Mathematics in the Modern World", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "NSTP 1", CourseDescription = "National Service Training Program 1", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "GEE 2", CourseDescription = "People and the Earth's Ecosystems", Units = 3, Grade = 2.50 },
                        new Subject { CourseCode = "PE 1", CourseDescription = "Physical Fitness and Wellness", Units = 2, Grade = 1.00 },
                        new Subject { CourseCode = "WS 101", CourseDescription = "Web Systems and Technologies 1 (Electives)", Units = 3, Grade = 1.25 }
                    }
                },
                new SemesterRecord
                {
                    SemesterLabel = "1st Year - 2nd Semester",
                    AcademicYear = "2024-2025",
                    Subjects = new List<Subject>
                    {
                        new Subject { CourseCode = "CC 103", CourseDescription = "Intermediate Programming", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "NSTP 2", CourseDescription = "National Service Training Program 2", Units = 3, Grade = 1.25 },
                        new Subject { CourseCode = "NET 101", CourseDescription = "Networking 1", Units = 3, Grade = 2.00 },
                        new Subject { CourseCode = "GEE 3", CourseDescription = "Philippine Popular Culture", Units = 3, Grade = 2.00 },
                        new Subject { CourseCode = "PT 101", CourseDescription = "Platform Technologies (Elective)", Units = 3, Grade = 2.00 },
                        new Subject { CourseCode = "ENG 1", CourseDescription = "Purposive Communication", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "PE 2", CourseDescription = "Rhytmic Activities", Units = 2, Grade = 1.25 },
                        new Subject { CourseCode = "SCI 1", CourseDescription = "Science, Technology and Society", Units = 3, Grade = 2.00 }
                    }
                },
                new SemesterRecord
                {
                    SemesterLabel = "2nd Year - 1st Semester",
                    AcademicYear = "2025-2026",
                    Subjects = new List<Subject>
                    {
                        new Subject { CourseCode = "HUM 1", CourseDescription = "Art Appreciation", Units = 3, Grade = 1.75 },
                        new Subject { CourseCode = "CC 104", CourseDescription = "Data Structures and Algorithms", Units = 3, Grade = 1.00 },
                        new Subject { CourseCode = "PE 3", CourseDescription = "Individual and Dual Sports", Units = 2, Grade = 1.50 },
                        new Subject { CourseCode = "CC 105", CourseDescription = "Information Management", Units = 3, Grade = 1.50 },
                        new Subject { CourseCode = "NET 102", CourseDescription = "Networking 2", Units = 3, Grade = 1.00 },
                        new Subject { CourseCode = "PF 101", CourseDescription = "Object-Oriented Programming", Units = 3, Grade = 1.25 },
                        new Subject { CourseCode = "IS 104", CourseDescription = "System Analysis and Design" , Units = 3, Grade = 2.00 }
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
