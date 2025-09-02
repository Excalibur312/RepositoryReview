using Reviewer.WebAPI.Dtos;
using Reviewer.WebAPI.Validator;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/products", (ProductCreateDto request)=>
{
    ProductCreateValidator validator = new  ();

    ValidationResult result = validator.Validate(request);

    return result;
});

app.Run();
