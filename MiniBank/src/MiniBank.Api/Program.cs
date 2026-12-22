using MiniBank.Api.Infrastructure;
using MiniBank.Api.Services;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.Features.Accounts;
using MiniBank.Application.Features.Beneficiaries;
using MiniBank.Application.Features.Customers;
using MiniBank.Application.Features.Transactions;
using MiniBank.Application.Features.Transfers;
using MiniBank.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddScoped<RegisterCustomerHandler>();
builder.Services.AddScoped<AuthenticateCustomerHandler>();
builder.Services.AddScoped<GetMyCustomerProfileHandler>();
builder.Services.AddScoped<OpenAccountHandler>();
builder.Services.AddScoped<GetAccountHandler>();
builder.Services.AddScoped<ListAccountsHandler>();
builder.Services.AddScoped<FreezeAccountHandler>();
builder.Services.AddScoped<UnfreezeAccountHandler>();
builder.Services.AddScoped<CloseAccountHandler>();
builder.Services.AddScoped<DepositHandler>();
builder.Services.AddScoped<WithdrawHandler>();
builder.Services.AddScoped<GetAccountTransactionsHandler>();
builder.Services.AddScoped<CreateTransferHandler>();
builder.Services.AddScoped<GetTransferHandler>();
builder.Services.AddScoped<ListTransfersHandler>();
builder.Services.AddScoped<AddBeneficiaryHandler>();
builder.Services.AddScoped<ListBeneficiariesHandler>();
builder.Services.AddScoped<DeactivateBeneficiaryHandler>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
