using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ControlEstudiantes.Repositories;

namespace ControlEstudiantes.ViewModels;

public class UpdateStudentViewModel
{
    private readonly IStudentRepository repository;

    public UpdateStudentViewModel(IStudentRepository repository)
    {
        this.repository = repository;
    }
}