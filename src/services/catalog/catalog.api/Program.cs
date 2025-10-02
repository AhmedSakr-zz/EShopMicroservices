

var builder = WebApplication.CreateBuilder(args);

//add services to the container

var app = builder.Build();

//add middleware to the container

app.Run();
