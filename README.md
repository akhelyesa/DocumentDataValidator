# Document Data Validator

A .NET console tool that automatically validates Excel document lists by comparing reference and received datasets, replacing manual Excel checks

## Problem

In documentation workflows, teams regularly compare a master document register against received document packages. This process is typically done manually in Excel, which is time consuming, inconsistent, and prone to human error

This tool automates the process using rule based validation between two Excel datasets

## What it does

- Reads document records from Excel (`.xlsx`)
- Compares **reference** vs **received** datasets by document ID
- Detects:
  - **Mismatch** — field value differs from reference
  - **EmptyField** — required field is blank
  - **MissingRow** — document in reference but not in received
  - **UnknownId** — document ID in received but not in reference
- Prints a grouped validation report to the console
- Returns exit code `0` (success) or `1` (validation failed) for scripting

## Tech stack

- C# / .NET 10
- ClosedXML for Excel reading

## How to run from terminal

cd DocumentDataValidator
dotnet run

## Example output

Reference: 3 rows
Received:  4 rows

=== Document Data Validator Report ===
Total errors: 10

--- Mismatch (2) ---
[Mismatch] ID=DOC-001 Field=Status — Expected 'Approved', got 'Draft'
[Mismatch] ID=DOC-002 Field=Value — Expected '50', got ''

--- EmptyField (5) ---
[EmptyField] ID=DOC-002 Field=Value — Value is empty
[EmptyField] ID= Field=Id — Id is empty
[EmptyField] ID= Field=Name — Name is empty
[EmptyField] ID= Field=Status — Status is empty
[EmptyField] ID= Field=Value — Value is empty

--- UnknownId (2) ---
[UnknownId] ID= Field=- — Id not found in reference dataset
[UnknownId] ID=DOC-004 Field=- — Id not found in reference dataset

--- MissingRow (1) ---
[MissingRow] ID=DOC-003 Field=- — Document exists in reference but not in received

Result: FAILED