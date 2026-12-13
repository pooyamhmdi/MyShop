using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Exceptions;
using OnlineShop.Application;
using OnlineShop.Infrastracture;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddApplication();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(
    builder.Configuration);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var consumesMultipart = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<ConsumesAttribute>()
            .Any(attribute => attribute.ContentTypes.Contains("multipart/form-data"));

        if (consumesMultipart && operation.RequestBody is not null)
        {
            var content = operation.RequestBody.Content;

            if (content.TryGetValue("application/x-www-form-urlencoded", out var formContent))
            {
                content.Remove("application/x-www-form-urlencoded");
                content["multipart/form-data"] = formContent;
            }
        }

        return Task.CompletedTask;
    });
});


builder.Services.AddControllers();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "MyShop API V1");
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.MapControllers();

app.Run();

