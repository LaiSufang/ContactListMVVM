using ContactListMVVM.Models.ViewModels;
using Microsoft.Maui.Controls;

namespace ContactListMVVM.Views
{
    public partial class MainPage : ContentPage
    {
        private ContactListViewModel contactListViewModel;
        public MainPage()
        {
            InitializeComponent();
            contactListViewModel = new ContactListViewModel();
            BindingContext = contactListViewModel;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            var contactListPage = new ContactListsPage();
            contactListPage.BindingContext = contactListViewModel;
            Navigation.PushAsync(contactListPage);
        }
    }
}
