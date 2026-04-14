using CAMILO_MachineProblem3.Models;
using Microsoft.AspNetCore.Mvc;

public class StudentController : Controller
{
    private static List<StudentProfile> students = new List<StudentProfile>();

    [Route("students")]
    public IActionResult Index()
    {
        return View(students);
    }

    [HttpGet] 
    [Route("students/register")]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [Route("students/register")]
    public IActionResult Register(StudentProfile profile)
    {
        if (ModelState.IsValid)
        {
            students.Add(profile);
            return RedirectToAction("Index");
        }
        return View(profile);
    }
}