using DisneyContactHart.Data;
using DisneyContactHart.Models;

namespace DisneyContactHart.Pages;

public partial class ContactsPage : ContentPage
{
    public List<ContactGroup> GroupedContacts { get; set; }

    public ContactsPage()
    {
        InitializeComponent();

        var contacts = ContactsData.AllContacts;

        GroupedContacts = contacts
            .OrderBy(c => c.Name)
            .GroupBy(c => c.FirstLetter)
            .Select(g => new ContactGroup(g.Key, g))
            .ToList();

        ContactsCollection.ItemsSource = GroupedContacts;
    }

    private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
    {
        var contact = e.CurrentSelection.FirstOrDefault() as ContactItem;
        if (contact == null) return;

        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new ContactDetailsPage(contact));
    }
}
