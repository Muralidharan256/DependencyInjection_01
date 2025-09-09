namespace DependencyInjection_01.Models
{
    public class StudentRepository: IStudentRepository
    {
        private static List<Student> DataBase()
        {
            return new List<Student>() {
            new (){StudentID = 101,Name="Sameena",Department="EIE",Section="B",Gender="Female"},
            new (){StudentID = 102,Name="Karthik",Department="Bio",Section="A",Gender="Male"},
            new (){StudentID = 103,Name="Keerthi",Department="Pharm",Section="A",Gender="Female"},
            new (){StudentID = 104,Name="Sathya",Department="CSE",Section="B",Gender="Male"},
            new (){StudentID = 105,Name="Madhan",Department="ECE",Section="B",Gender="Male"}
            };
        }
        public Student GetStudentbyId(int ID)
        {
            return DataBase().FirstOrDefault(e => e.StudentID == ID) ?? new Student();
        }
        public List<Student> GetAllStudents()
        {
            return DataBase();
        }
    }

    public class MockStudentRepository : IStudentRepository
    {
        private static List<Student> DataBase()
        {
            return new List<Student>() {
            new (){StudentID = 101,Name="Mithali",Department="EIE",Section="B",Gender="Female"},
            new (){StudentID = 102,Name="Kholi",Department="Bio",Section="A",Gender="Male"},
            new (){StudentID = 103,Name="Deepti",Department="Pharm",Section="A",Gender="Female"},
            new (){StudentID = 104,Name="Sachin",Department="CSE",Section="B",Gender="Male"},
            new (){StudentID = 105,Name="MSD",Department="ECE",Section="B",Gender="Male"}
            };
        }
        public Student GetStudentbyId(int ID)
        {
            return DataBase().FirstOrDefault(e => e.StudentID == ID) ?? new Student();
        }
        public List<Student> GetAllStudents()
        {
            return DataBase();
        }
    }
}
