using Bison.Core.domain_model;
using Bison.Razor.Tests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Internal;
using System.Text.RegularExpressions;


namespace PlaywrightTests
{
    [TestFixture]
    public class EndToEndTests : PageTest
    {
        RazorServiceFactory _factory;
        BisonContext _context;
        string uri;
        
        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            _factory = new RazorServiceFactory();
            uri = _factory.GetHostBaseAddress();
        }

        [SetUp]
        public async Task SetUp()
        {
            var scope = _factory.CreateScope();
            _context = scope.ServiceProvider.GetService<BisonContext>();
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            DbInitializer.Initialize(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            _factory.Dispose();
        }

        [Test]
        [TestCase("test@testmail.mail")]
        [TestCase("TestUser")]
        public async Task RegistrationAndLoginTest(string UsernameOrEmail)
        {
            await Page.GotoAsync(uri+"/obs");

            // Expect that there is no My Observations link
            await Expect(Page.GetByRole(AriaRole.Link, new(){Name = "My Observations"})).ToHaveCountAsync(0);

            // Click the Register link.
            await Page.GetByRole(AriaRole.Link, new(){Name = "Register"}).ClickAsync();

            // Expects the URL to be registration Page.
            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Register"));

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password", Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Register"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/RegisterConfirmation.*"));

            await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your" }).ClickAsync();


            // Login portion
            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Login"));

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email" }).FillAsync(UsernameOrEmail);

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();



            // Expect being redirected to the public Page and the my observations link to be there after logging in.
            await Expect(Page).ToHaveURLAsync(new Regex(".*obs"));

            await Expect(Page.GetByRole(AriaRole.Link, new(){Name = "My Observations"})).ToHaveCountAsync(1);

            // Finally log out again
            await Page.GetByRole(AriaRole.Link, new(){Name = "Logout [TestUser]"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Logout"));

            await Page.GetByRole(AriaRole.Button, new(){Name = "Click here to Logout"}).ClickAsync();
            
            // Expect that my Observations link is gone
            await Expect(Page.GetByRole(AriaRole.Link, new(){Name = "My Observations"})).ToHaveCountAsync(0);

        }

        [Test]
        public async Task LoginPreventionTest()
        {
            await Page.GotoAsync(uri +"/obs");

            // attempt to login without the account having been created
            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Login"));

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");


            // Expect to still be on the login Page, but with a warning
            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();

            await Expect(Page.GetByText("Invalid login attempt.")).ToHaveCountAsync(1);




            // Click the Register link.
            await Page.GetByRole(AriaRole.Link, new(){Name = "Register as a new user"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password",Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your" }).ClickAsync();


            //atempt to login to with false password

            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Login"));

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("321_DrOwSsAp");

            // Expect to still be on the login Page, but with a warning
            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();

            await Expect(Page.GetByText("Invalid login attempt.")).ToHaveCountAsync(1);
        }


        [Test]
        public async Task CreateObservationTest()
        {
            // registration portion
            await Page.GotoAsync(uri + "/obs");

            await Page.GetByRole(AriaRole.Link, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password",Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Register"}).ClickAsync();
            await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your" }).ClickAsync();


            // Login portion
            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();

            // posting portion
            // expect to be on public Page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));
            await Expect(Page.GetByText("Hello what did you see, TestUser?")).ToHaveCountAsync(1);
            
            await Page.Locator("css=#NewObservationText").FillAsync("I saw mommy kissing Santa Claus");

            await Page.Locator("css=#NewObservationTaxonId").SelectOptionAsync("Mammal");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Share"}).ClickAsync();

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);

            await Page.Locator("css=#taxonSelect").SelectOptionAsync("Mammal");

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);

            await Page.Locator("css=#taxonSelect").SelectOptionAsync("Bird");

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(0);
        }


