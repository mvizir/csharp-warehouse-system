using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DesktopDevelopment.ViewModels
{
    public class CommandViewModel : BaseViewModel
    {
        public string DisplayName { get; set; }

        public ICommand Command { get; set; }

        public CommandViewModel(string displayName, ICommand command)
        {
            ArgumentNullException.ThrowIfNull(command);
            this.DisplayName = displayName;
            this.Command = command;
        }
    }
}
