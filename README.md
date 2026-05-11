# URL Shortener

## Setup
- Requires .Net 10
- Clone the repo
- From the repository directory:
    - Run integration tests `dotnet test Api`
    - Start the server `dotnet run --project Api/Api`
    - Send example requests by opening the `Api/Api/api.http` file in Rider or Visual Studio

## Architectural decisions

### Separate C# class libraries for Domain & Infrastructure
- To prevent entangling of route handling, domain & database code.
- I don't like that this reduces cohesion of code that belongs together, but I think the stronger boundaries are worth it, if the project is expected to grow or evolve over time. In this case it may have been overkill for the small scope, but I wanted to demonstrate my approach anyway.

### SQLite database
- To have persistence when updating/restarting the server.
- Because using Entity Framework Core might take less time than rolling my own solution.
- I used SQLite over LiteDB because I have no experience with LiteDB and wanted to keep the database simple.

### Result Pattern
I like to use the result pattern for non-exceptional error states, because a method with return type `Result<T>` communicates possible error states more clearly to its caller. Opposed to a throw statement in the method body that the caller would have to know about.

### Integration tests over unit tests
I favor integration tests over unit tests, because:
- Passing integration tests give me more confidence that things are working.
- In this case they are not so slow that they affect the Developer Experience.
- I think they are a good fit for Web APIs where asserting specific responses for a request also makes sense to detect unintended breaking changes, which would negatively impact API consumers.
- Unit tests help with a complex domain, but this domain didn't have a lot of business rules.
- Unit tests often require boilerplate mocking.

### Locate solution in redundant API folder
- To allow for a Frontend or another Api to be added next to it, without the need to move the existing solution (making git history messy)

## Edge Cases

#### Non-existent slug
Calling `GET /{slug}`, `GET /api/links/{slug}`, `GET /api/links/{slug}/stats`, or `DELETE /api/links/{slug}` with an unknown slug returns 404. Covered by integration tests.

#### Expired link
Calling `GET /{slug}` on a link whose `expires_at` is in the past returns 410 Gone. Covered by integration tests.

#### Deactivated link
Calling `GET /{slug}` on a deactivated link returns 410 Gone. The same status code is used for both expired and deactivated links, because from the caller's perspective both are permanently gone. Handled in `LinkRedirector` but not covered by a dedicated redirect integration test (only the delete flow is tested).

#### `expires_at` in the past when creating a link
Rejected with 422 Unprocessable Entity during request validation. Covered by integration tests.

#### Duplicate slug on `POST /api/links`
Returns 409 Conflict. This includes the case where the existing link with the same slug is already deactivated – the slug is still considered taken. Enforced by a unique database constraint and caught in `LinkFactory`. Covered by integration tests.

#### Two concurrent requests with the same slug
The unique database constraint ensures only one succeeds; the other receives 409 Conflict. No explicit concurrency test exists, but the constraint makes this safe.

#### Reserved word in slug
A slug containing any word from the configurable `ReservedSlugSubstrings` list (e.g. `api`, `admin`, `health`, `alive`) is rejected with 422 Unprocessable Entity during request validation. Covered by integration tests.

#### Invalid slug format or length
A custom slug must be at least 3 characters long and may only contain URL-safe characters (letters, digits, hyphens, underscores). Anything outside that character set or shorter than 3 characters is rejected with 422 Unprocessable Entity during request validation. Covered by integration tests.

#### Syntactically invalid URL
Non-HTTP/HTTPS or malformed URLs (e.g. `ftp://…`, `not-a-url`, empty string) are rejected with 422 Unprocessable Entity. Covered by integration tests.

#### Slug collision during auto-generation
`LinkFactory` retries up to 10 times, increasing slug length by 1 on each retry. Collisions are logged as warnings. After 10 failed attempts an exception is thrown (not expected in practice).

#### Stats for a link with no clicks
`GET /api/links/{slug}/stats` returns 200 with empty arrays rather than 404. Covered by integration tests.

#### Deleting an already-deactivated link
Returns 410 Gone instead of 204 No Content. Covered by integration tests.

#### High click volume / race conditions
Click tracking is fire-and-forget (non-blocking) to avoid slowing down the redirect. SQLite serializes writes, which prevents data corruption but becomes a bottleneck at high concurrency. At scale this might have to be addressed.


## Trade-offs & deliberately omitted aspects

- **Fire-and-forget click tracking passes `CancellationToken.None` to the write call.** The HTTP request's cancellation token is cancelled as soon as the redirect response is sent, which would abort the in-flight DB write and silently drop the click. `CancellationToken.None` avoids this at the cost of the write having no timeout. Exceptions from the unawaited task are still swallowed silently — a production implementation should attach a continuation that logs any failure.
- **Clean code over performance**. I wanted to demonstrate my understanding of how to write maintainable code, but in this small project a focus on less indirection in favor of more performance and higher cohesion might be better suited.
- **Domain has no validation**. If I had more time I would add and move validation of slugs and expiration date into the domain. I would also explore adding a Slug ValueObject.
- **`Result` only supports single error**. Sometimes there is a need to support multiple errors for async code instead of just one.
- **No authentication.** All endpoints are public. The exercise explicitly excludes this.
- **No rate limiting.** `POST /api/links` is unprotected against abuse. Adding ASP.NET Core rate limiting middleware would be straightforward but was out of scope.
- **No OpenAPI beyond dev mode.** `MapOpenApi()` is only registered in the Development environment.
- **SQLite as a single-writer database** limits write throughput.
- **Did not implement bonus objectives.**

## Assumptions

- **302 (temporary) redirect instead of 301 (permanent).** `GET /{slug}` responds with 302 Found rather than 301 Moved Permanently. A 301 would be cached permanently by browsers, meaning any later change to the destination URL would be invisible to returning visitors. 302 forces a fresh lookup on every visit, which I assume to be the intended behavior.
- **Deactivated slugs remain reserved.** Creating a new link with a slug that belongs to an already-deactivated link still returns 409 Conflict. A deactivated link is permanently gone from the user's perspective, but recycling its slug could cause confusion (e.g. old bookmarks suddenly pointing somewhere new).
- **`expires_at` must be in the future when provided.** A link with an expiry that is already in the past would be immediately unreachable, so this is treated as a validation error rather than a legal but immediately-expired link.
