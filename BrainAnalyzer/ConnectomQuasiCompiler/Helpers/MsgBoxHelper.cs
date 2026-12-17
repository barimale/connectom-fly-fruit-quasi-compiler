using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace ConnectomQuasiCompiler.Helpers
{
    public class MsgBoxHelper // WIP zrobic custom
    {
        private readonly MessageBoxResult _result;

        private MsgBoxHelper(MessageBoxResult result)
        {
            _result = result;
        }

        // Wyświetla okno i zwraca instancję MsgBox do dalszego łańcuchowania
        public static MsgBoxHelper Show(
            string message,
            string caption = "",
            MessageBoxButton buttons = MessageBoxButton.YesNo,
            MessageBoxImage icon = MessageBoxImage.Question)
        {
            var result = MessageBox.Show(message, caption, buttons, icon);
            return new MsgBoxHelper(result);
        }

        // Wykonuje akcję, jeśli użytkownik kliknął OK lub Tak
        public MsgBoxHelper OnSuccess(Action action)
        {
            if (_result == MessageBoxResult.OK || _result == MessageBoxResult.Yes)
            {
                action?.Invoke();
            }
            return this;
        }

        // Opcjonalnie: wykonuje akcję, jeśli użytkownik anulował lub kliknął Nie
        public MsgBoxHelper OnCancel(Action action)
        {
            if (_result == MessageBoxResult.Cancel || _result == MessageBoxResult.No)
            {
                action?.Invoke();
            }
            return this;
        }
    }
}
