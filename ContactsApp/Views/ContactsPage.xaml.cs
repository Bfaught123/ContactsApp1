using ContactsApp.Models;
using System.Collections.ObjectModel;
using ContactModel = ContactsApp.Models.Contact;

namespace ContactsApp.Views
{
    public partial class ContactsPage : ContentPage
    {
        public ObservableCollection<ContactGroup> ContactGroups { get; } = new();

        public ContactsPage()
        {
            InitializeComponent();
            BindingContext = this;
            LoadContacts();
        }

        private void LoadContacts()
        {
            var contacts = new List<ContactModel>
            {
                new ContactModel
                {
                    Name = "Alice Brown",
                    Email = "alice@example.com",
                    Phone = "555-111-1111",
                    Description = "Alice likes hiking and taking photos.",
                    Photo = "avatar1.png"
                },
                new ContactModel
                {
                    Name = "Aaron Smith",
                    Email = "aaron@example.com",
                    Phone = "555-111-2222",
                    Description = "Aaron is a software developer.",
                    Photo = "avatar2.png"
                },
                new ContactModel
                {
                    Name = "Abby Clark",
                    Email = "abby@example.com",
                    Phone = "555-111-3333",
                    Description = "Abby works in marketing.",
                    Photo = "avatar3.png"
                },

                new ContactModel
                {
                    Name = "Ben Johnson",
                    Email = "ben@example.com",
                    Phone = "555-222-1111",
                    Description = "Ben loves playing guitar.",
                    Photo = "avatar1.png"
                },
                new ContactModel
                {
                    Name = "Bella Davis",
                    Email = "bella@example.com",
                    Phone = "555-222-2222",
                    Description = "Bella is a nurse.",
                    Photo = "avatar2.png"
                },
                new ContactModel
                {
                    Name = "Brandon Lee",
                    Email = "brandon@example.com",
                    Phone = "555-222-3333",
                    Description = "Brandon enjoys gaming.",
                    Photo = "avatar3.png"
                },

                new ContactModel
                {
                    Name = "Charlie Kim",
                    Email = "charlie@example.com",
                    Phone = "555-333-1111",
                    Description = "Charlie teaches math.",
                    Photo = "avatar1.png"
                },
                new ContactModel
                {
                    Name = "Chloe Wilson",
                    Email = "chloe@example.com",
                    Phone = "555-333-2222",
                    Description = "Chloe likes baking.",
                    Photo = "avatar2.png"
                },
                new ContactModel
                {
                    Name = "Carlos Martinez",
                    Email = "carlos@example.com",
                    Phone = "555-333-3333",
                    Description = "Carlos is a mechanic.",
                    Photo = "avatar3.png"
                },

                new ContactModel
                {
                    Name = "David Harris",
                    Email = "david@example.com",
                    Phone = "555-444-1111",
                    Description = "David enjoys running marathons.",
                    Photo = "avatar1.png"
                },
                new ContactModel
                {
                    Name = "Diana Moore",
                    Email = "diana@example.com",
                    Phone = "555-444-2222",
                    Description = "Diana is a graphic designer.",
                    Photo = "avatar2.png"
                },
                new ContactModel
                {
                    Name = "Derek Young",
                    Email = "derek@example.com",
                    Phone = "555-444-3333",
                    Description = "Derek is an electrician.",
                    Photo = "avatar3.png"
                },

                new ContactModel
                {
                    Name = "Ethan Scott",
                    Email = "ethan@example.com",
                    Phone = "555-555-1111",
                    Description = "Ethan loves photography.",
                    Photo = "avatar1.png"
                },
                new ContactModel
                {
                    Name = "Emma Turner",
                    Email = "emma@example.com",
                    Phone = "555-555-2222",
                    Description = "Emma is a college student.",
                    Photo = "avatar2.png"
                },
                new ContactModel
                {
                    Name = "Elena Perez",
                    Email = "elena@example.com",
                    Phone = "555-555-3333",
                    Description = "Elena enjoys reading.",
                    Photo = "avatar3.png"
                }
            };

            var grouped = contacts
                .GroupBy(c => c.Name[0])
                .OrderBy(g => g.Key);

            ContactGroups.Clear();
            foreach (var group in grouped)
            {
                ContactGroups.Add(new ContactGroup(group.Key.ToString(), group));
            }
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var collectionView = (CollectionView)sender;
            var selectedContact = e.CurrentSelection.FirstOrDefault() as ContactModel;

            if (selectedContact == null)
                return;

            collectionView.SelectedItem = null;

            await Shell.Current.GoToAsync(nameof(ContactDetailsPage), new Dictionary<string, object>
            {
                { "Contact", selectedContact }
            });
        }
    }
}