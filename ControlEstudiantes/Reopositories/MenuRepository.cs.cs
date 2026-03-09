using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlEstudiantes.Models;


namespace ControlEstudiantes.Repositories;

public class MenuRepository : IMenuRepository
{
    public IEnumerable<MenuOption> GetMenuOptions()
    {
        return new List<MenuOption>
        {
            new() { Title = "Agregar Estudiante", Route = "AddStudent" },
            new() { Title = "Modificar Estudiante", Route = "UpdateStudent" },
            new() { Title = "Eliminar Estudiante", Route = "DeleteStudent" },
            new() { Title = "Consultar Estudiante", Route = "ConsultStudent" },
            new() { Title = "Calcular Promedio", Route = "Average" },
            new() { Title = "Listar Todos", Route = "ListStudents" }
        };
    }
}



