using DependencyInjection_01.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection_01.Controllers
{
    public class StudentController: Controller
    {
        // StudentRepository studentRepository=new StudentRepository();
        private readonly IStudentRepository _repository = null;
        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            List<Student> allStudentDetails=_repository.GetAllStudents();
            return new JsonResult(allStudentDetails);
        }
        public IActionResult GetStudentDetails(int id)
        {
            Student studentbyId = _repository.GetStudentbyId(id);
            return new JsonResult(studentbyId);
        }
    }
}
