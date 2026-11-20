namespace CampusEventBoard_FinalProject;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
        SavedView.ItemsSource = App.SavedEvents;
    }

    private async void OnRemoveClicked(object sender, EventArgs e)
    {
        CampusEvents? events = SavedView.SelectedItem as CampusEvents;

        if (events == null)
        {
            await DisplayAlertAsync("Error", "Please select an RSVP to remove.", "OK");
            return;
        }

        events.IsRSVPed = false;
        App.SavedEvents.Remove(events);
        SavedView.SelectedItem = null;
        App.SaveEvents();
    }
}