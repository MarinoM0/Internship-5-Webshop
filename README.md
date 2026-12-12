# Internship-5-Webshop

Homework 5 - OOP + databases. The repository has two separate parts, both about a webshop.

## app

C# console application for managing products and orders. Data is kept in memory and the app does not connect to a database.

How to run: open `app/Webshop/Webshop.sln` in Visual Studio and run it with Ctrl+F5.

## baza

PostgreSQL database for the same webshop.

- `schema.sql` - tables and constraints
- `seed/` - test data generated with Mockaroo
- `upiti.sql` - queries from part B (including the trigger and the function) and optimized queries from part C
- `odgovori.txt` - answers to the optimization questions

How to run:
1. Create a new database (e.g. `webshop`)
2. Run `schema.sql`
3. Run the files in `seed/` in order, by the number at the start of each file name
4. Run `upiti.sql`
