namespace CampusEventBoard_FinalProject;

public partial class EventInfoPage : ContentPage
{
    public EventInfoPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        CampusEvents? events = App.SelectedEvent;

        if (events == null)
        {
            EventTitleLabel.Text = "Select an event from the dashboard.";
            HostLabel.Text = "";
            DescriptionLabel.Text = "";
            LocationLabel.Text = "";
            DateLabel.Text = "";
            RSVPButton.IsVisible = false;
            return;
        }

        EventTitleLabel.Text = events.EventTitle;
        HostLabel.Text = "Hosted by: " + events.EventHost;
        DescriptionLabel.Text = events.EventDescription;
        LocationLabel.Text = "Location: " + events.EventLocation;
        DateLabel.Text = "Date: " + events.EventDate.ToString("MMM d, yyyy h:mm tt");
        RSVPButton.IsVisible = true;
        RSVPButton.Text = events.IsRSVPed ? "Cancel RSVP" : "RSVP";
    }

    private void OnRSVPClicked(object sender, EventArgs e)
    {
        CampusEvents? events = App.SelectedEvent;

        if (events == null) return;

        if (events.IsRSVPed)
        {
            events.IsRSVPed = false;
            App.SavedEvents.Remove(events);
        }
        else
        {
            events.IsRSVPed = true;
            App.SavedEvents.Add(events);
        }

        App.SaveEvents();
        RSVPButton.Text = events.IsRSVPed ? "Cancel RSVP" : "RSVP";
    }
}