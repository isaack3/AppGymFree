using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGymFree
{
    class GetConexion
    {
        public SQLiteConnection ObtenerConexion()
        {
            SQLiteConnection Conn = new SQLiteConnection("Data Source=database.db; Version = 3;");

            try
            {
                Conn.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex);
            }
            return Conn;
        }
    }
}
