# Paquetes instaladas 

```bash
EntityFrameworkCore.CreatedUpdatedDate
```

```bash
Microsoft.EntityFrameworkCore.Relational.Design
```

```bash
Microsoft.EntityFrameworkCore.Relational
```

```bash
Microsoft.EntityFrameworkCore
```

```bash
MySql.EntityFrameworkCore
```

```bash
Swashbuckle.AspNetCore
```  
---

## En el archivo launchSettings.json

```bash
"launchBrowser": true,
"launchUrl": "swagger",
```

## En el archivo Program.cs

Agrega los servicios Swagger en la configuración de servicios:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

Habilita el middleware de Swagger en el pipeline HTTP, preferentemente solo en entorno de desarrollo

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Finalmente el archivo Program.cs 

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // agregar esto
builder.Services.AddSwaggerGen(); // agregar esto

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
```


















