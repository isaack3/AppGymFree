using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGymFree
{
    public partial class Form6 : Form
    {
        public static int IdUsuarios;
        Funciones function = new Funciones();

        public Form6()
        {
            InitializeComponent();
            //this.MinimumSize = new System.Drawing.Size(787, 527);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);

            dataGridView1.DataSource = data();

            DateTimePicker fecha_desde = dateTimePicker1;
            DateTimePicker fecha_hasta = dateTimePicker2;
            fecha_desde.Enabled = false;
            fecha_hasta.Enabled = false;



            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd-MM-yyyy";

            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd-MM-yyyy";


            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }



        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void button6_Click(object sender, EventArgs e)
        {
            MacAddress mac = new MacAddress();
            String mac_address = mac.GetMACAddress();

            MessageBox.Show("Desarrollado por DScode\n Key: " + mac_address + "\n\n Visítanos en: www.dscode.cl", "Acerca DScode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            this.Hide();
            frm1.Show();
        }



        public DataTable data()
        {
            String filtros_include = "";

            String f_nombres = "";
            Int32 f_rut = 0;
            String dv_rut = "";

            String retorno_dv = "";

            if (textBox1.Text.Length > 0)
            {
                f_nombres = textBox1.Text;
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


            String fpd = "";
            String fph = "";
            String[] fecha_pago_desde;
            String[] fecha_pago_hasta;

            String FechaPagoHasta = "";
            String FechaPagoDesde = "";

            if (checkBox1.Checked == true)
            {
                if (dateTimePicker1.Text.Length > 0)
                {
                    fpd = dateTimePicker1.Text.Replace("'", "");
                    fecha_pago_desde = fpd.Split('-');
                    FechaPagoDesde = fecha_pago_desde[2].ToString() + "-" + fecha_pago_desde[1].ToString() + "-" + fecha_pago_desde[0].ToString();
                    filtros_include += " AND GYM_PAGO_FECHA >= ('" + FechaPagoDesde.ToString() + " 00:00:00')";
                    //MessageBox.Show(FechaPagoDesde.ToString());
                }

                if (dateTimePicker1.Text.Length > 0)
                {
                    fph = dateTimePicker2.Text.Replace("'", "");
                    fecha_pago_hasta = fph.Split('-');
                    FechaPagoHasta = fecha_pago_hasta[2].ToString() + "-" + fecha_pago_hasta[1].ToString() + "-" + fecha_pago_hasta[0].ToString();
                    filtros_include += " AND GYM_PAGO_FECHA <= ('" + FechaPagoHasta.ToString() + " 23:59:59')";
                    //MessageBox.Show(FechaPagoHasta.ToString());
                }
            }


            DataTable table = new DataTable();
            table.Columns.Add("Id Pago", typeof(string));
            table.Columns.Add("Rut", typeof(string));
            table.Columns.Add("Nombre", typeof(string));
            table.Columns.Add("Activo", typeof(string));
            table.Columns.Add("Monto", typeof(int));
            table.Columns.Add("Fecha Pago", typeof(string));

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT GYM_PAGO_ID AS Id, " +
                "GYM_USUARIO_RUT AS RUT, " +
                "GYM_USUARIO_NOMBRES || ' ' || GYM_USUARIO_APELLIDO_PATERNO || ' ' || GYM_USUARIO_APELLIDO_MATERNO AS NOMBRES, " +
                "CASE WHEN GYM_USUARIO_ACTIVO = 1 THEN 'Activo' WHEN GYM_USUARIO_ACTIVO = 0 THEN 'Inactivo' END AS ACTIVO, " +
                "GYM_PAGO_MONTO AS MONTO, " +
                "strftime('%d-%m-%Y',GYM_PAGO_FECHA) AS FECHA_PAGO " +
                "FROM (gym_usuarios INNER JOIN gym_pagos ON GYM_USUARIO_ID = GYM_PAGO_USUARIO_ID) " +
                "WHERE 1 " + filtros_include + " " +
                "ORDER BY GYM_PAGO_ID DESC;";
            //Console.Out.WriteLine(Query);
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                table.Rows.Add(
                    Convert.ToInt32(DataReader["Id"]), 
                    Convert.ToInt32(DataReader["RUT"]) + "-" + function.Digito(Convert.ToInt32(DataReader["RUT"])),
                    DataReader["NOMBRES"].ToString(),
                    DataReader["ACTIVO"].ToString(),
                    DataReader["MONTO"].ToString(),
                    DataReader["FECHA_PAGO"].ToString()
                );
            }
            DataReader.Close();
            Conn.Close();

            return table;
        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                IdUsuarios = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
            }
            catch (Exception)
            {

            }
        }



        private void button5_Click(object sender, EventArgs e)
        {
            DateTime localDate = DateTime.Now;
            String dateFormat = localDate.ToString("dd_MM_yyyy_HH_mm_ss");

            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //MessageBox.Show(path);

            String name_xls_path = path + "\\Listado_Pagos_" + dateFormat + ".xlsx";
            //MessageBox.Show(name_xls_path);
            try
            {
                Exportar obj = new Exportar();
                obj.WriteDataTableToExcel(data(), "Listado Pagos", name_xls_path, "Listado Pagos");

                MessageBox.Show("Excel generado correctamente, ubicación del archivo: " + name_xls_path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message");
            }
        }



        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
        }



        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = data();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                DateTimePicker f_desde = dateTimePicker1;
                DateTimePicker f_hasta = dateTimePicker2;
                f_desde.Enabled = true;
                f_hasta.Enabled = true;
            }
            else if (checkBox1.Checked == false)
            {
                DateTimePicker f_desde = dateTimePicker1;
                DateTimePicker f_hasta = dateTimePicker2;
                f_desde.Enabled = false;
                f_hasta.Enabled = false;
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            //this.MinimumSize = new System.Drawing.Size(787, 527);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);
        }
    }
}
