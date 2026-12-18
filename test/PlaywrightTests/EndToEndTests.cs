using Bison.Core.domain_model;
using Bison.Razor.Tests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Internal;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using static System.Formats.Asn1.AsnWriter;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;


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
        public async Task CreateObservationWithPictureTest()
        {
            //Register a test user, in this 
            await Page.GotoAsync(uri +"/obs");

            
            
        await Page.GetByRole(AriaRole.Link, new() {Name = "Register"}).ClickAsync();
//Change from here
            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email"}).FillAsync("picturetest@testmail.com");

            await Page.GetByRole(AriaRole.Textbox, new() {Name = "Password", Exact = true}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() { Name ="Confirm Password"}).FillAsync("pAsSwOrD_123");

            await Page.GetByRole(AriaRole.Textbox, new() {Name = "Username"}).FillAsync("PictureTest");

//To here
            await Page.GetByRole(AriaRole.Button,new() {Name = "Register"}).ClickAsync();

              //New lines,2
            //await Page.GetByRole(AriaRole.Link, new() {Name = "Register"}).ClickAsync();
            //await Expect(Page).ToHaveURLAsync(new Regex(".*/Identity/Account/Register"));
            //Till here, New line,2

            //Confirm account
            await Page.GetByRole(AriaRole.Link, new(){Name = "Click here to confirm your account"}).ClickAsync();

            //Log in

            await Page.GetByRole(AriaRole.Link, new() {Name = "Login"}).ClickAsync();

            //Corrected the AriaRole, here

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username/Email"}).FillAsync("picturetest@testmail.com");

            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true}).FillAsync("pAsSwOrD_123");
            //Till here
            
            await Page.GetByRole(AriaRole.Button, new(){Name = "Log in"}).ClickAsync();

            // Verify that we are on public observations

            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));

            //Enter description for observation
            string observationText= "I spotted a heron near IT-University of Copenhagen - Playwright test";

            await Page.Locator("#NewObservationText").FillAsync(observationText);

            //Select an animal
            await Page.Locator("#NewObservationTaxonId").SelectOptionAsync(new SelectOptionValue{Label = "Heron"});

            //Prepare a small valid PNG image in memory
            byte[] imageBytes;

            using (var image = new Image<Rgba32>(100, 100, new Rgba32(0, 128, 0, 255)))
            using (var stream = new MemoryStream())
            {
                await image.SaveAsPngAsync(stream);
                imageBytes = stream.ToArray();
            }
            
            /* = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADU1EQVR4nGP4z8DwHwAFAAH/iZk9HQAAAABJRU5ErkJggg=="
            );*/
           
           /* {
                0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,
                0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,
                0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,
                0x08, 0x02,0x00,0x00,0x00,0x90,0x77,0x53,
                0xDE,0x00,0x00,0x00,0x0D,0x49,0x44,0x41,
                0x54,0x78,0x9C,0x63,0xF8,0xCF,0xC0,0x00,
                0x00,0x03,0x01,0x01,0x00,0xC9,0xFE,0x92,
                0xEF,0x00,0x00,0x00,0x00,0x49,0x45,0x4E,
                0x44,0xAE,0x42,0x60,0x82

            };*/

            //Upload the picture
            await Page.Locator("#IMAGE").SetInputFilesAsync(new FilePayload{Name = "heron.png", MimeType="image/png", Buffer= imageBytes});

            //Select image license
            await Page.Locator("#LICENCE").SelectOptionAsync(new SelectOptionValue{Label = "CC BY"});
            
            var imageResponses = new List<Task<string>>();

            Page.Response += (_,response) =>
            {
                if(response.Url.Contains("/Image/GetImage"))
                {
                    imageResponses.Add(GetImageResponseInfoAsync(response));
                }
            };

            async Task<string> GetImageResponseInfoAsync(IResponse response)
            {
                var body = await response.BodyAsync();

                var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(body));

                return $"{response.Url} | HTTP {response.Status}, Bytes: {body.Length}, SHA256: {hash}";}

            await Page.GetByRole(AriaRole.Button, new() { Name = "Share"}).ClickAsync();

            //Verify that observation was created
            await Expect(Page).ToHaveURLAsync(new Regex(".*/obs"));

            Console.WriteLine("Current URL: " + Page.Url);

            Console.WriteLine("PAGE CONTENT:");
            Console.WriteLine(await Page.Locator("body").InnerTextAsync());

            await Page.ScreenshotAsync(new()
            {
                Path = "observation-after-submit.png", FullPage = true
            });

            var observation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText});

            await Expect(observation).ToHaveCountAsync(1);

            await Expect(observation).ToContainTextAsync("Licence: CC BY");

            var uploadedImage = observation.GetByAltText("Observation image");

 var imageInfo = await uploadedImage.EvaluateAsync<string>(
                @"async img => {
                const result = {
                url: img.src,
                complete: img.complete,
                naturalWidth: img.naturalWidth,
                naturalHeight: img.naturalHeight};
                
                try {
                    await img.decode();
                    result.elementDecode = 'SUCCESS';
                } catch (e){
                result.elementDecode = 'FAILED: ' + e.message;
                }

                try {
                const response = await fetch(img.src);
                const blob = await response.blob();
                
                result.status = response.status;
                result.contentType= response.headers.get('content-type');
                result.bytes = blob.size;

                const bitmap = await createImageBitmap(blob);
                result.blobDecode = 'SUCCESS: ' +
                bitmap.width + 'x' + bitmap.height;
                bitmap.close();
                }

                catch(e){
                result.blobDecode = 'FAILED: ' + e.message;
                }

                return JSON.stringify(result);
                }"
            );

            Console.WriteLine("IMAGE DIAGNOSTICS: " + imageInfo);

            var responseResults = await Task.WhenAll(imageResponses);

            Console.WriteLine("IMAGE HTTP RESPONSES: ");

            foreach (var response in responseResults)
            {
                Console.WriteLine(response);
            }

            await Expect(uploadedImage).ToBeVisibleAsync();

            int imageWidth = await uploadedImage.EvaluateAsync<int>("img => img.naturalWidth");

            Assert.That(imageWidth, Is.GreaterThan(0), "The uploaded image should load successfully.");
            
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




