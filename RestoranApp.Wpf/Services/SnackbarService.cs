using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.Wpf.Services
{
    public static class SnackbarService
    {
        public static SnackbarMessageQueue MessageQueue
            = new SnackbarMessageQueue();

        public static void Show(string message)
        {
            MessageQueue.Enqueue(message);
        }
    }
}
