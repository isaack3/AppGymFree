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
    public partial class Form7 : Form
    {

        public static int IdFotografia;
        Funciones function = new Funciones();

        public Form7()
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

            if (textBox1.Text.Length > 0)
            {
                f_nombres = textBox1.Text;
            }

            if (f_nombres.Length > 0)
            {
                filtros_include += " AND GYM_FOTOGRAFIA_DIRECTORIO LIKE '%" + f_nombres.ToString().Replace("'", "") + "%'";
            }

            String fpd = "";
            String fph = "";
            String[] fecha_foto_desde;
            String[] fecha_foto_hasta;

            String FechaFotoHasta = "";
            String FechaFotoDesde = "";

            if (checkBox1.Checked == true)
            {
                if (dateTimePicker1.Text.Length > 0)
                {
                    fpd = dateTimePicker1.Text.Replace("'", "");
                    fecha_foto_desde = fpd.Split('-');
                    FechaFotoDesde = fecha_foto_desde[2].ToString() + "-" + fecha_foto_desde[1].ToString() + "-" + fecha_foto_desde[0].ToString();
                    filtros_include += " AND GYM_FOTOGRAFIA_FECHA >= ('" + FechaFotoDesde.ToString() + " 00:00:00')";
                }

                if (dateTimePicker1.Text.Length > 0)
                {
                    fph = dateTimePicker2.Text.Replace("'", "");
                    fecha_foto_hasta = fph.Split('-');
                    FechaFotoHasta = fecha_foto_hasta[2].ToString() + "-" + fecha_foto_hasta[1].ToString() + "-" + fecha_foto_hasta[0].ToString();
                    filtros_include += " AND GYM_FOTOGRAFIA_FECHA <= ('" + FechaFotoHasta.ToString() + " 23:59:59')";
                }
            }

            DataTable table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Directorio", typeof(string));
            table.Columns.Add("Fotografía", typeof(string));
            table.Columns.Add("Fecha Carga Fotografía", typeof(string));

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();
            string Query = "SELECT " +
                "GYM_FOTOGRAFIA_ID AS ID, " +
                "GYM_FOTOGRAFIA_DIRECTORIO AS DIRECTORIO, " +
                "GYM_FOTOGRAFIA_NOMBRE_FOTO_PERFIL AS FOTOGRAFIA, " +
                "GYM_FOTOGRAFIA_FECHA AS FECHA_FOTOGRAFIA " +
                "FROM gym_fotografias " +
                "WHERE 1 " + filtros_include + " " +
                "ORDER BY GYM_FOTOGRAFIA_ID DESC;";


            //string Query = "SELECT " +
            //    "GYM_FOTOGRAFIA_ID AS ID, " +
            //    "GYM_USUARIO_RUT AS RUT, " +
            //    "GYM_USUARIO_NOMBRES || ' ' || GYM_USUARIO_APELLIDO_PATERNO || ' ' || GYM_USUARIO_APELLIDO_MATERNO AS NOMBRES, " +
            //    "GYM_FOTOGRAFIA_DIRECTORIO AS DIRECTORIO, " +
            //    "GYM_FOTOGRAFIA_NOMBRE_FOTO_PERFIL AS FOTOGRAFIA, " +
            //    "GYM_FOTOGRAFIA_FECHA AS FECHA_FOTOGRAFIA " +
            //    "FROM (gym_usuarios INNER JOIN gym_fotografias ON GYM_USUARIO_ID = GYM_FOTOGRAFIA_USUARIO_ID) " +
            //    "WHERE 1 " + filtros_include + " " +
            //    "ORDER BY GYM_FOTOGRAFIA_ID DESC;";

            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                table.Rows.Add(
                    Convert.ToInt32(DataReader["ID"]),
                    DataReader["DIRECTORIO"].ToString(),
                    DataReader["FOTOGRAFIA"].ToString(),
                    DataReader["FECHA_FOTOGRAFIA"].ToString()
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                IdFotografia = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
            }
            catch (Exception)
            {

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (IdFotografia > 0)
            {
                SelectDataBD validaSelect = new SelectDataBD();
                validaSelect.eliminar_fotografia(IdFotografia);

                dataGridView1.DataSource = data();
            }
            else
            {
                MessageBox.Show("Sin Fila Seleccionada", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);
        }
    }
}
