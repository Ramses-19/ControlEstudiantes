using System.Windows;
using ControlEstudiantes.Repositories;
using ControlEstudiantes.ViewModels;

namespace ControlEstudiantes;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new MenuRepository(), new StudentRepository());
    }
}