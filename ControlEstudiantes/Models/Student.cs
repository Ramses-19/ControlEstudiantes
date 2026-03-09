using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ControlEstudiantes.Models;




public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public double Grade1 { get; set; }
    public double Grade2 { get; set; }
    public double Grade3 { get; set; }

    public double Average => (Grade1 + Grade2 + Grade3) / 3;
}

