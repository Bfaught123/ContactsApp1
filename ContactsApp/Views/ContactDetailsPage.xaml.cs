using ContactsApp.Models;
using System.Xml;
using ContactModel = ContactsApp.Models.Contact;

namespace ContactsApp.Views
{
    [QueryProperty(nameof(Contact), "Contact")]
    public partial class ContactDetailsPage : ContentPage
    {
        private ContactModel _contact;

        public ContactModel Contact
        {
            get => _contact;
            set
            {
                _contact = value;
                SetContactDetails();
            }
        }

        public ContactDetailsPage()
        {
            InitializeComponent();
        }

        private void SetContactDetails()
        {
            if (_contact == null)
                return;

            PhotoImage.Source = _contact.Photo;
            NameLabel.Text = _contact.Name;
            EmailLabel.Text = $"Email: {_contact.Email}";
            PhoneLabel.Text = $"Phone: {_contact.Phone}";
            DescriptionLabel.Text = _contact.Description;
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}