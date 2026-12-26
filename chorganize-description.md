# Chorganize

I want to build a simple web app for home chores and todos. It should get
things out of my head: I shouldn't have to remember what needs doing or when.

## What it does

**Recurring chores**
- I add a chore with a name and an interval, e.g. "Clean bedsheets", every 3 weeks.
- I can enter when it was last done. If I leave that empty, it's due now.
- The list shows what's due first, e.g. "5 days overdue" or "Due in 9 days".
- A "Done" button restarts the timer from today, not from the old due date.
- I can undo "Done", and edit or delete a chore.
- The app keeps a history of when each chore was done.

**Todos**
- One-time tasks with a title, an optional due date and a checkbox.

**Reminders**
- The app reminds me about what's due, even when I don't have it open.
- How is not decided yet.

**Users**
- Users log in, and everything is personal. Nothing is shared.
- It should work well on a phone too.

## Technology

- Frontend: newest React with Vite, TypeScript and MUI
- Backend: .NET 10 with controllers
- Database: PostgreSQL in Docker Desktop
- The frontend and backend are separate applications.

## Why I'm building it

I also want to learn how bigger companies build software, by reading and
understanding the code. Start simple. Later, I'd like to add login with
Keycloak (OIDC) and a separate BFF, as their own steps.

## First message

Follow the rules in CLAUDE.md. Start by suggesting a list of small steps.
Don't write any code yet.