        [Test]
        public async Task CreateCommentTest()
        {
            // registration portion
            await Page.GotoAsync(uri + "/obs");

            await Page.GetByRole(AriaRole.Link, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password",Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password",Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Link, new(){Name = "Click here to confirm your"}).ClickAsync();


            // Login portion
            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();

            
            // posting portion
            // expect to be on public Page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));

            await Page.GetByRole(AriaRole.Link, new(){Name = "View details"}).First.ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/ob/1"));

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Comment"}).FillAsync("this is a comment");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Comment"}).ClickAsync();

            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(1);
        }

        [Test]
        public async Task CreateProposalTest()
        {
            // registration portion
            await Page.GotoAsync(uri + "/obs");

            await Page.GetByRole(AriaRole.Link, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password",Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your" }).ClickAsync();


            // Login portion
            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email" }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();


            // posting portion
            // expect to be on public Page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));

            await Page.GetByRole(AriaRole.Link, new(){Name = "View details"}).First.ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/ob/1"));

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Proposal"}).FillAsync("This is a bird of some kind, but not a heron");

            await Page.GetByLabel("Proposed animal:").SelectOptionAsync(new[] { "2" });

            await Page.GetByRole(AriaRole.Button, new(){Name = "Submit proposal"}).ClickAsync();

            //expect that there is a list element that somewhere has the following two pieces of text
            await Expect(Page.GetByRole(AriaRole.Listitem).Filter(new(){
                HasText = "TestUser Proposed: Bird"
            }).Filter(new()
            {
                HasText = "This is a bird of some kind, but not a heron"
            })).ToHaveCountAsync(1);
        }

        [Test]
        public async Task ForgetmeTest()
        {
            // registration portion
            await Page.GotoAsync(uri + "/obs");

            await Page.GetByRole(AriaRole.Link, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Username"}).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Email"}).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Password",Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Confirm Password"}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Register"}).ClickAsync();

            await Page.GetByRole(AriaRole.Link, new(){Name = "Click here to confirm your"}).ClickAsync();


            // Login portion
            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Username/Email"}).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Password",Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();

            // posting portion
            // expect to be on public Page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));
            await Expect(Page.GetByText("Hello what did you see, TestUser?")).ToHaveCountAsync(1);

            await Page.Locator("css=#NewObservationText").FillAsync("I saw mommy kissing Santa Claus");

            await Page.Locator("css=#NewObservationTaxonId").SelectOptionAsync("Mammal");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Share"}).ClickAsync();

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);

            await Page.Locator("css=#taxonSelect").SelectOptionAsync("Mammal");

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);

            await Page.Locator("css=#taxonSelect").SelectOptionAsync("Bird");

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(0);


            await Page.GetByRole(AriaRole.Link, new(){Name = "View details"}).First.ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/ob/1"));

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Comment"}).FillAsync("this is a comment");

            await Page.GetByRole(AriaRole.Button, new(){Name = "Comment"}).ClickAsync();

            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(1);

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Proposal"}).FillAsync("This is a bird of some kind, but not a heron");

            await Page.GetByLabel("Proposed animal:").SelectOptionAsync(new[] { "2" });

            await Page.GetByRole(AriaRole.Button, new(){Name = "Submit proposal"}).ClickAsync();

            //expect that there is a list element that somewhere has the following two pieces of text
            await Expect(Page.GetByRole(AriaRole.Listitem).Filter(new()
            {
                HasText = "TestUser Proposed: Bird"
            }).Filter(new()
            {
                HasText = "This is a bird of some kind, but not a heron"
            })).ToHaveCountAsync(1);

            await Page.GetByRole(AriaRole.Link, new(){Name = "About me"}).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*/AboutMe"));

            await Expect(Page.GetByText("test@testmail.mail")).ToHaveCountAsync(1);

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("This is a bird of some kind, but not a heron")).ToHaveCountAsync(1);

            await Page.GetByRole(AriaRole.Radio, new(){Name = "Remove my observations"}).CheckAsync();
            Page.Dialog += async (_, dialog) => {await dialog.AcceptAsync();};
            await Page.GetByRole(AriaRole.Button, new(){Name = "Forget me!"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));

            // Expect that my Observations link is gone
            await Expect(Page.GetByRole(AriaRole.Link, new(){Name = "My Observations"})).ToHaveCountAsync(0);

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(0);

            await Page.GotoAsync(uri + "/ob/1/");

            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(0);
            await Expect(Page.GetByText("This is a bird of some kind, but not a heron")).ToHaveCountAsync(0);

            await Page.GetByRole(AriaRole.Link, new(){Name = "Login"}).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Login"));

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Username/Email"}).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new(){Name = "Password",Exact = true}).FillAsync("pAsSwOrD_123");


            // Expect to still be on the login Page, but with a warning
            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Log in"
            }).ClickAsync();

            await Expect(Page.GetByText("Invalid login attempt.")).ToHaveCountAsync(1);
        }

        [Test]
        public async Task KeepPostsTest()
        {
            // registration portion
            await Page.GotoAsync(uri + "/obs");

            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Register"
            }).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Username"
            }).FillAsync("TestUser");

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Email"
            }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Password",
                Exact = true
            }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Confirm Password",
                Exact = true
            }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Register"
            }).ClickAsync();

            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Click here to confirm your"
            }).ClickAsync();


            // Login portion
            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Login"
            }).ClickAsync();

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Username/Email"
            }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Password",
                Exact = true
            }).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Log in"
            }).ClickAsync();

            // posting portion
            // expect to be on public Page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));
            await Expect(Page.GetByText("Hello what did you see, TestUser?")).ToHaveCountAsync(1);

            await Page.Locator("css=#NewObservationText").FillAsync("I saw mommy kissing Santa Claus");

            await Page.Locator("css=#NewObservationTaxonId").SelectOptionAsync("Mammal");

            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Share"
            }).ClickAsync();

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);

            await Page.Locator("css=#taxonSelect").SelectOptionAsync("Mammal");

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);

            await Page.Locator("css=#taxonSelect").SelectOptionAsync("Bird");

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(0);


            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "View details"
            }).First.ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/ob/1"));

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Comment"
            }).FillAsync("this is a comment");

            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Comment"
            }).ClickAsync();

            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(1);

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Proposal"
            }).FillAsync("This is a bird of some kind, but not a heron");

            await Page.GetByLabel("Proposed animal:").SelectOptionAsync(new[] { "2" });

            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Submit proposal"
            }).ClickAsync();

            //expect that there is a list element that somewhere has the following two pieces of text
            await Expect(Page.GetByRole(AriaRole.Listitem).Filter(new()
            {
                HasText = "TestUser Proposed: Bird"
            }).Filter(new()
            {
                HasText = "This is a bird of some kind, but not a heron"
            })).ToHaveCountAsync(1);

            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "About me"
            }).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*/AboutMe"));

            await Expect(Page.GetByText("test@testmail.mail")).ToHaveCountAsync(1);

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("This is a bird of some kind, but not a heron")).ToHaveCountAsync(1);

            await Page.GetByRole(AriaRole.Radio, new()
            {
                Name = "Keep my observations and display deleted user as the author"
            }).CheckAsync();
            Page.Dialog += async (_, dialog) => { await dialog.AcceptAsync(); };
            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Forget me!"
            }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));

            // Expect that my Observations link is gone
            await Expect(Page.GetByRole(AriaRole.Link, new()
            {
                Name = "My Observations"
            })).ToHaveCountAsync(0);

            await Expect(Page.GetByText("I saw mommy kissing Santa Claus")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("TestUser")).ToHaveCountAsync(0);

            await Page.GotoAsync(uri + "/ob/1/");

            await Expect(Page.GetByText("this is a comment")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("This is a bird of some kind, but not a heron")).ToHaveCountAsync(1);
            await Expect(Page.GetByText("TestUser")).ToHaveCountAsync(0);

            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Login"
            }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Login"));

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Username/Email"
            }).FillAsync("test@testmail.mail");

            await Page.GetByRole(AriaRole.Textbox, new()
            {
                Name = "Password",
                Exact = true
            }).FillAsync("pAsSwOrD_123");


            // Expect to still be on the login Page, but with a warning
            await Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Log in"
            }).ClickAsync();

            await Expect(Page.GetByText("Invalid login attempt.")).ToHaveCountAsync(1);

        }
    }
}




