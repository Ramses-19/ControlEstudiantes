using ControlEstudiantes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ControlEstudiantes.Repositories;
using ControlEstudiantes.Models;



public class StudentRepository : IStudentRepository
{
    private static readonly List<Student> students = new();

    public IEnumerable<Student> GetAll()
    {
        return students;
    }

    public Student? GetById(int id)
    {
        return students.FirstOrDefault(s => s.Id == id);
    }

    public void Add(Student student)
    {
       
    }

    public void Update(Student student)
    {
       
    }

    public void Delete(int id)
    {
       
    }
}