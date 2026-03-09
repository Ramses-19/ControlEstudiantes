using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlEstudiantes.Models;


namespace ControlEstudiantes.Repositories;

public interface IMenuRepository
{
    IEnumerable<MenuOption> GetMenuOptions();
}