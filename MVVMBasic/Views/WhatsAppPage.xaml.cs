using MVVMBasic.ViewModels;

namespace MVVMBasic.Views;

public partial class WhatsAppPage : ContentPage
{
	public WhatsAppPage()
	{
		InitializeComponent();
    BindingContext = new WhatsappViewModel();
  }
}
