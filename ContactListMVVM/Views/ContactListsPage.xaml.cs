using ContactListMVVM.Models.ViewModels;
using ContactListMVVM.Models;

namespace ContactListMVVM.Views;

public partial class ContactListsPage : ContentPage
{
	public ContactListsPage()
	{
		InitializeComponent();

	}

    private void ContactLv_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        
		var contact = e.Item as Models.Contact;
       
		var contactViewModel = new ContactDetailViewModel { Contact = contact }; // Create ViewModel and set the Contact property as the selected contact

        var contactDetailPage = new ContactDetailsPage();
        contactDetailPage.BindingContext = contactViewModel;
		Navigation.PushAsync(contactDetailPage);
    }
}