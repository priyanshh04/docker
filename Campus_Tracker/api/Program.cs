var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

TaskCard[] tasks =
[
    new(1, "Revise C# loops", false),
    new(2, "Practise SQL joins", true),
    new(3, "Prepare the demo", false)
];

app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));
app.MapGet("/api/tasks", () =>
    Results.Ok(tasks));

app.Run();

record TaskCard(int Id, string Title, bool IsDone);
