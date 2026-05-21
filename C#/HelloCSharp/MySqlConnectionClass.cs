using MySql.Data.MySqlClient;

public class MySqlConnectionClass
{
    public static string ConnectionString =
        "server=localhost;port=3306;database=signupdb;uid=root;pwd=danpogi1;";

    public static MySqlConnection GetConnection()
    {
        return new MySqlConnection(ConnectionString);
    }
}