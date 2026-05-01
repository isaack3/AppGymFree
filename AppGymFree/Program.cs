using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGymFree
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        
        [STAThread]
        static void Main()
        {
            
            WSAccesos.WS servicio = new WSAccesos.WS();
            try
            {
                MacAddress mac = new MacAddress();
                
                string res = "";
                RutUsuarioApp rut_app = new RutUsuarioApp();
                int usuario = rut_app.RutUsuarioAplicacion();
                String key = mac.GetMACAddress();


                GetConexion conexion = new GetConexion();
                

                res = servicio.acceso(usuario.ToString(), key);
                //MessageBox.Show(res.ToString());
                if (res == "1")
                {
                    SQLiteConnection Conn1 = conexion.ObtenerConexion();
                    SQLiteCommand Cmd1 = Conn1.CreateCommand();

                    Cmd1.CommandText = "UPDATE gym_apps SET GYM_ACCESO_VALIDO = 1 WHERE GYM_ACCESO_RUT = " + usuario + ";";
                    Cmd1.ExecuteNonQuery();
                }

                if (res == "0")
                {
                    SQLiteConnection Conn2 = conexion.ObtenerConexion();
                    SQLiteCommand Cmd2 = Conn2.CreateCommand();

                    Cmd2.CommandText = "UPDATE gym_apps SET GYM_ACCESO_VALIDO = 0 WHERE GYM_ACCESO_RUT = " + usuario + ";";
                    Cmd2.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                
            }


            ValidarApp valida_app = new ValidarApp();
            int retorno_validacion = valida_app.Valida_App();
            //MessageBox.Show(retorno_validacion.ToString());

            if (retorno_validacion == 1)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
            else
            {
                MessageBox.Show("Aplicación Desactivada", "Problemas de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
