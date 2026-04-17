var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("Redis")
    .WithRedisInsight() //Redis UI
    .WithLifetime(ContainerLifetime.Persistent);

var orderApi = builder
    .AddProject<Projects.Order_API>("OrderApi"); //Order API projesinin referansını ekliyoruz

var postgres = builder
    .AddPostgres("postgres")
    .WithPgAdmin() // PGAdmin UI
    .WithLifetime(ContainerLifetime.Persistent);

var db = postgres.
    AddDatabase("appdb"); //appdb adında bir veritabanı ekliyoruz

builder.AddProject<Projects.Customer_API>("customer-api")
    .WithReference(orderApi).WaitFor(orderApi) 
    .WithReference(db).WaitFor(db)
    .WithReference(redis).WaitFor(redis);


builder.Build().Run();