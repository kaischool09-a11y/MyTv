
using MyTv.ViewModels;

namespace MyTv.Views;

public partial class WatchlistPage : ContentPage
{
    public WatchlistPage() : this(new WatchlistViewModel())
    {
    }

    public WatchlistPage(WatchlistViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
