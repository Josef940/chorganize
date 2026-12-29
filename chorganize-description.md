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
- The app keeps a history of when each chore was done, at most once per day.
- I can have up to 200 chores, and the list shows 12 on each page.

**Todos**
- One-time tasks with a title, an optional due date and a checkbox.

**Reminders**
- The app reminds me about what's due, even when I don't have it open.
- How is not decided yet.

**Users**
- Users log in with Google, and everything is personal. Nothing is shared.

**Look and language**
- It should look modern, and work well on a phone too.
- I can switch between light and dark mode, and between English and Danish.

## Technology

- Frontend: newest React with Vite, TypeScript and MUI
- Backend: .NET 10 with controllers
- Database: PostgreSQL in Docker Desktop
- Login: Keycloak (OIDC), with a separate BFF that keeps its sessions in Redis
- The frontend, BFF and backend are separate applications.

## Why I'm building it

I also want to learn how bigger companies build software, by reading and
understanding the code. Start simple, and add one thing at a time.
