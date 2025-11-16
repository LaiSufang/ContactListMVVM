using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ContactListMVVM.Models.ViewModels
{
    // partial class ContactDetailViewModel inherits from ObservableObject, enabling property change notifications. 
    partial class ContactDetailViewModel : ObservableObject
    {
        // the ObservableProperty attribute automatically implements the INotifyPropertyChanged interface for the decorated fields.
        
        [ObservableProperty]
        private Contact contact;

    }
}
