
using MyTv.ViewModels;

namespace MyTv.Views;

public partial class ViewingHistoryPage : ContentPage
{
    public ViewingHistoryPage() : this(new ViewingHistoryViewModel())
    {
    }

    public ViewingHistoryPage(ViewingHistoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
