using System;
using MySql.Data.MySqlClient;
using System.Windows;

namespace GestionDeLivraison
{
    internal class BdConnection  
    {

        public void Connection()
        {
            String connectionString = "server = localhost; Port = 3306; user = root; database = bd; password = ";
            using(MysqlConnection connection = new MysqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.show("La connection a réussi !");
                }

                catch(Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message);
                }
                connection.Close();
            }
        }
    }
}
