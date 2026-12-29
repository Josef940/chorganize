# Chorganize

`chorganize-description.md` describes what the app does. `next-steps.md` lists what is left to build. The git history shows what has been built.

## Keep these files updated
- When we make a decision that a new session needs to know, add it to `CLAUDE.md` in the same branch, without waiting for me to ask. Tell me what you added.
- Correct or remove rules that are no longer true. Keep the rules short, and don't repeat what the code already shows.
- Update `chorganize-description.md` when we change what the app should do.
- Read `next-steps.md` before suggesting what to do next. Add new steps when we agree on them.
- When a step is done, remove it from `next-steps.md` in the same branch, without waiting for me to ask.

## Structure
- `web/` is the frontend: a separate React application, made with Vite.
- `bff/` is the backend for frontend: a separate .NET application between `web/` and `api/`.
- `api/` is the backend: a .NET API that only returns JSON. It never creates HTML.
- They only communicate over HTTP. `web/` only calls `bff/`, and `bff/` forwards the calls to `api/`.
- The BFF handles login with Keycloak (OIDC) and keeps the tokens on the server. The browser only gets a secure, HttpOnly session cookie, never a token.
- Users can only log in with Google, through Keycloak. There are no passwords in the app.
- The browser sends the `X-Csrf` header with every call to `/api`, and the BFF rejects calls without it.
- The BFF keeps sessions and the keys that encrypt its cookie in Redis, never in memory, so it can run on several nodes.
- Follow RFC 10017 (OAuth 2.0 for Browser-Based Applications) for login, sessions and the BFF: https://www.rfc-editor.org/rfc/rfc10017
- The BFF contains no business rules. The API validates the access token itself on every call, and checks that users only reach their own data.

## Setup on a new computer
The passwords are not in git, so set them up once per computer. If the API says that the connection string `ChorganizeDatabase` is missing, step 3 has not been done.
1. If `.env` doesn't exist, copy `.env.example` to `.env` and set a random value for each password. Never overwrite an existing `.env`. The user fills in the Google ID and secret themselves, from their OAuth client in Google Cloud Console. Its redirect URI is `http://localhost:8180/realms/chorganize/broker/google/endpoint`.
2. Start the database, Keycloak and Redis from the repository folder: `docker compose up -d --wait`
3. Save the connection string in user secrets from the `api/` folder, with the password from `.env`:
   `dotnet user-secrets set "ConnectionStrings:ChorganizeDatabase" "Host=localhost;Port=5433;Database=chorganize;Username=chorganize;Password=<password from .env>"`
4. Save the BFF's Keycloak secret in user secrets from the `bff/` folder, with the value of `KEYCLOAK_BFF_CLIENT_SECRET` from `.env`:
   `dotnet user-secrets set "Keycloak:ClientSecret" "<KEYCLOAK_BFF_CLIENT_SECRET from .env>"`
5. Make the browser trust the local HTTPS certificate: `dotnet dev-certs https --trust`
6. Install the project's tools and create the tables, from the `api/` folder: `dotnet tool restore`, then `dotnet ef database update`
7. Install the web app's packages from the `web/` folder: `npm install`

The database password and the BFF secret must be the same in `.env` and in user secrets. Don't show passwords or secrets in the chat.

Never recreate Keycloak's data (the `keycloak-data` volume) without asking. Users would get new IDs and lose their chores.

## Run the app
Start each part in its own terminal, after `docker compose up -d --wait`, and open https://localhost:7100.
- `api/`: `dotnet run`. The API's Scalar page is http://localhost:5048/scalar
- `bff/`: `dotnet run`. The BFF's Scalar page is https://localhost:7100/scalar, and its calls use your login.
- `web/`: `npm run dev`. Always open the app through the BFF, not through Vite's own address.

