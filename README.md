# Fishing Day Tracker

A C# console application that identifies "unlucky" fishing days.

## Description

This program analyzes fishing results over multiple days and identifies the days when fewer than 5 fish were caught. Perfect for tracking fishing patterns and identifying less productive conditions.

## How It Works

1. Enter the number of fishing days
2. Enter the fish count for each day
3. The program outputs how many days were unlucky and which days those were

## Input

- First line: Number of days `N` (1 ≤ N ≤ 100)
- Next N lines: Number of fish caught each day (0 ≤ value ≤ 30)

## Output

- Count of unlucky days (caught < 5 fish)
- List of day numbers that were unlucky

## Usage

```bash
dotnet run
```

## Example

```
5
3
10
2
8
4
3 1 3 5
```

(3 unlucky days: days 1, 3, and 5 had fewer than 5 fish)

## Files

- `Program.cs` - Main application source code
