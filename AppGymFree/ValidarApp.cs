using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGymFree
{
    class ValidarApp
    {

        public int Valida_App()
        {
            int valido = 0;

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn1 = conexion.ObtenerConexion();

            string CreateApps = "CREATE TABLE IF NOT EXISTS gym_apps(" +
                "GYM_ACCESO_ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, " +
                "GYM_ACCESO_RUT BIGINT DEFAULT 0, " +
                "GYM_ACCESO_MAC_ADDRESS VARCHAR(50) NULL, " +
                "GYM_ACCESO_VALIDO INT(1) DEFAULT 1" +
                ");";
            SQLiteCommand Cmd1 = Conn1.CreateCommand();
            Cmd1.CommandText = CreateApps;
            Cmd1.ExecuteNonQuery();
            Conn1.Close();



            RutUsuarioApp rut_app = new RutUsuarioApp();
            int rutApp = rut_app.RutUsuarioAplicacion();
            SQLiteConnection Conn2 = conexion.ObtenerConexion();

            string Query1 = "SELECT GYM_ACCESO_ID FROM gym_apps WHERE GYM_ACCESO_RUT = " + rutApp  + ";";
            SQLiteCommand Cmd2 = new SQLiteCommand(Query1, Conn2);
            SQLiteDataReader DataReader1 = Cmd2.ExecuteReader();
            if (!DataReader1.Read())
            {
                MacAddress mac_address = new MacAddress();
                String mac = mac_address.GetMACAddress();

                SQLiteCommand Cmd3 = Conn2.CreateCommand();
                Cmd3.CommandText = "INSERT INTO gym_apps(GYM_ACCESO_RUT, GYM_ACCESO_MAC_ADDRESS, GYM_ACCESO_VALIDO) VALUES (" + rutApp + ", '" + mac + "', 1);";
                Cmd3.ExecuteNonQuery();
            }
            DataReader1.Close();
            Conn2.Close();


            SQLiteConnection Conn3 = conexion.ObtenerConexion();
            string Query2 = "SELECT GYM_ACCESO_ID FROM gym_apps WHERE GYM_ACCESO_VALIDO = 1 AND GYM_ACCESO_RUT = " + rutApp + ";";
            SQLiteCommand Cmd4 = new SQLiteCommand(Query2, Conn3);
            SQLiteDataReader DataReader2 = Cmd4.ExecuteReader();
            while (DataReader2.Read())
            {
                valido = 1;
            }
            DataReader2.Close();
            Conn3.Close();

            return valido;
        }
    }
}
