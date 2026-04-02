var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.OneBitNews_Article_Api>("article");

builder.AddProject<Projects.OneBitNews_Notification_Api>("notification");

builder.AddProject<Projects.OneBitGateway>("onebitgateway");

builder.Build().Run();
