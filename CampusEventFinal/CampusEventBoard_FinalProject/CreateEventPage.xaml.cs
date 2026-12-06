namespace CampusEventBoard_FinalProject;

public partial class CreateEventPage : ContentPage
{
    public CreateEventPage()
    {
        InitializeComponent();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter an event title.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(HostEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter an event host.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(DescriptionEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter an event description.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(LocationEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter an event location.", "OK");
            return;
        }

        if (!DateTime.TryParse(DateEntry.Text, out DateTime eventDate))
        {
            await DisplayAlertAsync("Error", "Please enter a valid date and time.", "OK");
            return;
        }

        if (eventDate < DateTime.Now)
        {
            await DisplayAlertAsync("Error", "The event date cannot be in the past.", "OK");
            return;
        }

        CampusEvents events = new CampusEvents
        {
            EventTitle = TitleEntry.Text.Trim(),
            EventHost = HostEntry.Text.Trim(),
            EventDescription = DescriptionEntry.Text.Trim(),
            EventLocation = LocationEntry.Text.Trim(),
            EventDate = eventDate,
            IsUserCreated = true
        };

        App.AllEvents.Add(events);
        App.SaveEvents();

        TitleEntry.Text = "";
        HostEntry.Text = "";
        DescriptionEntry.Text = "";
        LocationEntry.Text = "";
        DateEntry.Text = "";

        await Shell.Current.GoToAsync("//Dashboard");
    }
}