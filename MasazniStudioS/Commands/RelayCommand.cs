using System;
using System.Windows.Input;

namespace MasazniStudioS.Commands
{
    // Univerzální příkaz pro tlačítka ve WPF.
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        // Při vytvoření příkazu určíme,
        // jaká akce se má provést.
        public RelayCommand(Action execute,
                            Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // Ověření, zda je možné příkaz vykonat.
        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        // Vykonání příkazu.
        public void Execute(object? parameter)
        {
            _execute();
        }

        // Upozornění rozhraní na změnu dostupnosti příkazu.
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
            }
            remove
            {
                CommandManager.RequerySuggested -= value;
            }
        }
    }
}