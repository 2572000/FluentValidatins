using FluentValidatins.Models;
using FluentValidatins.Validaters;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Http.Json;
using MiniValidation;
using System.Text.Json.Serialization;

namespace FluentValidatins
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            #region Controller API

            //builder.Services.AddControllers().AddJsonOptions(options =>
            //{
            //    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            //}); 
            #endregion

            #region MinimalApi

            builder.Services.Configure<JsonOptions>(options =>
            {
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            #endregion

            #region Fluent Validatins
            //Install backage : FluentValidation.AspNetCore

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();



            #endregion


            var app = builder.Build();

            app.MapPost("/api/Products", async (CreateProductRequest request, IValidator<CreateProductRequest> validator) =>
            {
                var result = await validator.ValidateAsync(request);
                if (!result.IsValid)
                {
                    return Results.ValidationProblem(result.Errors
                        .ToDictionary(x => x.PropertyName, x => new[] { x.ErrorMessage }));
                }

                return Results.Created($"/api/Products/{Guid.NewGuid()}", request);
            });


            //app.MapControllers();

            app.Run();
        }
    }
}
