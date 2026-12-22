# Reading Tracker

A .NET MAUI (.NET 10) app for searching books with the Open Library API and managing a personal reading library. Runs on Windows and Android.

## Features
- Search Open Library by title (results show cover, author, year)
- Book details page with "Add to library"
- Personal library with search, status filter and sort (sort order from Settings)
- Edit status (Want to Read / Currently Reading / Completed), page progress, rating and review
- Remove books with confirmation
- Reading challenge with yearly goal and progress bar
- Statistics: books completed per month, average rating, most-read authors, pages read
- Custom cover images chosen with FilePicker, kept after restart
- Settings: theme (System/Light/Dark), yearly reading goal, library sort order

## Beyond the brief
- Search results cached for 24 hours with retrieval time, and used as a fallback when offline
- Monthly bar chart on the Stats page
- Fade and slide animations on the detail and stats pages
- Failed saves are undone so the library in memory always matches the saved file
- Input validation on the Edit page (whole numbers only, current page not above total)

## Structure (MVVM)
- Models: LibraryBook, BookSearchResult, CachedSearch, MonthStat
- ViewModels: Search, BookDetail, Library, EditBook, Stats
- Views: Search, BookDetail, Library, EditBook, Stats, Settings
- Services: OpenLibraryService, LibraryService, StorageService (JSON), SettingsService (Preferences)

## Data
Book data and covers from Open Library (https://openlibrary.org).