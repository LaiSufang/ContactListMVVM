using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactListMVVM.Models.ViewModels
{
    partial class ContactListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Contact> contacts = new();

        [ObservableProperty]
        private Contact contact = new();

        [RelayCommand]
        private void AddContact()
        {
            Contacts.Add(Contact);
            Contact = new();

            }
        
    }
}
