var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("SqlPassword", secret: true);

var sqlServer = builder.AddSqlServer("sql", password: sqlPassword).WithDataVolume();

var db = sqlServer.AddDatabase("WebAPIDB");

var redis = builder.AddRedis("redis");

var webAPI = builder.AddDotnetProject("WebAPI2", "../WebAPI2/WebAPI2.csproj")
    .WithReference(db)
    .WaitFor(db)
    .WithReference(redis)
    .WaitFor(redis);

webAPI.AddEFMigrations("webapi-migrations").RunDatabaseUpdateOnStart();

builder.Build().Run();
