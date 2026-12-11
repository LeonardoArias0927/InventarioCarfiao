namespace Finanzauto.Plaza.API.Configuration
{
    // Lee un archivo .env (CLAVE=valor, "__" separa secciones) como fuente de configuración
    public static class DotEnvConfiguration
    {
        public static IConfigurationBuilder AddDotEnvFile(this IConfigurationBuilder builder, string path)
        {
            if (!File.Exists(path)) return builder;

            return builder.AddInMemoryCollection(File.ReadAllLines(path)
                .Select(l => l.Trim())
                .Where(l => !l.StartsWith('#') && l.Contains('='))
                .Select(l => l.Split('=', 2)) // 2: el valor (base64) puede traer '='
                .ToDictionary(p => p[0].Trim().Replace("__", ":"), p => (string?)p[1].Trim().Trim('"')));
        }
    }
}
