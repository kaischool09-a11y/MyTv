
using System.Windows.Input;
using MyTv.Models;

namespace MyTv.ViewModels
{
    public class HomeViewModel
    {
        public string WelcomeMessage { get; set; }

        public ICommand LogoutCommand { get; set; }

        public HomeViewModel()
        {
            WelcomeMessage = "Welcome, " +
                AppSession.CurrentUser.Username + "!!";

            LogoutCommand = new Command(async () =>
            {
                AppSession.CurrentUser = null;

                await Shell.Current.GoToAsync("//WelcomePage");
            });
        }
    }
}
