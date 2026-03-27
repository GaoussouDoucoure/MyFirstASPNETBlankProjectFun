var builder = WebApplication.CreateBuilder(args);

//Set up Services -> this is to tell .Net we're using MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

//since we're doing MVC and no longer static pages, there is no need for UseDefault...
/* app.UseDefaultFiles(); */  /*Without this line we would have to type what the file name
                         to the url. E.g. let's say we want to see the index.html,
                         clicking the link would not take us directly there because
                         it doesn't DEFAULT to it so we have to add /index.html to get
                         directed there. BUT THIS LINE SAVES FROM DOING THAT*/

app.UseHttpsRedirection(); /*This will redirect anyone who types the site name with
                            "htttp" to "https". E.g. htttp.local.com -> https.local.com*/

app.UseStaticFiles();   /*This lets us use static pages like index.html, but 
                         we have to create a folder called "wwwroot" and moved
                         the files inside to use.*/


app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",            //the default page we'll use
    pattern: "{controller=Home}/{action=Index}/{id?}" //same structure as in Views
    );


app.Run();              /* app.run() is usually the last thing we do let run */
