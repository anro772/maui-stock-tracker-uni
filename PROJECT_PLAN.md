# Stock Tracker - .NET MAUI Project

## Project Overview
A cross-platform stock market tracking application built with .NET MAUI for Android, iOS, and Windows/macOS.

**Team Size:** 3-4 members
**Technology:** .NET MAUI with XAML, .NET 9.0
**Due Date:** February 4, 2025

---

## Core Features

1. **Market Dashboard** - Overview of market indices and trending stocks
2. **Stock Search** - Search and browse stocks by symbol/name
3. **Stock Details** - Detailed view with interactive price charts
4. **Watchlist** - Save favorite stocks with price alerts
5. **News Feed** - Financial news aggregated from API
6. **Settings** - Alert configuration and app settings

---

## API Information

**Primary API:** Finnhub Stock API (https://finnhub.io/)
- **API Key:** `d3gorbpr01qpep67phl0d3gorbpr01qpep67phlg`
- **Rate Limit:** 60 calls/minute (free tier)
- **Endpoints to use:**
  - `/quote` - Real-time stock quotes
  - `/stock/candle` - Historical price data for charts
  - `/news` - Market news
  - `/search` - Stock symbol search
  - `/stock/profile2` - Company information

**Data Strategy:**
- Fetch on demand (when user opens app/page)
- Cache responses in SQLite for offline viewing
- Display cached data first, then refresh from API
- Handle rate limits gracefully

---

## App Structure (6 Pages)

### 1. Dashboard/Home Page
**Purpose:** Market overview and quick access to popular stocks

**Controls (6+):**
- Label (market status text)
- CollectionView (market indices: S&P 500, NASDAQ, DOW)
- ListView (trending/popular stocks)
- Button (refresh data)
- Image (market status icon)
- ActivityIndicator (loading state)

### 2. Stock Search Page
**Purpose:** Find stocks by symbol or company name

**Controls (6+):**
- SearchBar (search input)
- ListView (search results)
- Button (add to watchlist)
- Label (results count)
- Image (company logos)
- Frame (result card containers)

### 3. Stock Detail Page
**Purpose:** Detailed view of a selected stock with charts

**Controls (6+):**
- Chart (LiveChartsCore - price history visualization)
- Picker (time range: 1D, 1W, 1M, 1Y, 5Y)
- Label (price, change, volume info)
- Button (add/remove from watchlist)
- ScrollView (scrollable content)
- Grid (layout organization)

### 4. Watchlist Page
**Purpose:** User's saved favorite stocks with live prices

**Controls (6+):**
- CollectionView (watchlist items)
- SwipeView (swipe to delete)
- Entry (price alert threshold input)
- Button (set alert)
- Image (trend arrows up/down)
- RefreshView (pull-to-refresh)

### 5. News Feed Page
**Purpose:** Financial news and market updates

**Controls (6+):**
- TableView (news grouped by category/date)
- WebView (open full article)
- Label (headlines and summaries)
- Image (article thumbnails)
- Button (filter/category selector)
- DatePicker (date range filter)

### 6. Settings/About Page
**Purpose:** App configuration and information

**Controls (6+):**
- Switch (enable price alerts)
- Slider (refresh interval)
- Entry (custom API key input)
- Button (save settings)
- Label (app version, credits)
- Image (app logo)

**Navigation:** Shell-based navigation with bottom tabs + flyout menu

---

## SQLite Database (Persistent Storage)

### Table 1: WatchlistStocks
Stores user's favorite stocks for quick access

```sql
CREATE TABLE WatchlistStocks (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Symbol TEXT NOT NULL,
    CompanyName TEXT,
    AddedDate TEXT,
    PriceAlert REAL NULL,
    CurrentPrice REAL,
    LastUpdated TEXT
);
```

### Table 2: StockHistory
Caches historical price data for offline chart viewing

```sql
CREATE TABLE StockHistory (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Symbol TEXT NOT NULL,
    Date TEXT,
    OpenPrice REAL,
    HighPrice REAL,
    LowPrice REAL,
    ClosePrice REAL,
    Volume INTEGER,
    CachedDate TEXT
);
```

### Table 3: UserSettings
Stores app configuration and preferences

```sql
CREATE TABLE UserSettings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SettingKey TEXT NOT NULL UNIQUE,
    SettingValue TEXT
);
```

---

## Technical Implementation

### Network Access (HTTP/JSON)
- **HttpClient** for RESTful API calls to Finnhub
- **System.Text.Json** for JSON deserialization
- Response models for:
  - Quote data (price, change, volume)
  - Candle data (OHLC - Open, High, Low, Close)
  - News articles
  - Company profiles
  - Search results

### Graphical Data Representation
- **Library:** LiveChartsCore for .NET MAUI
- **Chart Types:**
  - Line charts (price trends over time)
  - Candlestick charts (detailed OHLC view)
  - Volume bars (trading volume)
- **Interactive Features:**
  - Zoom and pan
  - Time range selection (1D, 1W, 1M, 1Y, 5Y)
  - Tooltips on data points

### List Controls (Required Variety)
- ✅ **ListView** - Search results, trending stocks
- ✅ **CollectionView** - Watchlist items, market indices
- ✅ **TableView** - News feed grouped by category
- ✅ **Picker** - Time range selector, category filters

### Error Handling
- API rate limit detection (display message, use cached data)
- Network connection checking (show "no internet" message)
- Try-catch blocks around API calls and SQLite operations
- Minimal but sufficient for demo presentation

---

## UI/UX Design

### Visual Theme
- **Color Scheme:**
  - Green for positive gains
  - Red for losses
  - Dark/Light theme support
- **Typography:** Clear, readable fonts for financial data
- **Icons:** Stock trend arrows, market status indicators

### Responsive Design
- Adapts to different screen sizes (phone, tablet, desktop)
- Landscape and portrait orientations
- Platform-specific styling where appropriate

### Polish & User Experience
- Smooth page transitions
- Pull-to-refresh on data lists
- Swipe gestures for watchlist management
- Loading indicators during API calls
- Empty states for lists (helpful messages when no data)
- Consistent spacing and alignment

---

## Points Distribution Checklist

| Requirement | Points | Implementation |
|-------------|--------|----------------|
| **UI - 2+ pages/member, 6+ controls/page, 4 types, images** | 20 | 6 pages total, 6+ varied controls each, images throughout |
| **2 different list types + TableView + Picker** | 10 | ListView, CollectionView, TableView, Picker |
| **SQLite - 2-3 tables** | 15 | 3 tables: WatchlistStocks, StockHistory, UserSettings |
| **Network HTTP/JSON** | 20 | Finnhub REST API with JSON responses |
| **Graphical data representation** | 10 | LiveChartsCore charts (line, candlestick, volume) |
| **Appearance, adaptability, no runtime errors** | 15 | Responsive design, themes, error handling, polish |
| **Documentation** | 10 | Title, authors, app description, implementation details |
| **TOTAL** | **100** | |

---

## Development Workflow

### Team Member Responsibilities
Each member implements 2 pages + shared components:

**Member 1:**
- Dashboard/Home page
- Stock Search page
- Finnhub API service layer

**Member 2:**
- Stock Detail page
- Watchlist page
- SQLite database layer + models

**Member 3:**
- News Feed page
- Settings page
- Chart integration (LiveChartsCore)

**Member 4 (if applicable):**
- Shell navigation setup
- Shared UI components (custom controls)
- Theme and styling resources

### Implementation Order
1. **Week 1:** Project setup, SQLite models, basic navigation
2. **Week 2:** API integration, data models, basic UI for each page
3. **Week 3:** Chart implementation, watchlist functionality, polish
4. **Week 4:** News feed, settings, final testing, documentation

---

## NuGet Packages Needed

```xml
<!-- Add to .csproj -->
<PackageReference Include="sqlite-net-pcl" Version="1.9.172" />
<PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.8" />
<PackageReference Include="LiveChartsCore.SkiaSharpView.Maui" Version="2.0.0-rc2" />
```

---

## API Usage Examples

### Get Stock Quote
```
GET https://finnhub.io/api/v1/quote?symbol=AAPL&token=d3gorbpr01qpep67phl0d3gorbpr01qpep67phlg
```

### Get Historical Data (Candles)
```
GET https://finnhub.io/api/v1/stock/candle?symbol=AAPL&resolution=D&from=1672531200&to=1704067200&token=d3gorbpr01qpep67phl0d3gorbpr01qpep67phlg
```

### Search Stocks
```
GET https://finnhub.io/api/v1/search?q=Apple&token=d3gorbpr01qpep67phl0d3gorbpr01qpep67phlg
```

### Get Market News
```
GET https://finnhub.io/api/v1/news?category=general&token=d3gorbpr01qpep67phl0d3gorbpr01qpep67phlg
```

---

## Notes

- **API Key Security:** For demo purposes, hardcoded is fine. For production, use secure storage.
- **Rate Limits:** 60 calls/minute is plenty for demo. Cache aggressively to avoid limits.
- **Offline Support:** SQLite cache allows basic functionality without internet.
- **Testing:** Test on at least 2 platforms (Android + Windows recommended).
- **Presentation:** Prepare demo scenario showing all features smoothly.

---

## Resources

- [.NET MAUI Documentation](https://learn.microsoft.com/en-us/dotnet/maui/)
- [Finnhub API Documentation](https://finnhub.io/docs/api)
- [LiveChartsCore Documentation](https://livecharts.dev/)
- [SQLite-net Documentation](https://github.com/praeclarum/sqlite-net)

---

**Good luck with the project! 🚀**
