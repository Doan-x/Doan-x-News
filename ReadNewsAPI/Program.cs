using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData;
using ReadNewsAPI.AuthorizationHandlers;
using ReadNewsAPI.Infrastructure;
using ReadNewsAPI.Middleware;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

builder.Services.AddControllers().AddOData(otp => otp.Select().Filter().OrderBy().Expand().Count().SetMaxTop(1000));


builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        //var message = string.Join(" | ", context.ModelState.Values
        //           .SelectMany(v => v.Errors)
        //           .Select(e => e.ErrorMessage));

        return new BadRequestObjectResult(new ErrorResponse
        {
            Message = "Invalid data",
            Errors = [.. context.ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))]
        });
    };
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddPolicyAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

