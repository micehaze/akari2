# AKARI prototype: clickable front-end

Clickable Russian prototype of the AKARI community platform for cultural and fandom meetups. Plain HTML, CSS and JavaScript, with no build step and no libraries except Google Fonts.

This is a front-end prototype only. There is no server and no database. All state lives in the page's memory and resets on reload, and the check-in codes are client-side, so they are not secure.

## Structure

```
index.html          page markup and script order
css/styles.css      all styles, including the dark theme
js/                 application code, loaded in this order:
  data.js           partners, location types, seeded events
  state.js          global state (registrations, bookmarks, filters)
  utils.js          helpers and the event card template
  router.js         hash routing, header, access guards
  catalog.js        home page lantern and catalogue (All events)
  event.js          event detail page
  cabinet.js        personal account: calendar, preview, organizer events
  auth.js           sign-in and registration forms
  create.js         event create and edit form
  lantern.js        animated lantern and poster carousel
  globals.js        logo, card clicks, logout
  organizer.js      organizer status and demo attendance switch
  saved.js          bookmarks (Закладки)
  venue.js          partner venues and online platforms
  ticket.js         ticket email preview with partner coupon
  booking.js        sign-up, cancellation, delete with confirmation
  checkin.js        check-in codes, attendance marks, my registrations
  admin.js          admin panel: location types and partners
  availability.js   back button, availability badges, 24-hour rules
  confirm.js        organizer confirmation of a finished event
  modals.js         footer modals and the initial route
design/PROTOTYPE.md    screens and visual rules
run-prototype.ps1             starts a local server on http://localhost:5080
```

Scripts are plain (non-module) files that share one global scope, so the order in `index.html` matters. `modals.js` must stay last because it starts the router.

## Run locally

Open `index.html` in a browser, or run:

```powershell
./run-prototype.ps1
```

If PowerShell blocks the script, run `powershell -ExecutionPolicy Bypass -File run-prototype.ps1`. The script needs Python 3 on the PATH.

## Demo data

- Demo check-in code: **1234**. Check-in opens with the "Демо: чек-ин открыт" switch in the personal account.
- Demo organizers: events hosted by "Вы" belong to the current user.
- All seeded events are dated 2028, so the 24-hour rules do not trigger yet.

## Status

Tested only by reading the code and checking the JavaScript syntax. It has not been run in a browser yet.
