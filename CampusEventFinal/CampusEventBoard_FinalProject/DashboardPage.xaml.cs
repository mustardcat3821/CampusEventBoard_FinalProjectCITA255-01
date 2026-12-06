using CampusEventBoard_FinalProject;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace CampusEventBoard_FinalProject;

public partial class DashboardPage : ContentPage
{
    public ObservableCollection<CampusEvents> CampusEvents { get; } = App.AllEvents;

    public DashboardPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnEventSelected(object sender, SelectionChangedEventArgs e)
    {
        CampusEvents? selected = EventView.SelectedItem as CampusEvents;

        if (selected == null) return;

        App.SelectedEvent = selected;
        EventView.SelectedItem = null;

        await Shell.Current.GoToAsync("//EventInfo");
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        CampusEvents? events = button.BindingContext as CampusEvents;

        if (events == null) return;
        if (!events.IsUserCreated) return;

        events.IsRSVPed = false;

        App.SavedEvents.Remove(events);
        App.AllEvents.Remove(events);

        if (App.SelectedEvent == events)
        {
            App.SelectedEvent = null;
        }

        App.SaveEvents();
    }
}