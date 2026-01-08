
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafe_Managment_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
/*            using (SqlConnection connection = DBConnect.Connect())
            {
                string query = @"CREATE DATABASE DatabaseName;";
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                // command.ExecuteNonQuery();
            }*/
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Welcome());


        }
    }
}
