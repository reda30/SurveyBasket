
using Hangfire;
using HangfireBasicAuthenticationFilter;
using Serilog;
using SurveyBasket.Api;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependecies(builder.Configuration);

builder.Services.AddDistributedMemoryCache();

builder.Host.UseSerilog((context, congiguration) =>
    congiguration.ReadFrom.Configuration(context.Configuration)
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSerilogRequestLogging();

app.UseHttpsRedirection();
app.UseHangfireDashboard("/jobs",new DashboardOptions
{
    Authorization = [
       new HangfireCustomBasicAuthenticationFilter
       {
           User = app.Configuration.GetValue<string>("HangfireSettings:username"),
           Pass = app.Configuration.GetValue<string>("HangfireSettings:password")
       }
       ],
    DashboardTitle="SurveyBasket Jobs"
});
var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using var scope = scopeFactory.CreateScope();
var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

RecurringJob.AddOrUpdate("SendNewPollsNotification", () => notificationService.SendNewPollsNotification(null), Cron.Daily);

app.UseCors();

app.UseAuthorization();


app.MapControllers();

app.UseExceptionHandler();

app.MapHealthChecks("health");
app.Run();
