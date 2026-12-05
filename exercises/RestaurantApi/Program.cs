using RestauranteAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("RestauranteDB");

builder.Services.AddScoped<IPlatoPrincipalRepository, PlatoPrincipalRepository>(provider =>
new PlatoPrincipalRepository(connectionString));

builder.Services.AddScoped<IBebidaRepository, BebidaRepository>(provider =>
new BebidaRepository(connectionString));

builder.Services.AddScoped<IPostreRepository, PostreRepository>(provider =>
new PostreRepository(connectionString));

builder.Services.AddScoped<IComboRepository, ComboRepository>(provider =>
new ComboRepository(connectionString));

builder.Services.AddScoped<IPedidoRepository, PedidoRepository>(provider =>
new PedidoRepository(connectionString));


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();