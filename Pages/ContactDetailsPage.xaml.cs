using DisneyContactHart.Models;

namespace DisneyContactHart.Pages;

public partial class ContactDetailsPage : ContentPage
{
	public ContactDetailsPage(ContactItem selectedContact)
	{
		InitializeComponent();
		BindingContext = selectedContact;
    }

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
    }
}