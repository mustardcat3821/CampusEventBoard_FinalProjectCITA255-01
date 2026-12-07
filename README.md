# Campus Event Board

CITA 255 - Final Project

## About the App

Campus Event Board is a .NET MAUI application designed for college students to view campus events, create their own events, and keep track of events they plan to attend.

## Features

* View upcoming and sample campus events on the Events page.
* Select an event to see its title, host, description, location, date, and time.
* RSVP to an event or cancel an RSVP.
* View RSVP'd events on the Profile page.
* Create events with input validation for required fields and valid future dates.
* Delete user-created events from the Events page. Preadded events cannot be deleted.
* Save events and RSVP selections locally in a JSON file so they can be loaded again when the app restarts.

## How to Run

1. Open `CampusEventBoard\\\\\\\_FinalProject.slnx` in Visual Studio 2026.
2. Make sure the .NET 10 SDK and .NET MAUI development workload are installed.
3. Select Windows Machine or a configured Android emulator as the run target.
4. Press F5 or click the green Run button.

## App Pages

* **Events:** Displays the list of campus events and allows the user to delete events they created.
* **Event Info:** Displays information about the selected event and allows the user to RSVP or cancel an RSVP.
* **Profile:** Displays the events the user has RSVP'd to and allows the user to cancel a selected RSVP.
* **Create Event:** Allows the user to enter and save a new event.

## Reusable Control

The Events and Profile pages use an `EventCard` ContentView to display event information without repeating the same XAML layout.

## Data Storage

The app uses a `CampusEvents` data class and `ObservableCollection` to store events. Event information and RSVP status are saved to `quests.json` in the application's local data directory using `System.Text.Json`. Saved RSVP selections are reconstructed when the app loads.

The app does not require an account or an internet connection for its event features. Events and RSVPs are stored locally and are not shared with other users.

## Playtest Bug

I did not have a classmate available to playtest my application, so I tested it myself. One issue I encountered was after implementing the ability to delete user-created events. Events I had previously created for testing could not be deleted because they were saved before the IsUserCreated Boolean was added. This caused the application to treat them as preadded events. I resolved this issue by resetting the JSON save file and testing the deletion functionality with newly created events.

### AI Disclosure

I used AI to help display event data across the Dashboard and Profile pages and keep the information consistent between them. This involved changes to `App.xaml.cs`, `DashboardPage.xaml.cs`, and `ProfilePage.xaml.cs` to manage shared collections and RSVP status. I also used AI to help implement the reusable `EventCard` ContentView and connect it to the collections on both pages, reducing repeated XAML code.

