# Lybrarbee

A C# console application for managing a library/bibliography system.

## Features

- **Add documents** - Add books, magazines, or PDFs to your library
- **Display documents** - View all documents in the library
- **Search** - Find documents by keyword (title, author, or year)
- **Delete documents** - Remove documents by ID
- **Save/Load** - Persist library data to JSON files

## Document Types

- **Books** (Livre) - Track page numbers
- **Magazines** - Track issue numbers
- **PDFs** - Track file size in MB

## Project Structure

```
Librarebee/
├── Program.cs           # Main application entry point
├── Librarebee.csproj   # Project configuration
└── assets/
    ├── biblio.cs       # Library management class
    ├── document.cs     # Document base class and types
    ├── menu.cs         # User interface menus
    ├── converter.cs    # JSON serialization converter
    └── exception.cs    # Custom exceptions
```

## Building

```bash
dotnet build
```

## Running

```bash
dotnet run
```

## Prerequisites

- .NET 10.0 or later

## License

MIT
