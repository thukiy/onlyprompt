# OnlyPrompt API

This file documents the backend endpoints used by the frontend. The backend is a helper service for server communication, authentication and shared data persistence.

Base URL in local Docker setup:

```text
http://localhost:1801
```

Authentication uses a `jwt` cookie set by the login endpoint. Protected endpoints require a logged-in user.

## Auth

### Register

```http
POST /api/v1/auth/register
Content-Type: application/json
```

Request:

```json
{
  "displayName": "Isabelle",
  "userName": "its_isabelle",
  "email": "isabelle@test.com",
  "password": "1234"
}
```

Response: created user data or validation errors.

### Login

```http
POST /api/v1/auth/login
Content-Type: application/json
```

Request:

```json
{
  "userNameOrEmail": "isabelle@test.com",
  "password": "1234"
}
```

Response: sets the auth cookie.

### Current User

```http
GET /api/v1/auth/me
```

Response:

```json
{
  "id": "uuid",
  "userName": "its_isabelle",
  "email": "isabelle@test.com",
  "roles": ["User"]
}
```

### Logout

```http
POST /api/v1/auth/logout
```

Deletes the auth cookie and redirects to login.

## Profiles

### Current Profile

```http
GET /api/v1/profiles/self
```

Response:

```json
{
  "displayName": "Isabelle",
  "slug": "its_isabelle",
  "bio": "AI creator",
  "avatarUrl": "data:image/png;base64,...",
  "specialities": null,
  "averageRating": 0,
  "subscribers": 0
}
```

### Creator List

```http
GET /api/v1/profiles?sort=popular&limit=50&search=belle
```

Query parameters:

- `sort`: `popular`, `prompts`, `new`, `rating`
- `limit`: number of creators
- `search`: optional search term

Response: list of creator cards including follow state and avatar URL.

### Update Profile

```http
PUT /api/v1/profiles
Content-Type: application/json
```

Request:

```json
{
  "displayName": "Belle",
  "userName": "lady_belle",
  "slug": "lady_belle",
  "bio": "Prompt creator",
  "avatarUrl": "data:image/png;base64,...",
  "specialities": null,
  "isPublic": true
}
```

Updates profile data used on My Profile, Community and the topbar.

## Prompts

### List Prompts

```http
GET /api/v1/prompts?sortBy=date&ascending=false&limit=50&search=cat
```

Used by Marketplace. Supports sorting, search and category filtering.

### Feed

```http
GET /api/v1/feed?sortBy=date&ascending=false&limit=20
```

Used by Dashboard. Returns prompt cards with title, description, creator info, avatar and example image.

### Create Prompt

```http
POST /api/v1/prompts
Content-Type: application/json
```

Request:

```json
{
  "title": "Luxury Cat Portrait",
  "description": "Create a premium cat portrait prompt.",
  "content": "Write the full prompt instructions here.",
  "category": "art",
  "subscriptionTier": null,
  "slug": null,
  "exampleOutput": "Example output text",
  "exampleImageUrl": "data:image/png;base64,...",
  "price": null
}
```

Response: created prompt. The frontend redirects to `/post-detail?id={id}`.

### Prompt Detail

```http
GET /api/v1/prompts/{id}
```

Response includes:

- title and description
- prompt content if accessible
- category
- creator information
- price or free state
- example output
- example image
- rating data

### Reviews

```http
GET /api/v1/prompts/{id}/reviews
PUT /api/v1/prompts/{id}/reviews
```

`PUT` request:

```json
{
  "comment": "Helpful prompt",
  "rating": 5
}
```

Used for user feedback on prompts.

## Categories

### Minimal Categories

```http
GET /api/v1/categories/minimal
```

Used by Create New and Marketplace filters.

Response:

```json
[
  {
    "name": "Art",
    "slug": "art"
  }
]
```

Default categories are created automatically when the backend starts.

## Subscriptions

### Follow or Subscribe to Creator

```http
PUT /api/v1/subscriptions/{creatorId}
DELETE /api/v1/subscriptions/{creatorId}
```

Used by Community to follow or unfollow creators.
