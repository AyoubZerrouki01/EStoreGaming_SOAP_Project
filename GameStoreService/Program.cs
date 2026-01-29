using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 🔹 CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<GameStoreServiceImpl>();

    serviceBuilder.AddServiceEndpoint<GameStoreServiceImpl, IGameStoreService>(
        new BasicHttpBinding(),
        "/GameStoreService.svc"
    );

    // ⭐ Activation du WSDL
    var metadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    metadata.HttpGetEnabled = true;
    metadata.HttpsGetEnabled = true;
});

app.Run();
