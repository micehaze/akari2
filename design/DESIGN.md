# AKARI prototype: screens and visual rules

## Screens

| Screen | Route | What it shows |
| --- | --- | --- |
| Home | `#index` | Animated lantern, four event posters that fly to the side slots, "Случайная карточка", partner news carousel |
| All events | `#communities` | Three-column grid with region pills; filters for date, availability, budget and location type |
| Event | `#event` | Poster, details, partner link, sign-up button with status, similar events, back button |
| Sign-in / registration | `#login`, `#register` | Email, password, and nickname for registration |
| Personal account | `#cabinet` | Month calendar, "Ближайшая запись" preview, organizer events, check-in, my registrations |
| Bookmarks | `#saved` | Saved events with sign-up buttons |
| Create / edit event | `#create` | Form unlocked after 3 attended events |
| Admin panel | `#admin` | Location types and partner venues, shown only in demo admin mode |

## Visual rules

- Amber (`#FFB000`) is the only accent colour, on a light paper background.
- Dark theme overrides all tokens in the last block of `css/styles.css`.
- Typography: Unbounded for headings, Inter for text (Google Fonts).
- Cards: 14px radius, 1px border, poster on top. Status badges: lime for open, pink for closed.
- Breakpoints: 860px (single column) and 560px (single-column catalogue grid).
