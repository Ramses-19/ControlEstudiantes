using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlEstudiantes.Repositories;

namespace ControlEstudiantes.ViewModels;

public class AverageViewModel
{
    private readonly IStudentRepository repository;

    public AverageViewModel(IStudentRepository repository)
    {
        this.repository = repository;
    }
}