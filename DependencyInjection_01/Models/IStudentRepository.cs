namespace DependencyInjection_01.Models
{
    public interface IStudentRepository
    {
        public Student GetStudentbyId(int id);
        public List<Student> GetAllStudents();
    }
}
