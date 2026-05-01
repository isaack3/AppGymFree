using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGymFree
{
    class CrearDirectorios
    {
        public string Crear_Directorios_Fotografia( string rut_usuario, string nombre_usuario, string fechador )
        {
            string path = @"f_"+ rut_usuario + "_" + nombre_usuario + "_" + fechador;

            try
            {
                if (Directory.Exists(path))
                {
                    Console.WriteLine("Directorio ya existe");
                    return path;
                }

                // Try to create the directory.
                DirectoryInfo di = Directory.CreateDirectory(path);
                Console.WriteLine("Directorio fue creado {0}.", Directory.GetCreationTime(path));
                return path;
            }
            catch (Exception e)
            {
                Console.WriteLine("Directorio no pudo ser creado: {0}", e.ToString());
                return path;
            }
            finally { }
        }
    }
}
