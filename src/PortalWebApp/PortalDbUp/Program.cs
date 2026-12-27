using System.Reflection;
using DbUp;

// In production the deploy script fetches the connection string from AWS Secrets Manager
// and passes it in via PORTAL_DB_CONNECTION. It is never stored in the repo.
var connectionString =
    args.FirstOrDefault() ?? Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("No connection string. Set PORTAL_DB_CONNECTION or pass it as argument 1.");
    return -1;
}

var upgrader = DeployChanges.To
    .PostgresqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
    .WithTransactionPerScript()      // each script is all-or-nothing
    .LogToConsole()
    .Build();

var result = upgrader.PerformUpgrade();

if (!result.Successful)
{
    Console.Error.WriteLine(result.Error);
    return -1;                       // non-zero => deploy stops BEFORE IIS is touched
}

Console.WriteLine("Database upgrade successful.");
return 0;
