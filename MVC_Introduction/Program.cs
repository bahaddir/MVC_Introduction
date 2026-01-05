//model view controller
//controller: istekleri ilk karsilayan mekanizma 
//view: sayfalarin ait oldugu alan. (html)
//model: model classlarinin barindirildigi 

using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Models.Managers;

var builder = WebApplication.CreateBuilder(args);

//services 

builder.Services.AddMvc();

builder.Services.AddDbContext<DatabaseContexts>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);


var app =builder.Build();

//      /contact => iletisim sayfasi
//      /about => hakkinda sayfasi

//minimal request
/*
app.MapGet("/contact",()=>"iletisim");
app.MapGet("/about", () => "hakkimizda");
*/
//routing (rota)

app.UseRouting();
app.UseEndpoints(endpoints =>
{
    //proje ayaga kaldirildiginda varsayilan olarak home adinda bir controller ve bu controller
    //icerisinde Index adinda bir metot'a istek yonlendirilecek
    
    endpoints.MapDefaultControllerRoute();
    // Home/Index/id
});


//pipeline

app.Run();







