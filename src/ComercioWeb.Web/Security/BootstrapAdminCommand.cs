using Microsoft.Extensions.Options;

namespace ComercioWeb.Web.Security;

public sealed class BootstrapAdminCommand(
    IServiceScopeFactory scopeFactory,
    IOptions<BootstrapAdminOptions> adminOptions)
{
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.Error.WriteLine("El comando requiere una consola interactiva para ocultar la contraseña.");
            return 2;
        }

        string password = ReadPassword("Contraseña del administrador: ");
        string confirmation = ReadPassword("Confirma la contraseña: ");
        if (!string.Equals(password, confirmation, StringComparison.Ordinal))
        {
            Console.Error.WriteLine("Las contraseñas no coinciden.");
            return 2;
        }

        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        IdentitySeeder seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
        bool created = await seeder.CreateAdministratorAsync(password, cancellationToken);
        string email = adminOptions.Value.Email;
        Console.WriteLine(created
            ? $"Administrador creado: {email}"
            : $"El administrador ya existe; no se modificó su contraseña: {email}");
        return 0;
    }

    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        List<char> characters = [];
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return new string(characters.ToArray());
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (characters.Count > 0)
                {
                    characters.RemoveAt(characters.Count - 1);
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                characters.Add(key.KeyChar);
            }
        }
    }
}
