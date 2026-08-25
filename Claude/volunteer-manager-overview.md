# Volunteer Manager — Project Overview

_Last updated: 2026-08-25_

## Summary

An engineered web site for managing volunteers for events, including potentially recurring ones. The starting point is what Joe Bottillo built for Spring Training, extended with additional features and a more robust technical foundation.

## Origin / Starting Point

- Based on Joe Bottillo's existing Spring Training volunteer sign-up solution.
- Goal is to formalize and extend that into a proper engineered application.

## Planned Tech Stack

- ASP.NET Core Razor Pages
- SQLite (database)
- Azure hosting
- Azure services to be added later for messaging/email, etc.

## Features to Add (beyond the original Spring Training version)

- Backup (data backup/export for safety)
- Excel download (export volunteer/sign-up data)
- Sign-up windows (time-boxed windows when volunteers can sign up)
- SMS and email notifications
- Role selection (volunteers choose/are assigned specific roles)

## Future Expansion Ideas

- Support additional events beyond Spring Training — starting with Thanksgiving, then other events.
- Potentially replace the council web site entirely.
- Meeting notifications.
- Membership billing.

## Open Questions

- **Users vs. Persons data model**: a prior conversation touched on this distinction (e.g., a "User" as a login/account vs. a "Person" as a volunteer/attendee who may not need a login) but the details of that discussion were not captured anywhere retrievable. Needs to be revisited and decided, then documented here.

## Notes

This doc reflects only what's in the project description plus what's been discussed in saved sessions so far. Earlier design discussions that weren't written back to the project (including the users-vs-persons conversation) are not reflected here — recap them in a future session so they can be captured.