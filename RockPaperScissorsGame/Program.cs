using Microsoft.Extensions.AI;
using OpenAI;
using RockPaperScissorsGame.Service;
using RockPaperScissorsGame.Stores;
using System.ClientModel;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("ApiKey not found");
var model = builder.Configuration["Gemini:Model"] ?? throw new InvalidOperationException("Model not found");

var openAiClient = new OpenAIClient(
    new ApiKeyCredential(apiKey),
    new OpenAIClientOptions
    {
        Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/")
    });


// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<IHelpService, HelpService>();
builder.Services.AddSingleton<IHmacService, HmacService>();
builder.Services.AddSingleton<IGameRoundStore, GameRoundStore>();
builder.Services.AddSingleton<ISettingsStore, SettingsStore>();
builder.Services.AddSingleton<IChatClient>(
    new ChatClientBuilder(openAiClient.GetChatClient(model).AsIChatClient())
        .UseFunctionInvocation()
        .Build());
var app = builder.Build();

var chat = app.Services.GetRequiredService<IChatClient>();
try
{
    var reply = await chat.GetResponseAsync("Скажи привет");
    Console.WriteLine("Ответ модели: " + reply.Text);
}
catch (System.ClientModel.ClientResultException ex)
{
    Console.WriteLine("Ex: " + ex.GetRawResponse()?.Content.ToString());
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
