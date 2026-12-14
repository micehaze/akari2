# AKARI OS: design direction

**Idea.** The site is a dark fictional operating system from an alternate 2001, where every community is a folder, every event is a ticket or a poster stuck to the screen, and the system talks to you in slightly deadpan dialogs. Name: *akari* (灯) means a lamp, which ties to the lantern pole on entry.

## What each reference contributed

| Reference | Taken | Left behind |
| --- | --- | --- |
| Poster grid (`1.jpg`) | Grainy gradients, eyes, arches, op-art orbs, checkerboards: the vocabulary of the generated poster art | The specific posters and their names; all art here is drawn by `tools/gen_assets.py` |
| DreamWorld OS | Windows as the main container, heart progress bars, the taskbar, a calendar widget, dialogs with a dry voice | Pastel mint and pink as a base, since the brief asks for a dark background |
| Cyberalien carrd | Glossy capsule buttons, chrome window bars, three gem buttons, "currently viewing" strip | The light periwinkle page |
| Collage | Ticket stubs, tape, media-player and pop-up motifs, risograph grain | Licensed characters and festival branding |
| Fruits magazine | Acid-yellow stickers, starbursts, vertical Japanese captions, tabloid title blocks on culture covers | The full sticker-bomb density, which would hurt reading on content pages |

## Component metaphors

| Product object | Interface object |
| --- | --- |
| Community | Folder with a coloured tab |
| Event (list) | Perforated ticket stub |
| Event (catalog, hero) | Poster, taped up |
| Post | Lined note |
| Culture article | Magazine cover |
| Daily fact | Incoming system message |
| Profile | User properties window |
| Forms | Setup wizard |
| Errors | System dialogs |

## Rules that keep it coherent

- Chrome is reserved for structure (bars, taskbar). Saturated colour belongs to content, and a category keeps one colour everywhere.
- Long text sits on plain dark panels in Golos Text. Noise and stickers stay at the edges.
- One orchestrated moment: the lantern. Everything else moves only in response to the user or once on scroll.
- Unbounded and Golos Text both have Cyrillic, which rules out Orbitron-style faces for a Russian interface.

## Lantern intro

CSS 3D scene with a canvas spark layer and no library. Posters are the real event links, so after landing they stay clickable, and with no JavaScript or with reduced motion the visitor gets the finished collage directly. It plays once per session; "Закрутить ещё раз" replays it and `?intro` forces it.

## Figma file

https://www.figma.com/design/9fOwftG2CxjY6kKkLl0pdS

The Starter plan allows 3 pages per file, so the five briefed pages are arranged as:

| Page | Contains |
| --- | --- |
| 01 — Design System | Variables, text, paint and effect styles, components with variants, vector art library |
| 02 — Low Fidelity Wireframes | 11 desktop and 4 mobile wireframes |
| 03–05 — High Fidelity + Prototype | Sections: 03 Desktop, 04 Mobile, 05 Prototype (overlays, registered state, lantern keyframes) |

Prototype flows: (1) lantern → Home → Community → Event → Registration, (2) Home → Calendar → Event, (3) Login → Organizer Dashboard → Create Event, (4) Mobile.

The lantern is a three-keyframe Smart Animate approximation. Figma cannot reproduce its physics or sparks; `wwwroot/js/lantern.js` is the reference for that motion.

The Figma art is drawn by a port of `tools/gen_assets.py`, so it has the same style and motifs but is not pixel-identical to the site's images.
