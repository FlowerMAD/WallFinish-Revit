using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CoursePlugins.Models
{
    public class CommandVM
    {
        public string Name { get; private set; }

        public DelegateCommand<object> Command { get; private set; }

        public CommandVM(string name, DelegateCommand<object> command)
        {
            Name = name;
            Command = command;
        }
    }
}