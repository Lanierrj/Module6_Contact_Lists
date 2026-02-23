namespace Module6_Contact_Lists
{
    public partial class MainPage : ContentPage
    {
        public List<Contact> ContactList = new List<Contact>()
        {
            new Contact(){Name="Choso", Photo="pic3.png", PhoneNumber="055-123-4567", Email="@gmail.com", Description="My brother"},
            new Contact(){Name="Fushiguro Megumi", Photo="pic3.png", PhoneNumber="055-123-4567", Email="@gmail.com", Description="Fellow first year student and good friend"},
            new Contact(){Name="Gojo Satoru", Photo="pic1.png", PhoneNumber="055-123-4567", Email="@gmail.com", Description="Teacher and Mentor, a lot of people call him the strongest sorcerer alive"},
            new Contact(){Name="Hakari Kenji", Photo="pic3.png", PhoneNumber="055-111-2131", Email="@gmail.com", Description="Ex-Student from my school, he's really strong and pretty excentric"},
            new Contact(){Name="Hoshi Kirara", Photo="pic4.png", PhoneNumber="055-123-4567", Email="@gmail.com", Description="Ex-Student from my school, she has a unique style"},
            new Contact(){Name="Ieiri Shoko", Photo="pic2.png", PhoneNumber="055-891-0111", Email="@gmail.com", Description="The school nurse, she should probably stop smoking but I guess she can just heal her lungs?"},
            new Contact(){Name="Ieiri Utahime", Photo="pic2.png", PhoneNumber="055-910-1112", Email="@gmail.com", Description="Teacher at the Kyoto branch, she's kind of scary"},
            new Contact(){Name="Inumaki Koge", Photo="pic1.png", PhoneNumber="055-567-8910", Email="@gmail.com", Description="An upperclassman, uses Cursed Speech and has to talk in sushi ingredients"},
            new Contact(){Name="Kugisaki Nobara", Photo="pic4.png", PhoneNumber="055-234-5678", Email="@gmail.com", Description="Fellow first year student and good friend, hits me sometimes."},
            new Contact(){Name="Okkotsu Yuta", Photo="pic1.png", PhoneNumber="055-789-1011", Email="@gmail.com", Description="An upperclassman, has a ton of cursed energy but is pretty mild mannered"},
            new Contact(){Name="Panda", Photo="pic1.png", PhoneNumber="055-456-7891", Email="@gmail.com", Description="An upperclassman, I still don't really understand what he is"},
            new Contact(){Name="Todo Aoi", Photo="pic1.png", PhoneNumber="055-121-3141", Email="@gmail.com", Description="My brother?"},
            new Contact(){Name="Yaga Masamichi", Photo="pic1.png", PhoneNumber="055-678-9101", Email="@gmail.com", Description="My principal, makes weird cursed dolls"},
            new Contact(){Name="Zenin Mai", Photo="pic4.png", PhoneNumber="055-101-1121", Email="@gmail.com", Description="Student at the Kyoto branch, kind of mean"},
            new Contact(){Name="Zenin Maki", Photo="pic4.png", PhoneNumber="055-345-6789", Email="@gmail.com", Description="An upperclassman, she's really strong"}
        };
        public MainPage()
        {
            InitializeComponent();
            LvContacts.ItemsSource = ContactList;
        }

        private void LvContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedContact = e.CurrentSelection.FirstOrDefault() as Contact;
            if (selectedContact == null) return;
            Navigation.PushAsync(new Details(selectedContact));
            ((CollectionView)sender).SelectedItem = null;
        }
    }

}
