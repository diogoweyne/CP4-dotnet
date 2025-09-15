using GeoMasterAPI.Services; 

var builder = WebApplication.CreateBuilder(args);

// services to the container
builder.Services.AddControllers();

//calculadora
builder.Services.AddScoped<ICalculadoraService, CalculadoraService>();

//swagger/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//http request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
