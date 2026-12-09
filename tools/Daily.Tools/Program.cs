using Npgsql;

const int WorkFactor = 11;

if (args.Length == 0)
{
    Console.WriteLine("commands:");
    Console.WriteLine("  hash <password>");
    Console.WriteLine("  set-password <login> <password>");
    Console.WriteLine("  create-user <login> <password>");
    Console.WriteLine();
    Console.WriteLine("connection string is read from DAILY_CONNECTION");

    return 1;
}

var command = args[0];

switch (command)
{
    case "hash":
        if (args.Length < 2)
            return Fail("password is required");

        Console.WriteLine(BCrypt.Net.BCrypt.HashPassword(args[1], WorkFactor));

        return 0;

    case "set-password":
    case "create-user":
        if (args.Length < 3)
            return Fail("login and password are required");

        return await UpdateUserAsync(command == "create-user", args[1], args[2]);

    default:
        return Fail($"unknown command: {command}");
}

static int Fail(string message)
{
    Console.Error.WriteLine(message);

    return 1;
}

static async Task<int> UpdateUserAsync(bool create, string login, string password)
{
    var connectionString = Environment.GetEnvironmentVariable("DAILY_CONNECTION");

    if (string.IsNullOrWhiteSpace(connectionString))
        return Fail("DAILY_CONNECTION is not set");

    var hash = BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    if (create)
    {
        const string insertSql = """
                                 insert into main.users (id, login, password)
                                 values (gen_random_uuid(), @login, @password)
                                 returning id
                                 """;

        await using var insert = new NpgsqlCommand(insertSql, connection);
        insert.Parameters.AddWithValue("login", login);
        insert.Parameters.AddWithValue("password", hash);

        var id = await insert.ExecuteScalarAsync();

        Console.WriteLine($"user {login} created with id {id}");

        return 0;
    }

    const string updateSql = """
                             update main.users
                             set password = @password
                             where lower(login) = lower(@login)
                             returning id
                             """;

    await using var update = new NpgsqlCommand(updateSql, connection);
    update.Parameters.AddWithValue("login", login);
    update.Parameters.AddWithValue("password", hash);

    var updated = await update.ExecuteScalarAsync();

    if (updated is null)
        return Fail($"user {login} not found");

    Console.WriteLine($"password for {login} updated");

    return 0;
}
