# Campus Event Board – Reflection



My app for the project was a Campus Event Board. I chose this for the final because it seemed the most approachable, and I liked the idea of using the lists and JSON saving features we had just been taught in class. I thought it would be pretty quick to make, as I already had a starting point with the sample quest project we had been given.



The application is for college students to keep track of events happening around campus and either RSVP to them or create their own events. Of course, this is simulated since there's no internet connection used to track multiple users. I wanted to create an application that worked well and allowed the user to actually do something with it rather than just stare at a bare screen.



I divided the functionality into four pages. The Dashboard displays both preadded and user-created events and allows users to delete events they created. The Event Details page provides more information about a selected event and gives users the option to RSVP or cancel their RSVP. The Create Event page allows users to enter the information for their own events. Lastly, the Profile page displays events the user has RSVP'd to and gives them another way to cancel their RSVP.



The application developed pretty smoothly throughout the semester. I was mainly transferring and adapting code from the sample project before eventually cutting down on repeated code. I also received some AI assistance with keeping data consistent between pages and implementing a reusable ContentView, which was required for the project.



The biggest challenge for me was keeping data consistent between the Dashboard and Profile pages. I had to make sure the Profile displayed the correct RSVP'd events and that deleting an event would remove it from both pages. Shared collections helped solve this problem, while the reusable ContentView allowed me to handle the formatting in one place instead of maintaining two separate layouts.



I also gained a better understanding of ObservableCollection and JSON saving. ObservableCollection works with data binding by letting the UI know whenever something is added to or removed from the collection, meaning I don't have to manually refresh the UI every time something changes. JSON allows data to persist after restarting because the information is saved locally on the user's device and retrieved when the app opens again.



I learned the importance of input validation and manually testing functionality. You don't want your app to have bugs that cause it to crash or allow a user to get stuck while using it. One problem I encountered was when I added the ability to delete user-created events. My older test events were being treated as preadded events because they were created before the IsUserCreated Boolean was added. I ended up having to go into the JSON file and remove the two test events, which fixed the problem.



If there was one improvement I would've wanted to make, it would have been giving the Profile page two tabs to separate user-created events from preadded events that the user RSVP'd to.



My understanding of app development has improved the more I worked with this project, as it helped me understand certain things better than I would have in class. Hands-on learning has always been more my forte anyway. I don't think I would have done anything differently, and I am very satisfied with what I accomplished in the amount of time I was given.

