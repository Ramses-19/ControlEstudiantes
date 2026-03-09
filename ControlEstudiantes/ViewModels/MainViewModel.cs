using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlEstudiantes.Models;
using ControlEstudiantes.Repositories;

namespace ControlEstudiantes.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IMenuRepository menuRepository;
    private readonly IStudentRepository studentRepository;

    public ObservableCollection<MenuOption> MenuOptions { get; } = new();

    [ObservableProperty]
    private object? currentViewModel;

    public MainViewModel(IMenuRepository menuRepository, IStudentRepository studentRepository)
    {
        this.menuRepository = menuRepository;
        this.studentRepository = studentRepository;

        foreach (var option in this.menuRepository.GetMenuOptions())
        {
            MenuOptions.Add(option);
        }

        CurrentViewModel = new AddStudentViewModel(this.studentRepository);
    }

    [RelayCommand]
    private void Navigate(MenuOption? option)
    {
        if (option is null) return;

        CurrentViewModel = option.Route switch
        {
            "AddStudent" => new AddStudentViewModel(studentRepository),
            "UpdateStudent" => new UpdateStudentViewModel(studentRepository),
            "DeleteStudent" => new DeleteStudentViewModel(studentRepository),
            "ConsultStudent" => new ConsultStudentViewModel(studentRepository),
            "Average" => new AverageViewModel(studentRepository),
            "ListStudents" => new ListStudentsViewModel(studentRepository),
            _ => new AddStudentViewModel(studentRepository)
        };
    }
}