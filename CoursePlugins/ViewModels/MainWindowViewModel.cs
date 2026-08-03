using CoursePlugins.Models;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CoursePlugins.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        public List<CommandVM> Commands { get; private set; }

        public MainWindowViewModel()
        {
            Commands = new List<CommandVM>()
            {
                new CommandVM("Кнопка 1", new Prism.Commands.DelegateCommand<object>(Button1)),
                new CommandVM("Кнопка 2", new Prism.Commands.DelegateCommand<object>(Button2)),
            };
        }
        private void Button1(object obj)
        {
            MessageBox.Show(nameof(Button1));
        }
        private void Button2(object obj)
        {
            MessageBox.Show(nameof(Button2));
        }
    }
}

 