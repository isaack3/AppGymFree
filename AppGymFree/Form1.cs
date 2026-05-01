using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;

namespace AppGymFree
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //this.MinimumSize = new System.Drawing.Size(783, 285);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);

            if (!System.IO.File.Exists("database.db"))
            {
                Console.WriteLine("Just entered to create Sync DB");
                SQLiteConnection.CreateFile("database.db");
            }

            /*OBTIENE CONEXION EN Conn.Open();*/
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();
            Conn.Close();

            CreateTablas create = new CreateTablas();
            create.CrearTablas(Conn);

            SelectDataBD QuerySocios = new SelectDataBD();
            Int32 totalSociosActivos = QuerySocios.total_socios_activos();
            label6.Text = totalSociosActivos.ToString();

            Int32 totalSociosInactivos = QuerySocios.total_socios_inactivos();
            label4.Text = totalSociosInactivos.ToString();

            Int32 totalSociosVencidos = QuerySocios.total_socios_fecha_vencidos();
            label8.Text = totalSociosVencidos.ToString();


            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }



        private void button6_Click(object sender, EventArgs e)
        {
            MacAddress mac = new MacAddress();
            String mac_address = mac.GetMACAddress();

            MessageBox.Show("Desarrollado por DScode\n Key: " + mac_address + "\n\n Visítanos en: www.dscode.cl", "Acerca DScode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2();
            this.Hide();
            frm2.Show();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }



        private void button2_Click(object sender, EventArgs e)
        {
            Form3 frm3 = new Form3();
            this.Hide();
            frm3.Show();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }



        private void button4_Click(object sender, EventArgs e)
        {
            Form5 frm5 = new Form5();
            this.Hide();
            frm5.Show();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }



        private void button3_Click(object sender, EventArgs e)
        {
            Form6 frm6 = new Form6();
            this.Hide();
            frm6.Show();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //this.MinimumSize = new System.Drawing.Size(783, 285);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Size = new Size(w, h);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form7 frm7 = new Form7();
            this.Hide();
            frm7.Show();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.linkLabel1.LinkVisited = true;
            System.Diagnostics.Process.Start("http://www.dscode.cl");
        }
    }
}
