# Next steps

What is left to build, in this order. Each step gets its own branch.

## Now
1. **Edit and delete chores.** Suggested, but the design isn't approved yet: a menu on each chore. "Edit" opens the
   same form as "Add chore", already filled in. "Delete" asks for confirmation, because the history is deleted too.
2. **Todos**
3. **Reminders.** How is not decided yet.

## Later
- **Automatic check on GitHub** that builds and tests every pull request. I want this, but I have no experience with
  it, so explain it step by step before building it.

## Before the app goes online
- Add security headers, such as a Content Security Policy.
- Give Redis a password and encryption. It holds login tokens and the keys that encrypt the cookie.
- Run Keycloak in production mode instead of development mode.
- Limit `AllowedHosts`, and make the apps work behind a proxy that handles HTTPS.
- Decide how the web app is served without Vite's development server.
- Limit the number of completions per chore, and how often someone can call the API.
- Show a message instead of an error page when Keycloak is down and someone tries to log in.
- Decide whether everyone with a Google account may create a user.
