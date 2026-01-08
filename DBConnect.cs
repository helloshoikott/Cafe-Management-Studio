using System.Data.SqlClient;

public static class DBConnect
{
    public static string loggedinusername;
    public static string loggedinuserrole;
    private static readonly string ConnectionString =
        @"Data Source=HELLOSHOIKOT\SQLEXPRESS01;
          Initial Catalog=cmsystem;
          Integrated Security=True;
          Encrypt=False;";

    public static SqlConnection Connect()
    {
        return new SqlConnection(ConnectionString);
    }
}
