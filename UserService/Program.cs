using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Services CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata(); // ⭐ OBLIGATOIRE POUR WSDL

var app = builder.Build();

// 🔹 Middleware SOAP
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<UserServiceImpl>();

    serviceBuilder.AddServiceEndpoint<UserServiceImpl, IUserService>(
        new BasicHttpBinding(),
        "/UserService.svc"
    );

    // ⭐ Activation du WSDL
    var metadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    metadataBehavior.HttpGetEnabled = true;
    metadataBehavior.HttpsGetEnabled = true;
});

app.Run();
