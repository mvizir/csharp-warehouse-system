using DesktopDevelopment.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DesktopDevelopment.ViewModels
{
    public class WorkspaceViewModel : BaseViewModel
    {
        public string DisplayName { get; set; }
        public ICommand CloseCommand { get; }

        public event EventHandler RequestClose;

        public WorkspaceViewModel(string displayName)
        {
            CloseCommand = new Command(() => this.OnRequestClose());
            DisplayName=displayName;
            RequestClose += (s, args) => Debug.WriteLine($"Request close {displayName}");
        }

        public void OnRequestClose()
        {
            this.RequestClose?.Invoke(this, EventArgs.Empty);
        }

    }
}
