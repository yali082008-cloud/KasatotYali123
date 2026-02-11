using SingInWorkout.Helper;
using SingInWorkout.Service;
using SingInWorkout.ViewModels;
using static System.Net.Mime.MediaTypeNames;

namespace SingInWorkout.Views;

public partial class SignInPage : ContentPage
{
    
    public SignInPage(SignInViewModel vm)
	{
		InitializeComponent();
        vm.Navigation = this.Navigation;
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SignInViewModel vm)
        {
            vm.OnAppearing();
        }
    }

}