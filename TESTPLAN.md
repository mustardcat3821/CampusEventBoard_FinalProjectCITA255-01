# Campus Event Board – Test Plan



#### Test 1: Input Validation

\-  **Test Steps:**  Enter incorrect symbols, invalid characters, and past dates on the Create Event page.

\-  **Expected Result:**  The application prevents invalid input and displays a popup explaining what needs to be corrected.

\-  **Actual Result:**  The application correctly displayed popups for invalid inputs. One thing I noticed was that entering a date without a time defaults the time to 12:00 AM.

\-  **Status:**  Pass



#### Test 2: Event Creation

\-  **Test Steps:**  Create an event with valid information and check the Dashboard.

\-  **Expected Result:**  The newly created event appears on the Dashboard with the correct information.

\-  **Actual Result:**  The event appeared correctly, and none of the entered information was incorrect.

\-  **Status:**  Pass



##### Test 3: RSVP Functionality

\-  **Test Steps:**  RSVP to both user-created and preadded events. Check the Profile page and attempt to cancel an RSVP from both the Event Info and Profile pages.

\-  **Expected Result:**  RSVP information remains consistent between pages, and the user can cancel an RSVP from either page.

\-  **Actual Result:**  RSVP functionality worked correctly between the pages for both created and preadded events. I was able to cancel RSVPs from either page.

\-  **Status:**  Pass

#### 

#### Test 4: Event Deletion

\-  **Test Steps:** Attempt to delete a preadded event and then delete a user-created event.

\-  **Expected Result:** The delete button is disabled for preadded events and enabled for user-created events. Deleted events are removed from the application.

\-  **Actual Result:** The delete button remained disabled for preadded events and displayed its enabled color for user-created events. Deleting a user-created event removed it from the Dashboard, Profile, and Event Info pages.

\- **Status:** Pass



#### Test 5: Data Persistence

\-  **Test Steps:**  Create an event, completely close the application, and reopen it.

\-  **Expected Result:**  The created event remains available and can still be deleted by the user.

\-  **Actual Result:**  The event remained on the Dashboard after restarting the application, and I was still able to delete it.

\-  **Status:**  Pass

