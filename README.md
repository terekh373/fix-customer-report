# Fix the customer report

A small .NET project with a real-life problem. Find it, fix it, and let the tests check your work. Try it without AI.

## The situation

> **Olena (support):** Hi! A client is complaining about the customer report again. It opens instantly on our demo data, but on their side it takes about a minute.
>
> **Max (team lead):** How much data do they have?
>
> **Olena:** A few thousand customers. Some of them have been ordering for years. And it gets worse every month.
>
> **Max:** The numbers in the report are right?
>
> **Olena:** Yes, the numbers are fine. It's just slow.
>
> **Max:** OK, we'll take a look.

That "we" is you.

## What the report must do

One line per customer: name, number of completed orders, revenue, date of the last completed order.

- Only completed orders count. New and cancelled orders are ignored.
- Customers without completed orders stay in the report, with 0 orders, 0 revenue and no date.
- Highest revenue first. If revenue is equal, sort by name.

The report does all of this today. It must still do it after your fix.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). No Docker, no database server, no keys.

```
dotnet test
```

One test fails. Its message tells you what was measured and what is expected. You are done when all tests are green.

The tests use a small in-memory database, so the report feels fast on your machine even when it is broken.

## Rules

- Change anything you like in `src/`. You can add, remove and rewrite files there.
- Keep these as they are, the tests call them: `new CustomerReport(db)`, `BuildAsync()`, the properties of `CustomerReportRow`, and the `Customer`, `Order` and `ShopContext` classes.
- Do not change anything in `tests/`. Reading the tests is fine.

Please don't post your solution in the issues, so that others can solve it too.

## Tell me how it went

Solved it or got stuck? Open an issue: how many minutes it took and where you got stuck. No solution code, please.
