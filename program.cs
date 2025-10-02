using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

class Program
{
    public static async Task Main()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = 300,
            Args = new[] { "--start-maximized" }
        });

        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = null
        });

        var page = await context.NewPageAsync();

        await page.GotoAsync("https://www.saucedemo.com/");

        await page.FillAsync("#user-name", "standard_user");
        await page.FillAsync("#password", "secret_sauce");
        await page.ClickAsync("#login-button");
        await page.WaitForURLAsync("**/inventory.html");

        await page.ClickAsync("#add-to-cart-sauce-labs-backpack");
        await page.ClickAsync("#add-to-cart-sauce-labs-bike-light");

        await page.ClickAsync(".shopping_cart_link");

        await page.ClickAsync("#checkout");
        await page.FillAsync("#first-name", "John");
        await page.FillAsync("#last-name", "Doe");
        await page.FillAsync("#postal-code", "12345");
        await page.ClickAsync("#continue");
        await page.ClickAsync("#finish");

        await page.ClickAsync("#react-burger-menu-btn");
        await page.ClickAsync("#logout_sidebar_link");

        Console.WriteLine("✅ Workflow completed. Browser should have been visible.");

        await browser.CloseAsync();
    }
}
