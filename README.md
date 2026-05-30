# OnlyPrompt - AI Prompt Marketplace

## Description
OnlyPrompt is a frontend web applications where people can publish and sell their high-quality AI prompts. User can browse, filter, rate and unlock premium features such as private chats with creators for exclusive AI tips.

This project is built with with HTML, CSS and Java Script.

## Special Features
- 📝 Create and publish new prompts
- 🔍 Live search and category filtering
- 💬 Premium chat simulation with creators
- 🔒 Unlock premium prompts (payment simulation)
- ⭐ Rating system
- ❤️ Save favorites (LocalStorage)
- 📱 Fully responsive design (mobile & desktop)
- 🌐 External API integration (e.g., RandomUser API for creator profiles)
- 💾 Client-side data persistence
- 🔄 Basic server communication (optional file-based backend)


## Installment (for local use)
1. Clone the repository
2. Create an .env file and copy the example below into it
3. Run `docker compose -f docker-compose.yml --env-file .env up -d --build`
4. Website will be available at `http://localhost:1801`

### Example envfile
```
PORT_PREFIX=180
DB_USER=onlyprompt
DB_NAME=onlyprompt
DB_PASSWORD=onlyprompt
```

## Technologies, Libraries, Frameworks
- HTML5 (Structure)
- CSS3 + Bootstrap + PureCSS (Styling & responsive layout)
- Vanilla JavaScript (Application logic)
- JavaScript Libraries Axios, JQuery
- ASP.NET Core (Backend)
- Postgres (Backend Datastorage)
- Docker (Deployment)

## Group members and their roles
| Name | Role |
| --- | --- |
| **Thuvaraka Yogarajah** | Initial project structure, HTML layout and API backend scaffold |
| **Isabelle Nachbaur** | Frontend pages, UI design, prompt creation flow, marketplace/profile features |
| **Florian Klessascheck** | Backend setup, authentication, database integration, Docker setup and utility/PWA experiments |
| **Abdul Geylani Semiz** | Dynamic API integration for dashboard feed, marketplace, post detail and community creator features |
