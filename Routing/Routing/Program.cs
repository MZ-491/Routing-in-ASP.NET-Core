var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseRouting();

//                    Routing in ASP.NET Core

/*app.UseEndpoints(endpoint =>
{
    endpoint.Map("/Home",async(context) =>
    {
       await context.Response.WriteAsync("This is my Home Page");
    });
});

app.UseEndpoints(endpoint =>
{
    endpoint.MapGet("/Product",async(context) =>
    {
        await context.Response.WriteAsync("This is my Products Page");
    });
});

app.UseEndpoints(endpoint =>
{

    endpoint.MapPost("/Products",async(context) =>
    {
        await context.Response.WriteAsync("This is my Another products Page");
    });
});
*/


//                  Parameterized Routing in ASP.NET Core

app.UseEndpoints(endpoint =>
{
    endpoint.MapGet("/Products/{id = 2}", async(context) =>
    {
        var ID = Convert.ToInt32(context.Request.RouteValues["id"]);
        await context.Response.WriteAsync($"This is the Product with id {ID}");
    });
});


//                    OptionalRoute In ASP.NET Core
app.UseEndpoints(endpoint =>
{
    endpoint.MapGet("/Books/author/{authorname= Ghalib}/{bookid?}", async (context) =>
    {
        var AuthorName = Convert.ToString(context.Request.RouteValues["AuthorName"]);
        var BookId = context.Request.RouteValues["BookId"];
        if (BookId != null)
        {
            await context.Response.WriteAsync($"The Author of the Book is {AuthorName} and its id is {BookId}");
        }
        else
        {
            await context.Response.WriteAsync($"The author of these Books is {AuthorName} ");
        }
    });
});


app.Run();
