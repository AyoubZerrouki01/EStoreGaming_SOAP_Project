using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using JeuService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<JeuServiceImpl>();

    serviceBuilder.AddServiceEndpoint<JeuServiceImpl, IJeuService>(
        new BasicHttpBinding(),
        "/JeuService.svc"
    );
});

var metadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
metadata.HttpGetEnabled = true;
metadata.HttpsGetEnabled = true;

app.Run();
