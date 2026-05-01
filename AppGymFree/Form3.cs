using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGymFree
{
    public partial class Form3 : Form
    {

        public static int IdUsuarios;
        public static int RutUsuarios;
        Funciones function = new Funciones();



        public Form3()
        {
            InitializeComponent();
            //this.MinimumSize = new System.Drawing.Size(787, 530);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);

            dataGridView1.DataSource = data();


            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }



        private void button6_Click(object sender, EventArgs e)
        {
            MacAddress mac = new MacAddress();
            String mac_address = mac.GetMACAddress();

            MessageBox.Show("Desarrollado por DScode\n Key: " + mac_address + "\n\n Visítanos en: www.dscode.cl", "Acerca DScode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                IdUsuarios = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);

                if (IdUsuarios > 0)
                {
                    Button btnActualizarDatos = button3;
                    btnActualizarDatos.Enabled = true;
                }
            }
            catch (Exception)
            {

            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            if (IdUsuarios > 0)
            {
                Form4 frm4 = new Form4(IdUsuarios);
                this.Hide();
                frm4.Show();
            }
            else
            {
                MessageBox.Show("Sin Fila Seleccionada", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            this.Hide();
            frm1.Show();
        }



        private void button5_Click(object sender, EventArgs e)
        {
            DateTime localDate = DateTime.Now;
            String dateFormat = localDate.ToString("dd_MM_yyyy_HH_mm_ss");

            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //MessageBox.Show(path);

            String name_xls_path = path + "\\Listado_Usuarios_" + dateFormat + ".xlsx";
            //MessageBox.Show(name_xls_path);
            try
            {
                Exportar obj = new Exportar();
                obj.WriteDataTableToExcel(data(), "Listado Usuarios", name_xls_path, "Listado Usuarios");

                MessageBox.Show("Excel generado correctamente, ubicación del archivo: " + name_xls_path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message");
            }
        }



        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //MessageBox.Show(dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString());
            if (dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString() != "Sin Deuda Pago")
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 179, 179);
            }

        }



        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        //antes static
        public DataTable data()
        {
            String filtros_include = "";

            String f_nombres = "";
            Int32 f_rut = 0;
            String dv_rut = "";
            String f_email = "";

            String retorno_dv = "";

            if (textBox1.Text.Length > 0)
            {
                f_nombres = textBox1.Text;
            }

            if (textBox2.Text.Length > 0)
            {
                f_email = textBox2.Text;
            }

            if (textBox3.Text.Length > 0 && textBox4.Text.Length > 0)
            {
                f_rut = Convert.ToInt32(textBox3.Text);
                retorno_dv = function.Digito(f_rut);

                dv_rut = textBox4.Text;

                if (dv_rut != retorno_dv)
                {
                    MessageBox.Show("¡Rut Mal Ingresado!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (f_rut > 0)
                    {
                        filtros_include += " AND GYM_USUARIO_RUT = " + f_rut;
                    }
                }
            }

            if (f_nombres.Length > 0)
            {
                filtros_include += " AND GYM_USUARIO_NOMBRES LIKE '%" + f_nombres.ToString().Replace("'", "") + "%'";
            }

            if (f_email.Length > 0)
            {
                filtros_include += " AND GYM_USUARIO_EMAIL LIKE '%" + f_email.ToString().Replace("'", "") + "%'";
            }


            if (radioButton1.Checked == true || radioButton2.Checked == true)
            {
                if (radioButton1.Checked == true)
                {
                    filtros_include += " AND GYM_USUARIO_ACTIVO = 1";
                }

                if (radioButton2.Checked == true)
                {
                    filtros_include += " AND GYM_USUARIO_ACTIVO = 0";
                }
            }

            //MessageBox.Show("filtros_include: " + filtros_include);

            DataTable table = new DataTable();
            table.Columns.Add("Id Usuario", typeof(int));
            table.Columns.Add("Rut", typeof(string));
            table.Columns.Add("Nombre", typeof(string));
            table.Columns.Add("Genero", typeof(string));
            table.Columns.Add("Fono Celular", typeof(string));
            table.Columns.Add("Fono Fijo", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Dirección", typeof(string));
            table.Columns.Add("Fecha Ingreso", typeof(string));
            table.Columns.Add("Fecha Actividad", typeof(string));
            table.Columns.Add("Fecha Inactividad", typeof(string));
            table.Columns.Add("Fecha Pago", typeof(string));
            table.Columns.Add("Fecha Vencimiento Pago", typeof(string));
            table.Columns.Add("Días Pago Vencido", typeof(string));
            table.Columns.Add("Monto Pagado", typeof(int));
            table.Columns.Add("Activo", typeof(string));

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();
            string Query = "SELECT " +
                "GYM_USUARIO_ID AS ID, " +
                "GYM_USUARIO_RUT AS RUT, " +
                "GYM_USUARIO_NOMBRES || ' ' || GYM_USUARIO_APELLIDO_PATERNO || ' ' || GYM_USUARIO_APELLIDO_MATERNO AS NOMBRES, " +
                "GYM_USUARIO_EDAD AS EDAD, " +
                "CASE WHEN GYM_USUARIO_SEXO = 'M' THEN 'Masculino' WHEN GYM_USUARIO_SEXO = 'F' THEN 'Femenino' END AS GENERO, " +
                "GYM_USUARIO_FONO_CELULAR AS FONO_CELULAR, " +
                "GYM_USUARIO_FONO_FIJO AS FONO_FIJO, " +
                "GYM_USUARIO_EMAIL AS EMAIL_SOCIOS, " +
                "GYM_USUARIO_DIRECCION_PARTICULAR AS DIRECCION, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_INGRESO) AS FECHA_INGRESO, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_ACTIVIDAD) AS FECHA_ACTIVIDAD, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_INACTIVIDAD) AS FECHA_INACTIVIDAD, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_CONCRETADO_PAGO) AS FECHA_PAGO, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_VENCIMIENTO_PAGO) AS FECHA_VENCIMIENTO_PAGO, " +
                "CASE WHEN CAST(JulianDay(Date('now', 'localtime')) - JulianDay(GYM_USUARIO_FECHA_VENCIMIENTO_PAGO) AS DIAS_CON_PAGO_VENCIDO) > 0 THEN CAST(JulianDay(Date('now', 'localtime')) - JulianDay(GYM_USUARIO_FECHA_VENCIMIENTO_PAGO) AS DIAS_CON_PAGO_VENCIDO) ELSE 'Sin Deuda Pago' END AS DIAS_PAGO_VENCIDO, " +
                "GYM_USUARIO_MONTO_PAGO AS MONTO_PAGADO, " +
                "CASE WHEN GYM_USUARIO_ACTIVO = 1 THEN 'Activo' WHEN GYM_USUARIO_ACTIVO = 0 THEN 'Inactivo' END AS ACTIVO " +
                "FROM gym_usuarios WHERE 1 " + filtros_include + " " +
                "ORDER BY GYM_USUARIO_ID DESC;";

            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                table.Rows.Add(
                    Convert.ToInt32(DataReader["ID"]), 
                    Convert.ToInt32(DataReader["RUT"]) + "-" + function.Digito(Convert.ToInt32(DataReader["RUT"])), 
                    DataReader["NOMBRES"].ToString(), 
                    DataReader["GENERO"].ToString(), 
                    DataReader["FONO_CELULAR"].ToString(), 
                    DataReader["FONO_FIJO"].ToString(), 
                    DataReader["EMAIL_SOCIOS"].ToString(), 
                    DataReader["DIRECCION"].ToString(), 
                    DataReader["FECHA_INGRESO"].ToString(), 
                    DataReader["FECHA_ACTIVIDAD"].ToString(), 
                    DataReader["FECHA_INACTIVIDAD"].ToString(), 
                    DataReader["FECHA_PAGO"].ToString(),
                    DataReader["FECHA_VENCIMIENTO_PAGO"].ToString(),
                    DataReader["DIAS_PAGO_VENCIDO"].ToString(), 
                    DataReader["MONTO_PAGADO"].ToString(), 
                    DataReader["ACTIVO"].ToString()
                );
            }
            DataReader.Close();
            Conn.Close();
            
            return table;
        }



        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = data();
        }



        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            //this.MinimumSize = new System.Drawing.Size(787, 530);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (IdUsuarios > 0)
            {
                SelectDataBD validaSelect = new SelectDataBD();
                validaSelect.eliminar_mediciones(IdUsuarios);
                validaSelect.eliminar_pagos(IdUsuarios);
                validaSelect.eliminar_usuarios(IdUsuarios);
                //validaSelect.eliminar_todas_fotografia(IdUsuarios); 

                dataGridView1.DataSource = data();

                MessageBox.Show("Usuario, mediciones y pagos relacionados eliminados correctamente.", "Eliminación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Button btnActualizador = button3;
                btnActualizador.Enabled = false;
            }
            else
            {
                MessageBox.Show("Sin Fila Seleccionada", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}