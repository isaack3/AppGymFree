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
    class GetFileProfile
    {

        public string get_FileProfile(Int32 Usuario_id, SQLiteConnection Conn)
        {
            String File_Profile = "";
            Conn.Open();
            string Query = "SELECT GYM_USUARIO_NOMBRE_FOTO_PERFIL FROM gym_usuarios WHERE GYM_USUARIO_ID = " + Usuario_id + ";";
            SQLiteCommand Cmd1 = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd1.ExecuteReader();
            while (DataReader.Read())
            {
                File_Profile = DataReader["GYM_USUARIO_NOMBRE_FOTO_PERFIL"].ToString();
            }
            DataReader.Close();
            Conn.Close();
            return File_Profile;
        }


        public Int32 revisar_si_asignacion_fotografia(Int32 Usuario_id, string archivo, SQLiteConnection Conn)
        {
            Int32 archivo_esta_asignado = 0;
            Conn.Open();
            string Query = "SELECT GYM_USUARIO_NOMBRE_FOTO_PERFIL FROM gym_usuarios WHERE GYM_USUARIO_ID <> " + Usuario_id + ";";
            SQLiteCommand Cmd1 = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd1.ExecuteReader();
            while (DataReader.Read())
            {
                if (DataReader["GYM_USUARIO_NOMBRE_FOTO_PERFIL"].ToString() == archivo)
                {
                    archivo_esta_asignado = 1;
                }
            }
            DataReader.Close();
            Conn.Close();
            return archivo_esta_asignado;
        }




        public int ReplaceFile(string FileToMoveAndDelete, string FileToReplace, string BackupOfFileToReplace)
        {
            int funciona = 0;

            try
            {
                File.Replace(FileToMoveAndDelete, FileToReplace, BackupOfFileToReplace, false);
                funciona = 1;
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo reemplazar la fotografía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return funciona;
        }



        public int CopyFile(string archivo, string destino)
        {
            int funciona = 0;

            try
            {
                File.Copy(archivo, destino, true);
                funciona = 1;
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo subir la fotografía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return funciona;
        }

    }
}
