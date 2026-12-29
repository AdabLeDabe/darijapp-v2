# API routes

| Method | Route | Auth | Success |
| --- | --- | --- | --- |
| `POST` | [`/api/auth/register`](#post-apiauthregister) | – | 200 |
| `POST` | [`/api/auth/login`](#post-apiauthlogin) | – | 200 |
| `POST` | [`/api/auth/refresh`](#post-apiauthrefresh) | – | 200 |
| `POST` | [`/api/auth/logout`](#post-apiauthlogout) | – | 204 |
| `GET` | [`/api/auth/me`](#get-apiauthme) | Access token | 200 |
| `GET` | [`/`](#test-routes) | – | 200 |
| `GET` | [`/tests`](#test-routes) | – | 200 |

## Common rules

- **Request bodies** are JSON. All fields are required: a missing or `null` field, or malformed JSON, returns a 400.
- **Errors** use the ProblemDetails format, described in [error-handling.md](error-handling.md). Errors from use cases carry a `code`, listed for each route below.
- **Protected routes** expect the access token in a header: `Authorization: Bearer <accessToken>`. Without a valid token, they return a 401.
- **Dates** are ISO 8601, in UTC: `2026-12-29T16:37:47.84+00:00`.

Ready-to-send requests are in `src/Api/Api.http`.

## Auth

### `POST /api/auth/register`

Creates an account with the `learner` role.

```json
{ "email": "test@example.com", "password": "Motdepasse1", "displayName": "Test" }
```

| Field | Rules |
| --- | --- |
| `email` | Valid email, not already used |
| `password` | At least 8 characters, with a digit, a lowercase and an uppercase letter |
| `displayName` | Any text, no rules |

**200**: the id of the new user.

```json
{ "id": "01a2c29c-8683-7fde-ae64-906acc28aad1" }
```

**400** `auth.registration_invalid`: `errors` lists the problems by field.

| Field | Codes |
| --- | --- |
| `email` | `DuplicateEmail`, `InvalidEmail` |
| `password` | `PasswordTooShort`, `PasswordRequiresDigit`, `PasswordRequiresLower`, `PasswordRequiresUpper` |

```json
{ "status": 400, "code": "auth.registration_invalid", "errors": { "email": ["DuplicateEmail"] } }
```

Registering doesn't log in: call `/login` afterwards.

### `POST /api/auth/login`

```json
{ "email": "test@example.com", "password": "Motdepasse1" }
```

**200**: a pair of tokens.

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "accessTokenExpiresAt": "2026-12-29T16:37:47.84+00:00",
  "refreshToken": "Wht7mznTMq7i0z0WKTxb...",
  "refreshTokenExpiresAt": "2027-01-28T16:22:47.84+00:00"
}
```

| Token | Lifetime | Use |
| --- | --- | --- |
| `accessToken` | 15 minutes | `Authorization` header of protected routes |
| `refreshToken` | 30 days | `/refresh` and `/logout` only |

**401** `auth.invalid_credentials`: unknown email or wrong password. The response doesn't say which.

### `POST /api/auth/refresh`

Exchanges a refresh token for a new pair of tokens, when the access token has expired.

```json
{ "refreshToken": "Wht7mznTMq7i0z0WKTxb..." }
```

**200**: same body as `/login`.

- The refresh token sent is revoked: always keep the new one.
- The new refresh token keeps the expiry date of the first one. Once it's reached, the user must log in again.

**401** `auth.invalid_refresh_token`: unknown, expired or revoked token. The response doesn't say which.

**Reusing a revoked token** revokes every refresh token of that user, logging them out everywhere: the API assumes the token was stolen. The frontend must not send two refreshes at the same time.

### `POST /api/auth/logout`

Revokes a refresh token. The access token stays valid until it expires, so the frontend must delete it too.

```json
{ "refreshToken": "Wht7mznTMq7i0z0WKTxb..." }
```

**204**: always, even for an unknown or already revoked token.

### `GET /api/auth/me`

The logged-in user, as read from the access token. No body.

**200**

```json
{ "id": "01a2c29c-8683-7fde-ae64-906acc28aad1", "email": "test@example.com", "roles": ["learner"] }
```

**401**: missing, invalid or expired access token, with no `code`.

## Test routes

Leftovers from the project setup, not used by the frontend.

| Route | Returns |
| --- | --- |
| `GET /` | `Hello World!` as plain text |
| `GET /tests` | The content of every test element, separated by spaces, as plain text |
