<h2 align="center">Studyflow Backend (.NET)</h2>
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset=".github/readme/studyflow-backend-dotnet-dark.png">
    <img alt="StudyFlow Backend (.NET)" src=".github/readme/studyflow-backend-dotnet.png" width="700">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green" alt="License"></a>
</p>

Studyflow is a backend server that takes past exams, splits their questions into topic groups, and lets users practice them with spaced repetition. This is its ASP.NET Core version: it serves the same `/api/v1` API as the Python [StudyflowBackend](https://github.com/yontank/StudyflowBackend), on the same PostgreSQL database.

## Features

- Each course holds exams, and each exam's questions are sorted into topic groups
- Questions are stored as images, so you see each question as it appeared in the original exam
- Progress tracking for every course and question shows how well you're doing
- Each question's status shows which questions you struggle with most
- Spaced repetition with FSRS ([FsrsSharp](https://www.nuget.org/packages/FsrsSharp)), the same algorithm as the Python backend's py-fsrs
- Google login with a cookie session

## Setup

The database and the local S3 storage come from the Python backend's Docker Compose stack, and its Alembic migrations own the schema. Start them there first:

```bash
git clone https://github.com/yontank/StudyflowBackend.git
cd StudyflowBackend
cp .env.example .env
docker compose up -d db s3
docker compose run --rm backend bash scripts/prestart.sh   # applies the migrations
```

Then run this app:

```bash
git clone https://github.com/yontank/StudyflowBackend-dotnet.git
cd StudyflowBackend-dotnet
# set the user secrets (see Configuration)
dotnet run --launch-profile http
```

| Service                        | URL                                         |
|--------------------------------|---------------------------------------------|
| API                            | http://localhost:5139/api/v1                |
| OpenAPI document (development) | http://localhost:5139/openapi/v1.json       |
| Login                          | http://localhost:5139/api/v1/account/login  |
| RustFS console (local S3)      | http://localhost:9001                       |

## Configuration

Settings are read from [user secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0) in development, so nothing private is stored in the repo. Set each one with `dotnet user-secrets set "<key>" "<value>"`:

| Key                                    | Value                                                                                         |
|----------------------------------------|-----------------------------------------------------------------------------------------------|
| `ConnectionStrings:Default`            | `Host=localhost;Port=5432;Database=app;Username=postgres;Password=<POSTGRES_PASSWORD>`         |
| `Authentication:Google:ClientId`       | The client ID of your Google OAuth client, from Google Cloud Console                          |
| `Authentication:Google:ClientSecret`   | That client's secret. Add `http://localhost:5139/signin-google` as an authorized redirect URI. |
| `S3:EndpointUrl`                       | `http://localhost:9000` (RustFS)                                                              |
| `S3:AccessKey`, `S3:SecretKey`         | The same as `S3_ACCESS_KEY` and `S3_SECRET_KEY` in StudyflowBackend's `.env`                  |
| `S3:Bucket`                            | The same as `S3_BUCKET` in StudyflowBackend's `.env`                                          |
| `Cors:Origins:0`                       | The frontend's address, e.g. `http://localhost:5173`. Add more with `Cors:Origins:1`, ...     |

The values in angle brackets come from StudyflowBackend's `.env`.

## Differences from the Python backend

- Login is a Google redirect (`/api/v1/account/login`, then `/signin-google`) that sets a cookie, instead of a Google ID token exchanged for a bearer token
- The admin user endpoints and `DELETE /users/me` aren't ported

## Loading data

Courses are loaded with the Python backend's script, into the shared database. See [Loading data](https://github.com/yontank/StudyflowBackend#loading-data) in its README.

## Development

```bash
dotnet tool restore                    # CSharpier
git config core.hooksPath .githooks    # pre-commit and pre-push checks
```

The pre-commit hook formats with CSharpier and checks the `.editorconfig` style rules and analyzers on staged files. The pre-push hook builds the solution and runs the same checks on all of it.

## Testing

No tests yet. Integration tests against PostgreSQL are planned in [#1](https://github.com/yontank/StudyflowBackend-dotnet/issues/1).

## Deployment

Production runs on an AWS EC2 instance with Docker Compose: Traefik takes HTTPS with a Let's Encrypt certificate and forwards to the ASP.NET Core container, next to PostgreSQL. Before the backend starts, a one-off `migrate` container builds [StudyflowBackend](https://github.com/yontank/StudyflowBackend) and runs its Alembic migrations, since that repo owns the schema. Exam images stay in Amazon S3.

| File | What it does |
| --- | --- |
| [`Dockerfile`](Dockerfile) | Two-stage build: the SDK image publishes, the ASP.NET Core runtime image runs it as a non-root user on port 8080 |
| [`compose.yml`](compose.yml) | The stack: Traefik, PostgreSQL, migrations, backend |
| [`compose.prod.yml`](compose.prod.yml) | Production overrides: ports 80/443, HTTPS redirect, Let's Encrypt, `restart: always` |
| [`.env.example`](.env.example) | Every setting the stack needs |

On the instance, with Docker installed, the domain's DNS pointing at it, and ports 80 and 443 open in its security group:

```bash
git clone https://github.com/yontank/StudyflowBackend-dotnet.git
cd StudyflowBackend-dotnet
cp .env.example .env   # then fill in every value
docker compose -f compose.yml -f compose.prod.yml up -d --build --wait
```

Still to do before it works on AWS: [#6](https://github.com/yontank/StudyflowBackend-dotnet/issues/6) (S3 without an endpoint URL), [#7](https://github.com/yontank/StudyflowBackend-dotnet/issues/7) (Data Protection keys) and [#8](https://github.com/yontank/StudyflowBackend-dotnet/issues/8) (forwarded headers). CI and automatic deploys are [#9](https://github.com/yontank/StudyflowBackend-dotnet/issues/9) and [#10](https://github.com/yontank/StudyflowBackend-dotnet/issues/10).
