using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGymFree
{
    class SelectDataBD
    {

        public int valida_usuario_existente(Int32 rut_socio)
        {
            Int32 retorno_socio = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_ID " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_RUT = " + rut_socio + ";";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                retorno_socio = Convert.ToInt32(DataReader["GYM_USUARIO_ID"]);
            }
            DataReader.Close();
            Conn.Close();

            return retorno_socio;
        }



        public int busca_rut_existente(Int32 rut_socio, Int32 id_usuario)
        {
            Int32 retorno_socio = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_ID " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_RUT = " + rut_socio + " " +
                "AND GYM_USUARIO_ID <> " + id_usuario + ";";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                retorno_socio = Convert.ToInt32(DataReader["GYM_USUARIO_ID"]);
            }
            DataReader.Close();
            Conn.Close();

            return retorno_socio;
        }




        public int total_socios_activos()
        {
            Int32 socios_activos = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "COUNT(GYM_USUARIO_ID) AS CUANTOS " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ACTIVO = 1;";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                socios_activos = Convert.ToInt32(DataReader["CUANTOS"]);
            }
            DataReader.Close();
            Conn.Close();

            return socios_activos;
        }



        public int total_socios_inactivos()
        {
            Int32 socios_inactivos = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "COUNT(GYM_USUARIO_ID) AS CUANTOS " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ACTIVO = 0;";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                socios_inactivos = Convert.ToInt32(DataReader["CUANTOS"]);
            }
            DataReader.Close();
            Conn.Close();

            return socios_inactivos;
        }



        public int total_socios_fecha_vencidos()
        {
            Int32 socios_vencidos = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "COUNT(GYM_USUARIO_ID) AS CUANTOS " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ACTIVO = 1 " +
                "AND CAST(JulianDay(Date('now', 'localtime')) - JulianDay(GYM_USUARIO_FECHA_VENCIMIENTO_PAGO) AS DIFERENCIA)>0;";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                socios_vencidos = Convert.ToInt32(DataReader["CUANTOS"]);
            }
            DataReader.Close();
            Conn.Close();

            return socios_vencidos;
        }




        public int fecha_vencidida(Int32 pago_id)
        {
            Int32 pago_vencido = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_PAGO_ID AS CUANTOS " +
                "FROM gym_pagos " +
                "WHERE CAST(JulianDay(Date('now', 'localtime', '-1 Day')) - JulianDay(GYM_PAGO_FECHA) AS DIFERENCIA)>0 " +
                "AND GYM_PAGO_ID = " + pago_id + ";";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                pago_vencido = Convert.ToInt32(DataReader["CUANTOS"]);
            }
            DataReader.Close();
            Conn.Close();

            return pago_vencido;
        }





        public Int32 cambia_mediciones(Int32 usuario_id, String peso, String estatura, String imc, String grasa_corporal, String bicipital, String tricipital, String subescapular, String Suprailiaco, String muslo, String abdominal, String pecho, String axilar, String pierna)
        {
            Int32 datos_modificados = 0;

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_ESTATURA, " +
                "GYM_USUARIO_PESO, " +
                "GYM_USUARIO_IMC, " +
                "GYM_USUARIO_GRASA_CORPORAL, " +
                "GYM_USUARIO_PLIEGUE_BICIPITAL, " +
                "GYM_USUARIO_PLIEGUE_TRICIPITAL, " +
                "GYM_USUARIO_PLIEGUE_SUBESCAPULAR , " +
                "GYM_USUARIO_PLIEGUE_SUPRAILIACO, " +
                "GYM_USUARIO_PLIEGUE_MUSLO, " +
                "GYM_USUARIO_PLIEGUE_ABDOMINAL, " +
                "GYM_USUARIO_PLIEGUE_PECHO, " +
                "GYM_USUARIO_PLIEGUE_AXILAR, " +
                "GYM_USUARIO_PLIEGUE_PIERNA " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ID = " + usuario_id + ";";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                if (DataReader["GYM_USUARIO_ESTATURA"].ToString() != estatura) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_ESTATURA: " + DataReader["GYM_USUARIO_ESTATURA"].ToString()  + "estatura: " + estatura);

                if (DataReader["GYM_USUARIO_PESO"].ToString() != peso) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PESO: " + DataReader["GYM_USUARIO_PESO"].ToString() + " peso: " + peso);

                if (DataReader["GYM_USUARIO_IMC"].ToString() != imc) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_IMC: " + DataReader["GYM_USUARIO_IMC"].ToString() + " imc: " + imc);

                if (DataReader["GYM_USUARIO_GRASA_CORPORAL"].ToString() != grasa_corporal) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_GRASA_CORPORAL: " + DataReader["GYM_USUARIO_GRASA_CORPORAL"].ToString() + " grasa_corporal: " + grasa_corporal);

                if (DataReader["GYM_USUARIO_PLIEGUE_BICIPITAL"].ToString() != bicipital) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_BICIPITAL: " + DataReader["GYM_USUARIO_PLIEGUE_BICIPITAL"].ToString() + " bicipital: " + bicipital);

                if (DataReader["GYM_USUARIO_PLIEGUE_TRICIPITAL"].ToString() != tricipital) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_TRICIPITAL: " + DataReader["GYM_USUARIO_PLIEGUE_TRICIPITAL"].ToString() + " tricipital: " + tricipital);

                if (DataReader["GYM_USUARIO_PLIEGUE_SUBESCAPULAR"].ToString() != subescapular) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_SUBESCAPULAR: " + DataReader["GYM_USUARIO_PLIEGUE_SUBESCAPULAR"].ToString() + " subescapular: " + subescapular);

                if (DataReader["GYM_USUARIO_PLIEGUE_SUPRAILIACO"].ToString() != Suprailiaco) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_SUPRAILIACO: " + DataReader["GYM_USUARIO_PLIEGUE_SUPRAILIACO"].ToString() + " Suprailiaco: " + Suprailiaco);

                if (DataReader["GYM_USUARIO_PLIEGUE_MUSLO"].ToString() != muslo) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_MUSLO: " + DataReader["GYM_USUARIO_PLIEGUE_MUSLO"].ToString() + " muslo: " + muslo);

                if (DataReader["GYM_USUARIO_PLIEGUE_ABDOMINAL"].ToString() != abdominal) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_ABDOMINAL: " + DataReader["GYM_USUARIO_PLIEGUE_ABDOMINAL"].ToString() + " abdominal: " + abdominal);

                if (DataReader["GYM_USUARIO_PLIEGUE_PECHO"].ToString() != pecho) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_PECHO: " + DataReader["GYM_USUARIO_PLIEGUE_PECHO"].ToString() + " pecho: " + pecho);

                if (DataReader["GYM_USUARIO_PLIEGUE_AXILAR"].ToString() != axilar) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_AXILAR: " + DataReader["GYM_USUARIO_PLIEGUE_AXILAR"].ToString() + " axilar: " + axilar);

                if (DataReader["GYM_USUARIO_PLIEGUE_PIERNA"].ToString() != pierna) { datos_modificados = 1; }
                //MessageBox.Show("GYM_USUARIO_PLIEGUE_PIERNA: " + DataReader["GYM_USUARIO_PLIEGUE_PIERNA"].ToString() + " pierna: " + pierna);
            };
            DataReader.Close();
            Conn.Close();

            return datos_modificados;
        }



        public void eliminar_mediciones(Int32 usuario_id)
        {
            Int32 tengo_mediciones = 0;
            GetConexion conexion = new GetConexion();

            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_MEDICION_ID " +
                "FROM gym_mediciones " +
                "WHERE GYM_MEDICION_USUARIO_ID = " + usuario_id + ";";
            SQLiteCommand CmdP = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = CmdP.ExecuteReader();
            while (DataReader.Read())
            {
                tengo_mediciones = 1;
            }
            DataReader.Close();
            Conn.Close();

            if (tengo_mediciones == 1)
            {
                Conn.Open();

                SQLiteCommand Cmd = Conn.CreateCommand();
                Cmd.CommandText = "DELETE FROM gym_mediciones WHERE GYM_MEDICION_USUARIO_ID = " + usuario_id + ";";
                Cmd.ExecuteNonQuery();

                Conn.Close();
            }
        }


        public void eliminar_pagos(Int32 usuario_id)
        {
            Int32 tengo_pagos = 0;
            GetConexion conexion = new GetConexion();

            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_PAGO_ID " +
                "FROM gym_pagos " +
                "WHERE GYM_PAGO_USUARIO_ID = " + usuario_id + ";";
            SQLiteCommand CmdP = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = CmdP.ExecuteReader();
            while (DataReader.Read())
            {
                tengo_pagos = 1;
            }
            DataReader.Close();
            Conn.Close();

            if(tengo_pagos == 1)
            {
                Conn.Open();

                SQLiteCommand Cmd = Conn.CreateCommand();
                Cmd.CommandText = "DELETE FROM gym_pagos WHERE GYM_PAGO_USUARIO_ID = " + usuario_id + ";";
                Cmd.ExecuteNonQuery();

                Conn.Close();
            }
        }


        public void eliminar_usuarios(Int32 usuario_id)
        {
            Int32 tengo_usuarios = 0;
            GetConexion conexion = new GetConexion();

            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_ID " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ID = " + usuario_id + ";";
            SQLiteCommand CmdP = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = CmdP.ExecuteReader();
            while (DataReader.Read())
            {
                tengo_usuarios = 1;
            }
            DataReader.Close();
            Conn.Close();

            if (tengo_usuarios == 1)
            {
                Conn.Open();

                SQLiteCommand Cmd = Conn.CreateCommand();
                Cmd.CommandText = "DELETE FROM gym_usuarios WHERE GYM_USUARIO_ID = " + usuario_id + ";";
                Cmd.ExecuteNonQuery();

                Conn.Close();
            }
        }




        public void eliminar_fotografia(Int32 fotografia_id)
        {
            Int32 tengo_fotografias = 0;
            GetConexion conexion = new GetConexion();

            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_FOTOGRAFIA_ID, " +
                "GYM_FOTOGRAFIA_USUARIO_ID, " +
                "GYM_FOTOGRAFIA_DIRECTORIO " +
                "FROM gym_fotografias " +
                "WHERE GYM_FOTOGRAFIA_ID = " + fotografia_id + ";";
            SQLiteCommand CmdF = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = CmdF.ExecuteReader();
            while (DataReader.Read())
            {
                if (DataReader["GYM_FOTOGRAFIA_DIRECTORIO"].ToString().Length > 0)
                {
                    string root = @"" + DataReader["GYM_FOTOGRAFIA_DIRECTORIO"].ToString();
                    try
                    {
                        if (Directory.Exists(root))
                        {
                            Directory.Delete(root, true);
                            tengo_fotografias = 1;
                        }
                        else
                        {
                            tengo_fotografias = 1;
                        }
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Favor volver a intentar más tarde", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        tengo_fotografias = 0;
                    }
                }
            }
            DataReader.Close();
            Conn.Close();

            if (tengo_fotografias == 1)
            {
                Conn.Open();

                SQLiteCommand Cmd = Conn.CreateCommand();
                Cmd.CommandText = "DELETE FROM gym_fotografias WHERE GYM_FOTOGRAFIA_ID = " + fotografia_id + ";";
                Cmd.ExecuteNonQuery();

                Conn.Close();

                MessageBox.Show("Fotografía ha sido eliminada correctamente.", "Eliminación de Fotografía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }





        public Int32 cambia_actividad(Int32 actividad, Int32 usuario_id)
        {
            Int32 cambia_actividad = 0;
            GetConexion conexion = new GetConexion();

            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_ID, " +
                "GYM_USUARIO_ACTIVO " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ID = " + usuario_id + ";";
            SQLiteCommand CmdF = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = CmdF.ExecuteReader();
            while (DataReader.Read())
            {
                if (Convert.ToInt32(DataReader["GYM_USUARIO_ACTIVO"]) != actividad)
                {
                    if (actividad == 1)
                    {
                        cambia_actividad = 1;
                    }

                    if (actividad == 0)
                    {
                        cambia_actividad = 2;
                    }
                }
            }
            DataReader.Close();
            Conn.Close();

            return cambia_actividad;
        }




        //public void eliminar_todas_fotografia(Int32 usuario_id)
        //{
        //    Int32 tengo_fotografias = 0;
        //    GetConexion conexion = new GetConexion();

        //    SQLiteConnection Conn = conexion.ObtenerConexion();

        //    string Query = "SELECT " +
        //        "GYM_FOTOGRAFIA_ID, " +
        //        "GYM_FOTOGRAFIA_USUARIO_ID, " +
        //        "GYM_FOTOGRAFIA_DIRECTORIO, " +
        //        "GYM_USUARIO_NOMBRE_FOTO_PERFIL " +
        //        "FROM (gym_fotografias INNER JOIN gym_usuarios ON GYM_USUARIO_ID = GYM_FOTOGRAFIA_USUARIO_ID)" +
        //        "WHERE GYM_FOTOGRAFIA_USUARIO_ID = " + usuario_id + ";";
        //    SQLiteCommand CmdF = new SQLiteCommand(Query, Conn);
        //    SQLiteDataReader DataReader = CmdF.ExecuteReader();
        //    while (DataReader.Read())
        //    {
        //        if (DataReader["GYM_FOTOGRAFIA_DIRECTORIO"].ToString().Length > 0)
        //        {
        //            try
        //            {
        //                if (Directory.Exists(DataReader["GYM_FOTOGRAFIA_DIRECTORIO"].ToString()))
        //                {
        //                    Directory.Delete(DataReader["GYM_FOTOGRAFIA_DIRECTORIO"].ToString(), true);
        //                    tengo_fotografias = 1;
        //                }
        //            }
        //            catch (Exception)
        //            {
        //                MessageBox.Show("Favor volver a intentar más tarde", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                tengo_fotografias = 0;
        //            }
        //        }
        //    }
        //    DataReader.Close();
        //    Conn.Close();

        //    if (tengo_fotografias == 1)
        //    {
        //        Conn.Open();
        //        SQLiteCommand Cmd = Conn.CreateCommand();
        //        Cmd.CommandText = "DELETE FROM gym_fotografias WHERE GYM_FOTOGRAFIA_USUARIO_ID = " + usuario_id + ";";
        //        Cmd.ExecuteNonQuery();
        //        Conn.Close();
        //    }
        //}
    }
}
