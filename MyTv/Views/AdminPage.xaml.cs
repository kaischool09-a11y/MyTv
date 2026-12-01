
using MyTv.ViewModels;

namespace MyTv.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage() : this(new AdminViewModel())
    {
    }

    public AdminPage(AdminViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
