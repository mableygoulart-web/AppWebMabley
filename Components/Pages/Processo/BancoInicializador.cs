using MySql.Data.MySqlClient;

namespace AppWebMabley.Components.Pages.Processo;

// Garante que o banco e a tabela existam ao iniciar a aplicação.
// Equivale a rodar banco_dados/script_banco_pds_app_web.sql (sem inserir dados de exemplo).
public static class BancoInicializador
{
    public static void Inicializar(string connectionString, ILogger logger)
    {
        try
        {
            var builder = new MySqlConnectionStringBuilder(connectionString);
            var nomeBanco = builder.Database;
            if (string.IsNullOrWhiteSpace(nomeBanco))
            {
                logger.LogError("A ConnectionString 'MySqlConnection' não define 'Database'.");
                return;
            }

            // 1) Conecta SEM o banco para poder criá-lo caso ainda não exista
            builder.Database = "";
            using (var conServidor = new MySqlConnection(builder.ConnectionString))
            {
                conServidor.Open();
                using var cmd = conServidor.CreateCommand();
                cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{nomeBanco.Replace("`", "")}`;";
                cmd.ExecuteNonQuery();
            }

            // 2) Conecta COM o banco e cria a tabela
            using var con = new MySqlConnection(connectionString);
            con.Open();
            using var cmdTabela = con.CreateCommand();
            cmdTabela.CommandText = @"
                CREATE TABLE IF NOT EXISTS processos (
                    id_pro          INT NOT NULL AUTO_INCREMENT,
                    numero_pro      VARCHAR(200) NOT NULL,
                    data_pro        DATE NULL,
                    interessado_pro VARCHAR(200) NOT NULL,
                    assunto_pro     VARCHAR(200) NOT NULL,
                    descricao_pro   TEXT NULL,
                    situacao_pro    VARCHAR(50) NOT NULL,
                    PRIMARY KEY (id_pro)
                );";
            cmdTabela.ExecuteNonQuery();

            logger.LogInformation("Banco '{Banco}' pronto.", nomeBanco);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Não foi possível preparar o banco MySQL. Verifique se o MySQL está rodando e se a ConnectionString (appsettings.json) está correta.");
        }
    }
}