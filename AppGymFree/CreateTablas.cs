using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGymFree
{
    class CreateTablas
    {
        public SQLiteConnection CrearTablas(SQLiteConnection Conn)
        {
            Conn.Open();

            string CreateUsuarios = "CREATE TABLE IF NOT EXISTS gym_usuarios(" +
                "GYM_USUARIO_ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, " +
                "GYM_USUARIO_RUT BIGINT DEFAULT 0, " +
                "GYM_USUARIO_NOMBRES VARCHAR(100) NULL, " +
                "GYM_USUARIO_APELLIDO_PATERNO VARCHAR(25) NULL, " +
                "GYM_USUARIO_APELLIDO_MATERNO VARCHAR(25) NULL, " +
                "GYM_USUARIO_EDAD INT(3) DEFAULT 0, " +
                "GYM_USUARIO_SEXO VARCHAR(1) NULL, " +
                "GYM_USUARIO_FONO_CELULAR VARCHAR(15) NULL, " +
                "GYM_USUARIO_FONO_FIJO VARCHAR(15) NULL, " +
                "GYM_USUARIO_EMAIL VARCHAR(50) NULL, " +
                "GYM_USUARIO_DIRECCION_PARTICULAR VARCHAR(100) NULL, " +
                "GYM_USUARIO_NOMBRE_FOTO_PERFIL TEXT NULL, " +
                "GYM_USUARIO_DIRECTORIO_FOTO_PERFIL TEXT NULL, " +
                "GYM_USUARIO_FECHA_CREACION_USUARIO_AUTOMATICO DATETIME NULL, " +
                "GYM_USUARIO_FECHA_INGRESO DATETIME NULL, " +
                "GYM_USUARIO_FECHA_ACTIVIDAD DATETIME NULL, " +
                "GYM_USUARIO_FECHA_INACTIVIDAD DATETIME NULL, " +
                "GYM_USUARIO_ACTIVO INT(1) DEFAULT 1,  " +
                "GYM_USUARIO_FECHA_CONCRETADO_PAGO DATETIME NULL, " +
                "GYM_USUARIO_FECHA_VENCIMIENTO_PAGO DATETIME NULL, " +
                "GYM_USUARIO_MONTO_PAGO BIGINT DEFAULT 0, " +
                "GYM_USUARIO_ESTATURA VARCHAR(5) NULL, " +
                "GYM_USUARIO_PESO VARCHAR(5) NULL, " +
                "GYM_USUARIO_IMC VARCHAR(5) NULL, " +
                "GYM_USUARIO_GRASA_CORPORAL VARCHAR(5) NULL, " +
                "GYM_USUARIO_GRASA_MAGRA VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_BICIPITAL VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_TRICIPITAL VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_SUBESCAPULAR VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_SUPRAILIACO VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_MUSLO VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_ABDOMINAL VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_PECHO VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_AXILAR VARCHAR(5) NULL, " +
                "GYM_USUARIO_PLIEGUE_PIERNA VARCHAR(5) NULL, " +
                "GYM_USUARIO_FECHA_MEDICIONES DATETIME NULL" +
                ");";
            SQLiteCommand CmdUsuarios = Conn.CreateCommand();
            CmdUsuarios.CommandText = CreateUsuarios;
            CmdUsuarios.ExecuteNonQuery();

            string CreatePagos = "CREATE TABLE IF NOT EXISTS gym_pagos(" +
                "GYM_PAGO_ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, " +
                "GYM_PAGO_USUARIO_ID BIGINT DEFAULT 0, " +
                "GYM_PAGO_FECHA DATETIME NULL, " +
                "GYM_PAGO_MONTO BIGINT DEFAULT 0, " +
                "FOREIGN KEY(GYM_PAGO_USUARIO_ID) " +
                "REFERENCES gym_usuarios(GYM_USUARIO_ID) " +
                "ON DELETE CASCADE" +
                ");";
            SQLiteCommand CmdPagos = Conn.CreateCommand();
            CmdPagos.CommandText = CreatePagos;
            CmdPagos.ExecuteNonQuery();

            string CreateMediciones = "CREATE TABLE IF NOT EXISTS gym_mediciones(" +
                "GYM_MEDICION_ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, " +
                "GYM_MEDICION_USUARIO_ID BIGINT DEFAULT 0, " +
                "GYM_MEDICION_ESTATURA VARCHAR(5) NULL, " +
                "GYM_MEDICION_PESO VARCHAR(5) NULL, " +
                "GYM_MEDICION_IMC VARCHAR(5) NULL, " +
                "GYM_MEDICION_GRASA_CORPORAL VARCHAR(5) NULL, " +
                "GYM_MEDICION_GRASA_MAGRA VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_BICIPITAL VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_TRICIPITAL VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_SUBESCAPULAR VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_SUPRAILIACO VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_MUSLO VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_ABDOMINAL VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_PECHO VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_AXILAR VARCHAR(5) NULL, " +
                "GYM_MEDICION_PLIEGUE_PIERNA VARCHAR(5) NULL, " +
                "GYM_MEDICION_FECHA DATETIME NULL, " +
                "FOREIGN KEY(GYM_MEDICION_USUARIO_ID) " +
                "REFERENCES gym_usuarios(GYM_USUARIO_ID) " +
                "ON DELETE CASCADE" +
                ");";
            SQLiteCommand CmdMediciones = Conn.CreateCommand();
            CmdMediciones.CommandText = CreateMediciones;
            CmdMediciones.ExecuteNonQuery();

            string CreateFotografias = "CREATE TABLE IF NOT EXISTS gym_fotografias(" +
                "GYM_FOTOGRAFIA_ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, " +
                "GYM_FOTOGRAFIA_USUARIO_ID BIGINT DEFAULT 0, " +
                "GYM_FOTOGRAFIA_DIRECTORIO TEXT NULL, " +
                "GYM_FOTOGRAFIA_NOMBRE_FOTO_PERFIL TEXT NULL, " +
                "GYM_FOTOGRAFIA_FECHA DATETIME NULL, " +
                "FOREIGN KEY(GYM_FOTOGRAFIA_USUARIO_ID) " +
                "REFERENCES gym_usuarios(GYM_USUARIO_ID) " +
                "ON DELETE CASCADE" +
                ");";
            SQLiteCommand CmdFotografias = Conn.CreateCommand();
            CmdFotografias.CommandText = CreateFotografias;
            CmdFotografias.ExecuteNonQuery();

            Conn.Close();

            return null;
        }
    }
}
