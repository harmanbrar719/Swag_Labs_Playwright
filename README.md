# Swag_Labs Playwright Automation

This project is a **Playwright automation workflow** built with **.NET 9** for the [SauceDemo](https://www.saucedemo.com/) website. It automates a full e-commerce workflow and can be run in a browser to visually verify each step.

---

## Features

The automation workflow includes:

- Login using valid credentials
- Add multiple items to the shopping cart
- Verify cart contents
- Complete the checkout process with sample user information
- Confirm order completion
- Logout from the application

---

## Browser Support

- Runs in a **visible WebKit browser window** by default
- Can be configured to run with **Chromium** or **Firefox**
- Supports `SlowMo` for step-by-step observation of actions

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Playwright for .NET](https://playwright.dev/dotnet/docs/intro)
- PowerShell (for installing browsers on Mac)

---

## Setup & Running the Project

1. Clone the repository:

```bash
git clone https://github.com/harmanbrar719/Swag_Labs_Playwright.git

2. Install Playwright browsers:

pwsh bin/Debug/net9.0/playwright.ps1 install


3. Build the project:

dotnet build


4. Run the automation workflow:

dotnet run
