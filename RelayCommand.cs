using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp99
{
    public class RelayCommand : ICommand
    {
        public delegate void ExecuteDelegate();
        public delegate bool CanExecuteDelegate();

        private readonly ExecuteDelegate execute;
        private readonly CanExecuteDelegate? canExecute;

        public RelayCommand(
            ExecuteDelegate execute,
            CanExecuteDelegate? canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute();
        }

        public void Execute(object? parameter)
        {
            execute();
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}