# Volunteer Management — Managed Profiles, Claiming, and Delegated Signup

## Core idea

Separate *who can log in* (User) from *who can volunteer* (Person).

- *User* — an account with login credentials.
- *Person* — a volunteer profile (name, contact info, event history). Every Person has:
  - managed_by_user_id — the User currently responsible for them.
  - linked_user_id — optional; set once the Person claims their own login.
- Every User gets a Person record automatically at signup, with managed_by_user_id = themselves.

This lets one User manage several Person records (spouse, kids, friend) without those people needing accounts — and any Person can later "graduate" to having their own account.

## Claiming flow

1. At signup, search existing unlinked Person records by name + email/phone (fuzzy match; show a few candidates, don't auto-match).
2. User picks "this is me" and submits a *ClaimRequest* (requester_user_id, target_person_id).
3. Verification — pick one path:
   - Email/phone on file matches → auto-approve.
   - No match → notify the current managed_by_user_id to approve/deny.
   - Optional: admin review queue as a fallback.
4. On approval: set Person.linked_user_id = requester, managed_by_user_id = requester. Event history stays attached to the Person record — no data duplication, since the Person row just changes ownership.

## Delegated signup permission

A simple grant table: *AccountPermission* (grantor_user_id, grantee_user_id, scope).

- Scope starts as a single flag: can_signup_events. Resist adding more granularity until a real second use case appears.
- Grantor invites another User by email; grantee accepts.
- When signing up for an event, the grantee can pick from: themselves, their own managed Persons, or any Person owned by a User who's granted them permission.

## Simplifications worth making up front

- Don't let a claim silently overwrite data — always route through approval, even if it feels slow at first.
- Don't build a generic "merge any two records" tool — you only need Person → User linking, not arbitrary account merging.
- Keep permission scope to one flag (event signup) rather than a full role/permission system until a second use case actually shows up.

## Open questions for next pass

- Table schemas (columns, keys, indexes).
- Claim-approval UI flow (notification design, expiry on pending requests).