using FfmpegTester;
using log4net;
using Microsoft.AspNetCore.StaticFiles;

// start up the logging system
Log4NetFunctions.Start();

// create a logger
ILog _log = LogManager.GetLogger(typeof(Program));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDirectoryBrowser();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
//app.UseDirectoryBrowser();

app.UseStaticFiles(new StaticFileOptions()
{
    ContentTypeProvider = new FileExtensionContentTypeProvider(new Dictionary<string, string>
    {
        {
            ".m3u8",
            "vnd.apple.mpegURL"
        },
        {
            ".ts",
            "video/MP2T"
        },
        {
            ".mp4",
            "video/mp4"
        },
        {
            ".m4s",
            "video/mp4"
        },
        {
            ".mpd",
            "application/dash+xml"
        }
    })
});

app.UseRouting();

app.UseAuthorization();

app.Lifetime.ApplicationStopping.Register(() => ConnectToCamera.StopAll());

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
