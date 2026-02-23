using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module6_Contact_Lists;
public partial class Details : ContentPage
{
    public Details(Contact person)
    {
        InitializeComponent();
        ContactPhoto.Source = person.Photo;
        ContactName.Text = person.Name;
        ContactPhoneNumber.Text = person.PhoneNumber;
        ContactGmail.Text = person.Email;
        ContactDescription.Text = person.Description;
    }
}
