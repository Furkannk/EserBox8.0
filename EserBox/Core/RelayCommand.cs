using System;
using System.Windows.Input;

namespace EserBox.Core
{
    public class RelayCommand : ICommand
    {
        private Action<object> _execute;
        private Func<object, bool> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute (object paramiter)
        {
            return _canExecute == null || _canExecute(paramiter);
        }

        public void Execute(object paramiter)
        {
            _execute(paramiter);
        }

    }
}
