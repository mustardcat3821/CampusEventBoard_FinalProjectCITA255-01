using System.Collections.ObjectModel;
using System.Text.Json;

namespace CampusEventBoard_FinalProject;

public partial class App : Application
{
    public static ObservableCollection<CampusEvents> AllEvents { get; } = new ObservableCollection<CampusEvents>();
    public static ObservableCollection<CampusEvents> SavedEvents { get; } = new ObservableCollection<CampusEvents>();
    public static CampusEvents? SelectedEvent { get; set; }

    static string path = Path.Combine(FileSystem.AppDataDirectory, "quests.json");

    public App()
    {
        InitializeComponent();
        LoadEvents();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    public static void SaveEvents()
    {
        string json = JsonSerializer.Serialize(AllEvents);
        File.WriteAllText(path, json);
    }

    void LoadEvents()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            List<CampusEvents>? saved = JsonSerializer.Deserialize<List<CampusEvents>>(json);

            if (saved != null)
            {
                foreach (CampusEvents events in saved)
                {
                    if (string.IsNullOrWhiteSpace(events.EventTitle)) continue;

                    AllEvents.Add(events);

                    if (events.IsRSVPed)
                    {
                        SavedEvents.Add(events);
                    }
                }
            }
        }

        if (!HasEvent("Dorm Hall Game Night"))
        {
            AllEvents.Add(new CampusEvents
            {
                EventTitle = "Dorm Hall Game Night",
                EventHost = "Student Activities",
                EventDescription = "Board games, snacks, and a chance to meet other students.",
                EventLocation = "Gregory Hall",
                EventDate = DateTime.Today.AddDays(7).AddHours(19)
            });
        }

        if (!HasEvent("Campus Movie Night"))
        {
            AllEvents.Add(new CampusEvents
            {
                EventTitle = "Campus Movie Night",
                EventHost = "Campus Events Club",
                EventDescription = "Come watch a movie with friends. Popcorn will be available!",
                EventLocation = "Student Center",
                EventDate = DateTime.Today.AddDays(10).AddHours(18)
            });
        }

        if (!HasEvent("Library Study Meetup"))
        {
            AllEvents.Add(new CampusEvents
            {
                EventTitle = "Library Study Meetup",
                EventHost = "Study Group",
                EventDescription = "Study together and get ready for your next exams.",
                EventLocation = "Campus Library",
                EventDate = DateTime.Today.AddDays(14).AddHours(16)
            });
        }

        SaveEvents();
    }

    bool HasEvent(string title)
    {
        foreach (CampusEvents events in AllEvents)
        {
            if (events.EventTitle == title) return true;
        }

        return false;
    }
}