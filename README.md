# EventEase

EventEase is a .NET 10 Blazor WebAssembly app for managing events and attendees.

You can see the app deployed on github pages: https://kster735.github.io/EventEase/

## Features

- Dashboard with upcoming events, attendee chart, and notification summary
- Browse, create, view, and cancel events
- Register attendees and manage attendee confirmations and unsubscribes
- Event reminders and notifications, including read status and an unread count
- Light/dark theme toggle
- Browser IndexedDB storage, initially seeded from sample JSON data

## Run locally

Prerequisites: .NET 10 SDK and Node.js/npm (the build compiles Sass with `npx sass`).

```powershell
git clone https://github.com/kster735/EventEase.git
cd EventEase
dotnet run
```

Open the local URL printed by `dotnet run`. The deployed app uses `/EventEase/` as its base path. For local development at the site root, temporarily change the `<base href>` in `wwwroot/index.html` from `/EventEase/` to `/`; restore it to `/EventEase/` before deployment.

## Deploy to GitHub Pages

1. In the repository, open **Settings → Pages** and set the source to **GitHub Actions**.
2. Push the deployment commit to the `deploy` branch. The workflow in `.github/workflows/deploy.yml` publishes the app and deploys it to GitHub Pages.

The site URL is <https://kster735.github.io/EventEase/>.

## Compile Sass manually

```powershell
npx sass .\Styles\bootstrap-custom.scss .\wwwroot\css\bootstrap-custom.css --style=compressed
```