## How we work
- Do one small step at a time, then stop so I can look at it.
- Show me a short design before building something new, and wait for my approval. For user interface changes, offer a visual preview first.
- Use a new branch for each step. Ask before committing. I push and merge the pull requests in GitHub myself.
- Keep answers short, and leave out details I haven't asked about.
- Don't add anything I haven't asked for. Suggest it instead.
- Write complete code, with no exercises for me.
- Ask before installing or changing anything outside this project.

## Code in general
- Prefer simple, readable code over clever code.
- Prefer plain, step-by-step code over compact syntax. Use a normal `if` instead of `?? throw`.
- Never use primary constructors in C#, not even for records. Write a regular constructor for classes, and `required` properties with `init` for records.
- Take naming seriously. Every name should make sense for this project and say what the thing is or does, using the words from the app, such as chore, todo and reminder. This applies to everything: files, classes, methods, variables, endpoints and database tables.
- Don't name a class after a product when it isn't tied to it: `SessionStore`, not `RedisSessionStore`.
- Use clear names, so the code needs few comments. Comments explain why, not what.
- Keep methods and components small, with one clear job.
- Don't add abstractions "for later". Wait until something needs them.
- Follow the patterns already in the project.
- Never put passwords or keys in the code or in committed files.

## Backend
- .NET 10 with controllers. Never use minimal APIs.
- Keep Microsoft and EF Core packages on version 10.x.
- Use the built-in OpenAPI support with Scalar for API documentation in both the API and the BFF, only in development. Describe every endpoint and its responses. Never use Swashbuckle or Swagger UI.
- Use controller → service → database, without repositories.
- Controllers only handle HTTP: they call one service method and return the result.
- Services contain the business rules, use the DbContext directly, and build the DTOs.
- Never return database entities from the API. Use records as DTOs.
- Return the DTO directly on success, without a wrapper. Use the status code to show the result: 200, 201 for created, 204 for no content.
- Use async all the way for database and network calls, and pass on the CancellationToken.
- Fetch only the data that's needed, and limit the length of lists.
- Change the database only through EF Core migrations.
- Fix nullable warnings properly. Don't silence them with `!`.

### Data
- Our own IDs are GUIDs, created as version 7 by the database package. `UserId` is a string, because it comes from Keycloak and may not be a GUID.
- Use `DateOnly` for dates without a time, such as when a chore was completed. The browser sends the user's own date.
- Every query is filtered by `UserId`. Return 404 for something that belongs to someone else, as if it doesn't exist.
- Keep every completion as history, with at most one per chore per day. Calculate the due date from the latest one instead of saving it.
- Enums used by entities go in `Database/EntityEnums/`, and are saved as text.

### Saving
- Services save their own changes: call `SaveChangesAsync` once, at the end of the public method. Controllers never save.
- To combine two operations, move the shared work into methods that don't save, and let one public method save everything together.

### Errors
- Validate all input with attributes on the request, and let `[ApiController]` return the 400 response.
- For expected errors, throw `HttpException` with an `HttpStatusCode` and a message. Don't create an exception class per error.
- One central handler (`IExceptionHandler`) turns exceptions into ProblemDetails. Don't use try/catch in controllers.
- Unexpected errors are logged and return a general 500 message, without internal details.

## Frontend
- React with Vite and strict TypeScript. No `any`.
- Use function components, and organize files by feature.
- Use TanStack Query to load and change API data. Don't load data with `useEffect` and `useState`.
- Calculate values while rendering instead of storing them in extra state.
- Handle loading, error and empty states wherever data is shown.
- Use MUI components for the user interface. Change colors and spacing in the theme, and only write custom CSS when MUI can't do it.
- All text shown to users goes in `web/src/translations/`, in both English and Danish. Never write it directly in a component.
- Use real buttons, links and labels, and make everything work with a keyboard.
- Make every page work on a phone.

## Tests
- Test behavior, not implementation details.
- Every business rule gets a test. Every bug fix gets a test that would have caught it.
- Backend: test the API against a real PostgreSQL database, not an in-memory one.
- Frontend: find elements the way a user would, by label or role.

## Before saying something is done
- Run the tests, linter and build, and tell me the result.
