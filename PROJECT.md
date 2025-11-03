# Stock Tracker - .NET MAUI App

Cross-platform mobile stock tracking application built with .NET MAUI 9.0.

## Features Implemented

### Core Functionality
- Real-time stock quotes and market data
- Company search with autocomplete
- Personal watchlist with price alerts
- Historical price charts (7d, 1m, 3m, 1y)
- Market news with category filtering and date selection
- Market indices tracking (S&P 500, NASDAQ, DOW)
- SQLite local database for offline storage

### APIs Used
- **Finnhub API**: Stock quotes, company search, market news, company profiles
- **TwelveData API**: Historical price data for charts

### UI/UX Polish
- First-letter circular avatars for stocks (10 color Material Design palette)
- Glassmorphism design with subtle borders and tinted backgrounds
- Roboto font throughout for modern look
- Consistent 16-20dp padding and spacing
- Pull-to-refresh on Dashboard
- Swipe-to-delete and Remove button on Watchlist
- Loading indicators and empty states
- Dark/Light theme support
- Visual selection states

### Technical Stack
- .NET MAUI 9.0 (Android, iOS, Windows)
- SQLite (sqlite-net-pcl) for local database
- SkiaSharp for avatar generation
- LiveCharts for price charts
- HttpClient for REST API calls
- Dependency injection pattern
- MVVM data binding

## Project Structure
```
maui/
├── Views/          - XAML pages (Dashboard, Search, Watchlist, StockDetail, News, Settings)
├── Services/       - API services (FinnhubService, DatabaseService)
├── Models/         - Data models
├── Helpers/        - Utility classes (StockAvatarHelper)
└── Resources/      - Styles, colors, fonts
```

## How to Run
1. Open `maui.sln` in Visual Studio 2022
2. Select Android/iOS/Windows target
3. Build and run (Debug configuration recommended)

## Notes
- Finnhub free tier: 60 API calls/minute
- TwelveData free tier: 8 API calls/minute, 800/day
- Database created automatically on first run
- Stock avatars cached in memory for performance
