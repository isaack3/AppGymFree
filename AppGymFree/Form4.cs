using iTextSharp.text;
using iTextSharp.text.pdf;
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
    public partial class Form4 : Form
    {
        private int IdUsuarioForm3;

        Funciones function = new Funciones();
        GetFileProfile file_system = new GetFileProfile();
        FormulasPliegues formulas = new FormulasPliegues();
        SelectDataBD validaSelect = new SelectDataBD();

        public Form4(int IdUsuario)
        {
            InitializeComponent();
            //this.MinimumSize = new System.Drawing.Size(1264, 669);
            //this.StartPosition = FormStartPosition.CenterParent;

            System.Drawing.Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 6, (screen.Height - h) / 8);
            this.Size = new Size(w, h);

            this.IdUsuarioForm3 = IdUsuario;

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();
            Conn.Close();


            String Fotografia_usuario = file_system.get_FileProfile(IdUsuarioForm3, Conn);

            if (Fotografia_usuario.Length>0)
            {
                if (System.IO.File.Exists(@"" + Fotografia_usuario) == true)
                {
                    //using (FileStream fs = File.Open(Fotografia_usuario, FileMode.Open))
                    //{
                        pictureBox1.Image = System.Drawing.Image.FromFile(Fotografia_usuario);
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

                        String[] nombre_archivo = Fotografia_usuario.Split('\\');
                        //MessageBox.Show(nombre_archivo.Length.ToString());
                        if (nombre_archivo.Length > 1)
                        {
                            label37.Text = "Nombre: " + nombre_archivo[1];
                        }
                    //}
                }
            };

            Button btnGrasaCorporal = button2;
            btnGrasaCorporal.Enabled = false;


            TextBox monto_pago = textBox11;
            monto_pago.Enabled = false;



            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd-MM-yyyy";

            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd-MM-yyyy";

            dateTimePicker3.Format = DateTimePickerFormat.Custom;
            dateTimePicker3.CustomFormat = "dd-MM-yyyy";


            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
        }



        DataTable MakeDataTable()
        {
            DataTable ficha = new DataTable();

            //Define columns
            ficha.Columns.Add("");

            Funciones function = new Funciones();

            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_RUT, " +
                "GYM_USUARIO_NOMBRES, " +
                "GYM_USUARIO_APELLIDO_PATERNO, " +
                "GYM_USUARIO_APELLIDO_MATERNO, " +
                "GYM_USUARIO_EDAD, " +
                "GYM_USUARIO_SEXO, " +
                "GYM_USUARIO_FONO_CELULAR, " +
                "GYM_USUARIO_FONO_FIJO, " +
                "GYM_USUARIO_EMAIL, " +
                "GYM_USUARIO_DIRECCION_PARTICULAR, " +
                "GYM_USUARIO_NOMBRE_FOTO_PERFIL, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_INGRESO) AS GYM_USUARIO_FECHA_INGRESO, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_ACTIVIDAD) AS GYM_USUARIO_FECHA_ACTIVIDAD, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_INACTIVIDAD) AS GYM_USUARIO_FECHA_INACTIVIDAD, " +
                "GYM_USUARIO_ESTATURA, " +
                "GYM_USUARIO_PESO, " +
                "GYM_USUARIO_IMC, " +
                "GYM_USUARIO_GRASA_CORPORAL, " +
                "GYM_USUARIO_PLIEGUE_BICIPITAL, " +
                "GYM_USUARIO_PLIEGUE_TRICIPITAL, " +
                "GYM_USUARIO_PLIEGUE_SUBESCAPULAR, " +
                "GYM_USUARIO_PLIEGUE_SUPRAILIACO, " +
                "GYM_USUARIO_PLIEGUE_MUSLO, " +
                "GYM_USUARIO_PLIEGUE_ABDOMINAL, " +
                "GYM_USUARIO_PLIEGUE_PECHO, " +
                "GYM_USUARIO_PLIEGUE_AXILAR, " +
                "GYM_USUARIO_PLIEGUE_PIERNA, " +
                "strftime('%d-%m-%Y',GYM_USUARIO_FECHA_MEDICIONES) AS GYM_USUARIO_FECHA_MEDICIONES " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ID = " + IdUsuarioForm3 + ";";
            SQLiteCommand Cmd = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd.ExecuteReader();
            while (DataReader.Read())
            {
                String sexo = "";
                if (DataReader["GYM_USUARIO_SEXO"].ToString() == "M")
                {
                    sexo = "Masculino";
                }
                else if (DataReader["GYM_USUARIO_SEXO"].ToString() == "F")
                {
                    sexo = "Femenino";
                }

                String FechaIngreso = "";
                if (DataReader["GYM_USUARIO_FECHA_INGRESO"].ToString().Length > 0)
                {
                    FechaIngreso = DataReader["GYM_USUARIO_FECHA_INGRESO"].ToString().Substring(0, 10);
                }

                String FechaActividad = "";
                if (DataReader["GYM_USUARIO_FECHA_ACTIVIDAD"].ToString().Length>0)
                {
                    FechaActividad =  DataReader["GYM_USUARIO_FECHA_ACTIVIDAD"].ToString().Substring(0,10);
                }

                String FechaInactividad = "";
                if (DataReader["GYM_USUARIO_FECHA_INACTIVIDAD"].ToString().Length > 0)
                {
                    FechaInactividad = DataReader["GYM_USUARIO_FECHA_INACTIVIDAD"].ToString().Substring(0, 10);
                }



                String BICIPITAL = "";
                String TRICIPITAL = "";
                String SUBESCAPULAR = "";
                String SUPRAILIACO = "";
                String MUSLO = "";
                String ABDOMINAL = "";
                String PECHO = "";
                String AXILAR = "";
                String PIERNA = "";

                if (DataReader["GYM_USUARIO_PLIEGUE_BICIPITAL"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_BICIPITAL"].ToString() != "0")
                {
                    BICIPITAL = DataReader["GYM_USUARIO_PLIEGUE_BICIPITAL"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_TRICIPITAL"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_TRICIPITAL"].ToString() != "0")
                {
                    TRICIPITAL = DataReader["GYM_USUARIO_PLIEGUE_TRICIPITAL"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_SUBESCAPULAR"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_SUBESCAPULAR"].ToString() != "0")
                {
                    SUBESCAPULAR = DataReader["GYM_USUARIO_PLIEGUE_SUBESCAPULAR"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_SUPRAILIACO"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_SUPRAILIACO"].ToString() != "0")
                {
                    SUPRAILIACO = DataReader["GYM_USUARIO_PLIEGUE_SUPRAILIACO"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_MUSLO"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_MUSLO"].ToString() != "0")
                {
                    MUSLO = DataReader["GYM_USUARIO_PLIEGUE_MUSLO"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_ABDOMINAL"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_ABDOMINAL"].ToString() != "0")
                {
                    ABDOMINAL = DataReader["GYM_USUARIO_PLIEGUE_ABDOMINAL"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_PECHO"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_PECHO"].ToString() != "0")
                {
                    PECHO = DataReader["GYM_USUARIO_PLIEGUE_PECHO"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_AXILAR"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_AXILAR"].ToString() != "0")
                {
                    AXILAR = DataReader["GYM_USUARIO_PLIEGUE_AXILAR"].ToString() + " mm";
                }


                if (DataReader["GYM_USUARIO_PLIEGUE_PIERNA"].ToString().Length > 0 && DataReader["GYM_USUARIO_PLIEGUE_PIERNA"].ToString() != "0")
                {
                    PIERNA = DataReader["GYM_USUARIO_PLIEGUE_PIERNA"].ToString() + " mm";
                }

                ficha.Rows.Add("\n\n");

                ficha.Rows.Add("Información Usuario\n");
                ficha.Rows.Add("Rut: " + DataReader["GYM_USUARIO_RUT"].ToString() + "-" + function.Digito(Convert.ToInt32(DataReader["GYM_USUARIO_RUT"])) + "\n");
                ficha.Rows.Add("Nombre: " + DataReader["GYM_USUARIO_NOMBRES"].ToString() + " " + DataReader["GYM_USUARIO_APELLIDO_PATERNO"].ToString() + " " + DataReader["GYM_USUARIO_APELLIDO_MATERNO"].ToString() + "\n");
                ficha.Rows.Add("Edad: " + DataReader["GYM_USUARIO_EDAD"].ToString() + "\n");
                ficha.Rows.Add("Sexo: " + sexo + "\n");
                ficha.Rows.Add("Fono de Contacto: " + DataReader["GYM_USUARIO_FONO_CELULAR"].ToString() + " " + DataReader["GYM_USUARIO_FONO_FIJO"].ToString() + "\n");
                ficha.Rows.Add("Email: " + DataReader["GYM_USUARIO_EMAIL"].ToString() + "\n");
                ficha.Rows.Add("Dirección: " + DataReader["GYM_USUARIO_DIRECCION_PARTICULAR"].ToString() + "\n\n");

                ficha.Rows.Add("Información Usuario / Sucursal\n");
                ficha.Rows.Add("Fecha Ingreso: " + FechaIngreso + "\n");
                ficha.Rows.Add("Fecha Actividad: " + FechaActividad + "\n");
                ficha.Rows.Add("Fecha Inactividad: " + FechaInactividad + "\n\n");

                ficha.Rows.Add("Información Mediciones Usuario\n");
                ficha.Rows.Add("Estatura: " + DataReader["GYM_USUARIO_ESTATURA"].ToString() + "\n");
                ficha.Rows.Add("Peso: " + DataReader["GYM_USUARIO_PESO"].ToString() + "\n");
                ficha.Rows.Add("Índice de Masa Corporal: " + DataReader["GYM_USUARIO_IMC"].ToString() + "\n");
                ficha.Rows.Add("Grasa Corporal: " + DataReader["GYM_USUARIO_GRASA_CORPORAL"].ToString() + "\n");
                ficha.Rows.Add("Fecha Mediciones: " + DataReader["GYM_USUARIO_FECHA_MEDICIONES"].ToString() + "\n\n");

                ficha.Rows.Add("Información Mediciones Pliegues Cutaneos\n");
                ficha.Rows.Add("Pliegue Bicipital: " + BICIPITAL + " \n");
                ficha.Rows.Add("Pliegue Tricipital: " + TRICIPITAL + " \n");
                ficha.Rows.Add("Pliegue Subescapular: " + SUBESCAPULAR + " \n");
                ficha.Rows.Add("Pliegue Suprailiaco: " + SUPRAILIACO + " \n");
                ficha.Rows.Add("Pliegue Muslo: " + MUSLO + " \n");
                ficha.Rows.Add("Pliegue Abdominal: " + ABDOMINAL + " \n");
                ficha.Rows.Add("Pliegue Pecho: " + PECHO + " \n");
                ficha.Rows.Add("Pliegue Axilar: " + AXILAR + " \n");
                ficha.Rows.Add("Pliegue Pierna: " + PIERNA + " \n");
            }
            DataReader.Close();
            Conn.Close();

            return ficha;
        }



        void ExportDataTableToPdf(DataTable dtblTable, String strPdfPath, string strHeader)
        {
            System.IO.FileStream fs = new FileStream(strPdfPath, FileMode.Create, FileAccess.Write, FileShare.None);
            Document document = new Document();
            document.SetPageSize(iTextSharp.text.PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(document, fs);
            document.Open();

            //ENCABEZADO
            DateTime localDate = DateTime.Now;
            String dateFormat = localDate.ToString("dd-MM-yyyy");
            BaseFont bfntHead = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font fntHead = new iTextSharp.text.Font(bfntHead, 16, 1, new iTextSharp.text.Color(128, 128, 128));
            Paragraph prgHeading = new Paragraph();
            prgHeading.Alignment = Element.ALIGN_CENTER;
            prgHeading.Add(new Chunk(strHeader + " " + dateFormat, fntHead));
            document.Add(prgHeading);

            //DATOS
            Paragraph datosDB = new Paragraph();
            BaseFont btnDatosDB = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

            iTextSharp.text.Font ftnDatosDB = new iTextSharp.text.Font(btnDatosDB, 10, 2, new iTextSharp.text.Color(77, 77, 77));
            iTextSharp.text.Font ftnDatosInfo = new iTextSharp.text.Font(btnDatosDB, 14, 2, new iTextSharp.text.Color(177, 159, 93));

            datosDB.Alignment = Element.ALIGN_LEFT;

            PdfPTable table = new PdfPTable(dtblTable.Columns.Count);
            BaseFont btnColumnHeader = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font fntColumnHeader = new iTextSharp.text.Font(btnColumnHeader, 10, 1, iTextSharp.text.Color.WHITE);

            for (int i = 0; i < dtblTable.Rows.Count; i++)
            {
                for (int j = 0; j < dtblTable.Columns.Count; j++)
                {
                    //datosDB.Add(new Chunk(i.ToString() + " " + j.ToString(), ftnDatosInfo) + "\n");

                    if ((i == 1 || i == 9 || i == 13 || i == 19) && j == 0)
                    {
                        datosDB.Add(new Chunk(dtblTable.Rows[i][j].ToString(), ftnDatosInfo));
                    }
                    else
                    {
                        datosDB.Add(new Chunk(dtblTable.Rows[i][j].ToString(), ftnDatosDB));
                    }
                }
            }

            document.Add(table);
            document.Add(datosDB);
            document.Close();
            writer.Close();
            fs.Close();

            
            string pdfPath = Path.Combine(Application.StartupPath, strPdfPath);
            MessageBox.Show("Ficha Usuario generado con exito, ubicación del archivo: " + strPdfPath);
            Process.Start(pdfPath);
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            this.Hide();
            frm1.Show();
        }



        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }



        private void Form4_Load(object sender, EventArgs e)
        {
            //this.MinimumSize = new System.Drawing.Size(1264, 669);
            //this.StartPosition = FormStartPosition.CenterParent;

            System.Drawing.Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            //this.Location = new Point((screen.Width - w) / 3, (screen.Height - h) / 4);
            this.Location = new Point((screen.Width - w) / 6, (screen.Height - h) / 8);
            this.Size = new Size(w, h);

            /*ESTE METODO ABRE LA CONEXION Conn.Open()*/
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();
            Conn.Close();

            SelectDatosUsuarios(Conn);
        }



        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
            pictureBox1.Image = null;
            pictureBox1.Dispose();
        }





        private void button12_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpg (*.jpg)|*.jpg|png (*.png)|*.png|gif (*.gif)|*.gif|Todos los archivos (*.*)|*.*";
            DialogResult result = openFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                DateTime localDate = DateTime.Now;
                String dateFormat = localDate.ToString("dd_MM_yyyy_HH_mm_ss");

                string rut_usuario = textBox1.Text;
                string nombre_usuario = textBox3.Text;

                string file = openFileDialog1.FileName;
                string ext = Path.GetExtension(openFileDialog1.FileName);

                string[] f = file.Split('\\');
                string fn = f[(f.Length) - 1];

                string dest = "";
                dest = @"" + fn;

                CrearDirectorios direct = new CrearDirectorios();
                string directorio = direct.Crear_Directorios_Fotografia(rut_usuario, nombre_usuario, dateFormat);

                string destino = directorio + "\\" + fn;
                File.Copy(file, destino, true);

                GetConexion conexion = new GetConexion();
                SQLiteConnection Conn = conexion.ObtenerConexion();
                Conn.Close();
                InsertFotografia(Conn, directorio, destino, IdUsuarioForm3);

                RespaldoFotografia(Conn, directorio, fn, IdUsuarioForm3);

                if (fn.Length > 1)
                {
                    label37.Text = "Nombre: " + fn;
                }
            }
        }



        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime localDate = DateTime.Now;
                String dateFormat = localDate.ToString("_dd_MM_yyyy_HH_mm_ss");

                string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                String nombre_usuario = textBox1.Text;
                DataTable dtbl = MakeDataTable();
                ExportDataTableToPdf(dtbl, @path +"\\" + nombre_usuario + dateFormat + ".pdf", "Ficha Usuario");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message");
            }
        }



        private void button8_Click(object sender, EventArgs e)
        {
            MacAddress mac = new MacAddress();
            String mac_address = mac.GetMACAddress();

            MessageBox.Show("Desarrollado por DScode\n Key: " + mac_address + "\n\n Visítanos en: www.dscode.cl", "Acerca DScode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void button13_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            this.Hide();
            frm1.Show();

            pictureBox1.Image = null;
            pictureBox1.Dispose();
            label37.Text = "";
        }



        private void button14_Click(object sender, EventArgs e)
        {
            Form3 frm3 = new Form3();
            this.Hide();
            frm3.Show();

            pictureBox1.Image = null;
            pictureBox1.Dispose();
            label37.Text = "";
        }



        private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else
              if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }



        private void button10_Click(object sender, EventArgs e)
        {
            Int32 RutUsuario = Convert.ToInt32(textBox1.Text);
            String DvRutUsuario = textBox2.Text.Replace("'", "");
            String Nombres = textBox3.Text.Replace("'", "");
            String ApellidoPaterno = textBox4.Text.Replace("'", "");
            String ApellidoMaterno = textBox5.Text.Replace("'", "");
            Int32 Edad = Convert.ToInt32(textBox6.Text);
            String FonoCelular = textBox7.Text.Replace("'", "");
            String FonoFijo = textBox8.Text.Replace("'", "");
            String Email = textBox9.Text.Replace("'", "");
            String Direccion = textBox10.Text.Replace("'", "");
            Int32 MontoPago = Convert.ToInt32(textBox11.Text);

            String fis = dateTimePicker1.Text.Replace("'", "");
            String[] fecha_ingreso_socio = fis.Split('-');

            String FechaIngresoSocio = fecha_ingreso_socio[2].ToString() + "-" + fecha_ingreso_socio[1].ToString() + "-" + fecha_ingreso_socio[0].ToString();

            String fcp = dateTimePicker2.Text.Replace("'", "");
            String[] fecha_concreta_pago = fcp.Split('-');
            String FechaConcretaPago = fecha_concreta_pago[2].ToString() + "-" + fecha_concreta_pago[1].ToString() + "-" + fecha_concreta_pago[0].ToString();

            String fvp = dateTimePicker3.Text.Replace("'", "");
            String[] fecha_vencimiento_pago = fvp.Split('-');
            String FechaVencimientoPago = fecha_vencimiento_pago[2].ToString() + "-" + fecha_vencimiento_pago[1].ToString() + "-" + fecha_vencimiento_pago[0].ToString();

            String Sexo = "";
            if (radioButton1.Checked == true) { Sexo = "M"; }
            if (radioButton2.Checked == true) { Sexo = "F"; }


            DateTime localDate = DateTime.Now;
            String dateFormat = localDate.ToString("yyyy-MM-dd HH:mm:ss");
            String filtro_actividad = "";
            Int32 Actividad = 1;
            if (radioButton3.Checked == true) {
                Actividad = 1;

                Int32 cambia_activida = validaSelect.cambia_actividad(Actividad, IdUsuarioForm3);

                if (cambia_activida == 1)
                {
                    filtro_actividad = ", GYM_USUARIO_FECHA_ACTIVIDAD = '" + dateFormat + "', GYM_USUARIO_FECHA_INACTIVIDAD = '' ";
                }
            }
            if (radioButton4.Checked == true) {
                Actividad = 0;

                Int32 cambia_activida = validaSelect.cambia_actividad(Actividad, IdUsuarioForm3);

                if (cambia_activida == 2)
                {
                    filtro_actividad = ", GYM_USUARIO_FECHA_INACTIVIDAD = '" + dateFormat + "', GYM_USUARIO_FECHA_ACTIVIDAD = '' ";
                }
            }


            Funciones function = new Funciones();
            String dv_rut = function.Digito(RutUsuario);


            String ESTATURA = textBox12.Text.Replace("'", "");
            String PESO = textBox13.Text.Replace("'", "");


            /*PLIEGUES CUTANEOS*/
            String BICIPITAL = textBox14.Text.Replace("'", "");
            String TRICIPITAL = textBox15.Text.Replace("'", "");
            String SUBESCAPULAR = textBox16.Text.Replace("'", "");

            String SUPRAILIACO = textBox17.Text.Replace("'", "");
            String MUSLO = textBox18.Text.Replace("'", "");
            String ABDOMINAL = textBox19.Text.Replace("'", "");

            String PECHO = textBox20.Text.Replace("'", "");
            String AXILAR = textBox21.Text.Replace("'", "");
            String PIERNA = textBox22.Text.Replace("'", "");


            /*RESULTADO MEDICIONES GRASAS*/
            String IMC = textBox25.Text.Replace("'", "");
            String GRASA_CORPORAL = textBox24.Text.Replace("'", "");

            if (DvRutUsuario != dv_rut)
            {
                MessageBox.Show("¡Rut Mal Ingresado!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                
                Int32 retorno_socio_id = validaSelect.busca_rut_existente(RutUsuario, IdUsuarioForm3);
                Int32 cambian_mediciones = validaSelect.cambia_mediciones(Convert.ToInt32(IdUsuarioForm3), PESO, ESTATURA, IMC, GRASA_CORPORAL, BICIPITAL, TRICIPITAL, SUBESCAPULAR, SUPRAILIACO, MUSLO, ABDOMINAL, PECHO, AXILAR, PIERNA);

                /*ESTE METODO ABRE LA CONEXION Conn.Open()*/
                GetConexion conexion = new GetConexion();
                SQLiteConnection Conn = conexion.ObtenerConexion();

                if (retorno_socio_id == 0)
                {
                    SQLiteCommand Cmd1 = Conn.CreateCommand();
                    Cmd1.CommandText = "UPDATE gym_usuarios SET " +
                        "GYM_USUARIO_RUT = " + RutUsuario + ", " +
                        "GYM_USUARIO_NOMBRES = '" + Nombres + "', " +
                        "GYM_USUARIO_APELLIDO_PATERNO = '" + ApellidoPaterno + "', " +
                        "GYM_USUARIO_APELLIDO_MATERNO = '" + ApellidoMaterno + "', " +
                        "GYM_USUARIO_EDAD = " + Edad + ", " +
                        "GYM_USUARIO_SEXO = '" + Sexo + "', " +
                        "GYM_USUARIO_FONO_CELULAR = '" + FonoCelular + "', " +
                        "GYM_USUARIO_FONO_FIJO = '" + FonoFijo + "', " +
                        "GYM_USUARIO_EMAIL = '" + Email + "', " +
                        "GYM_USUARIO_DIRECCION_PARTICULAR = '" + Direccion + "', " +
                        "GYM_USUARIO_ACTIVO = " + Actividad + ", " +
                        "GYM_USUARIO_FECHA_INGRESO = '" + FechaIngresoSocio + "', " +
                        "GYM_USUARIO_FECHA_CONCRETADO_PAGO = '" + FechaConcretaPago + "', " +
                        "GYM_USUARIO_FECHA_VENCIMIENTO_PAGO = '" + FechaVencimientoPago + "', " +
                        "GYM_USUARIO_MONTO_PAGO = " + MontoPago + ", " +
                        "GYM_USUARIO_ESTATURA = '" + ESTATURA + "', " +
                        "GYM_USUARIO_PESO = '" + PESO + "', " +
                        "GYM_USUARIO_IMC = '" + IMC + "', " +
                        "GYM_USUARIO_GRASA_CORPORAL = '" + GRASA_CORPORAL + "', " +
                        "GYM_USUARIO_PLIEGUE_BICIPITAL = '" + BICIPITAL + "', " +
                        "GYM_USUARIO_PLIEGUE_TRICIPITAL = '" + TRICIPITAL + "', " +
                        "GYM_USUARIO_PLIEGUE_SUBESCAPULAR = '" + SUBESCAPULAR + "', " +
                        "GYM_USUARIO_PLIEGUE_SUPRAILIACO = '" + SUPRAILIACO + "', " +
                        "GYM_USUARIO_PLIEGUE_MUSLO = '" + MUSLO + "', " +
                        "GYM_USUARIO_PLIEGUE_ABDOMINAL = '" + ABDOMINAL + "', " +
                        "GYM_USUARIO_PLIEGUE_PECHO = '" + PECHO + "', " +
                        "GYM_USUARIO_PLIEGUE_AXILAR = '" + AXILAR + "', " +
                        "GYM_USUARIO_PLIEGUE_PIERNA = '" + PIERNA + "', " +
                        "GYM_USUARIO_FECHA_MEDICIONES = DATETIME('now', 'localtime') " +
                        filtro_actividad + 
                        "WHERE GYM_USUARIO_ID = " + IdUsuarioForm3 + ";";
                    //MessageBox.Show(Cmd1.CommandText);
                    //Console.Out.WriteLine(Cmd1.CommandText);
                    Int32 ResultadoUpdate = Cmd1.ExecuteNonQuery();
                    Conn.Close();

                    if (ResultadoUpdate > 0)
                    {
                        MessageBox.Show("Datos actualizados correctamente.", "Actualización de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (checkBox1.Checked == true)
                        {
                            Conn.Open();

                            SQLiteCommand Cmd2 = Conn.CreateCommand();
                            Cmd2.CommandText = "INSERT INTO gym_pagos(" +
                                "GYM_PAGO_USUARIO_ID, " +
                                "GYM_PAGO_FECHA, " +
                                "GYM_PAGO_MONTO" +
                                ") VALUES (" +
                                "" + Convert.ToInt32(IdUsuarioForm3) + ", " +
                                "DATETIME('now', 'localtime'), " +
                                "" + MontoPago + ");";
                            Cmd2.ExecuteNonQuery();

                            Conn.Close();
                        }

                        


                        //Int32 cambian_mediciones = validaSelect.cambia_mediciones(Convert.ToInt32(IdUsuarioForm3), PESO, ESTATURA, IMC, GRASA_CORPORAL, BICIPITAL, TRICIPITAL, SUBESCAPULAR, SUPRAILIACO, MUSLO, ABDOMINAL, PECHO, AXILAR, PIERNA);
                        //MessageBox.Show("cambian_mediciones: " + cambian_mediciones);
                        if (cambian_mediciones == 1)
                        {
                            Conn.Open();

                            SQLiteCommand Cmd3 = Conn.CreateCommand();
                            Cmd3.CommandText = "INSERT INTO gym_mediciones(" +
                                "GYM_MEDICION_USUARIO_ID, " +
                                "GYM_MEDICION_ESTATURA, " +
                                "GYM_MEDICION_PESO, " +
                                "GYM_MEDICION_IMC, " +
                                "GYM_MEDICION_GRASA_CORPORAL, " +
                                "GYM_MEDICION_PLIEGUE_BICIPITAL, " +
                                "GYM_MEDICION_PLIEGUE_TRICIPITAL, " +
                                "GYM_MEDICION_PLIEGUE_SUBESCAPULAR, " +
                                "GYM_MEDICION_PLIEGUE_SUPRAILIACO, " +
                                "GYM_MEDICION_PLIEGUE_MUSLO, " +
                                "GYM_MEDICION_PLIEGUE_ABDOMINAL, " +
                                "GYM_MEDICION_PLIEGUE_PECHO, " +
                                "GYM_MEDICION_PLIEGUE_AXILAR, " +
                                "GYM_MEDICION_PLIEGUE_PIERNA, " +
                                "GYM_MEDICION_FECHA" +
                                ") VALUES (" +
                                "" + Convert.ToInt32(IdUsuarioForm3) + ", " +
                                "'" + ESTATURA + "', " +
                                "'" + PESO + "', " +
                                "'" + IMC + "', " +
                                "'" + GRASA_CORPORAL + "', " +
                                "'" + BICIPITAL + "', " +
                                "'" + TRICIPITAL + "', " +
                                "'" + SUBESCAPULAR + "', " +
                                "'" + SUPRAILIACO + "', " +
                                "'" + MUSLO + "', " +
                                "'" + ABDOMINAL + "', " +
                                "'" + PECHO + "', " +
                                "'" + AXILAR + "', " +
                                "'" + PIERNA + "', " +
                                "DATETIME('now', 'localtime')" +
                                ");";
                            Cmd3.ExecuteNonQuery();

                            Conn.Close();
                        }
                            
                    }
                    else
                    {
                        MessageBox.Show("Error: No se han ingresado los datos.", "Error Ingreso de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    MessageBox.Show("Error: Rut ya se encuentra registrado.", "Error Actualización de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

            }
        }





        private void button2_Click_1(object sender, EventArgs e)
        {
            Int32 EdadUsuario = 0;
            if (textBox6.Text != "")
            {
                EdadUsuario = Convert.ToInt32(textBox6.Text);
            }
            String SexoUsuario = "";

            if (radioButton1.Checked == true) { SexoUsuario = "M"; }
            if (radioButton2.Checked == true) { SexoUsuario = "F"; }

            double P_bicipital = 0;
            double P_tricipital = 0;
            double P_subescapular = 0;
            double P_suprailiaco = 0;
            double P_muslo = 0;
            double P_abdominal = 0;
            double P_pecho = 0;
            double P_axilar = 0;
            double P_pierna = 0;

            if (textBox14.Text.Replace("'", "") != "") { if (textBox14.Text.Replace("'", "").Substring(0, 1) != ",") { P_bicipital = Convert.ToDouble(textBox14.Text.Replace("'", "")); }; };
            if (textBox15.Text.Replace("'", "") != "") { if (textBox15.Text.Replace("'", "").Substring(0, 1) != ",") { P_tricipital = Convert.ToDouble(textBox15.Text.Replace("'", "")); }; };
            if (textBox16.Text.Replace("'", "") != "") { if (textBox16.Text.Replace("'", "").Substring(0, 1) != ",") { P_subescapular = Convert.ToDouble(textBox16.Text.Replace("'", "")); }; };
            if (textBox17.Text.Replace("'", "") != "") { if (textBox17.Text.Replace("'", "").Substring(0, 1) != ",") { P_suprailiaco = Convert.ToDouble(textBox17.Text.Replace("'", "")); }; };
            if (textBox18.Text.Replace("'", "") != "") { if (textBox18.Text.Replace("'", "").Substring(0, 1) != ",") { P_muslo = Convert.ToDouble(textBox18.Text.Replace("'", "")); }; };
            if (textBox19.Text.Replace("'", "") != "") { if (textBox19.Text.Replace("'", "").Substring(0, 1) != ",") { P_abdominal = Convert.ToDouble(textBox19.Text.Replace("'", "")); }; };
            if (textBox20.Text.Replace("'", "") != "") { if (textBox20.Text.Replace("'", "").Substring(0, 1) != ",") { P_pecho = Convert.ToDouble(textBox20.Text.Replace("'", "")); }; };
            if (textBox21.Text.Replace("'", "") != "") { if (textBox21.Text.Replace("'", "").Substring(0, 1) != ",") { P_axilar = Convert.ToDouble(textBox21.Text.Replace("'", "")); }; };
            if (textBox22.Text.Replace("'", "") != "") { if (textBox22.Text.Replace("'", "").Substring(0, 1) != ",") { P_pierna = Convert.ToDouble(textBox22.Text.Replace("'", "")); }; };



            //FORMULA 4 PLIEGUES Durnin/Womesrsley
            if (radioButton7.Checked == true && radioButton6.Checked == false && radioButton5.Checked == false)
            {
                if (radioButton1.Checked == true || radioButton2.Checked == true)
                {
                    if (EdadUsuario > 0)
                    {
                        if (P_bicipital > 0 && P_tricipital > 0 && P_subescapular > 0 && P_suprailiaco > 0)
                        {
                            double valorGrasaCorporal = formulas.Formula4Pliegues(EdadUsuario, SexoUsuario, P_bicipital, P_tricipital, P_subescapular, P_suprailiaco);
                            textBox24.Text = valorGrasaCorporal.ToString().Replace('.', ',');
                        }
                        else
                        {
                            MessageBox.Show("Error Ingreso de Datos: Debe ingresar el valor de los pliegues (bicepital, tricipital, subescapular y supreiliaco) del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error Ingreso de Datos: Debe ingresar edad del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    MessageBox.Show("Error Ingreso de Datos: Debe ingresar genero / sexo del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }




            //FORMULA 3 PLIEGUES Jackson/Pollock
            if (radioButton6.Checked == true && radioButton7.Checked == false && radioButton5.Checked == false)
            {
                if (radioButton1.Checked == true || radioButton2.Checked == true)
                {
                    if (EdadUsuario > 0)
                    {
                        if (radioButton1.Checked == true)
                        {
                            if (P_muslo > 0 && P_pecho > 0 && P_abdominal > 0)
                            {
                                double valorGrasaCorporal = formulas.Formula3PlieguesHombres(EdadUsuario, P_muslo, P_pecho, P_abdominal);
                                textBox24.Text = valorGrasaCorporal.ToString().Replace('.', ',');
                            }
                            else
                            {
                                MessageBox.Show("Error Ingreso de Datos: Debe ingresar el valor de los pliegues (muslo, pecho y abdominal) del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }

                        if (radioButton2.Checked == true)
                        {
                            if (P_muslo > 0 && P_tricipital > 0 && P_suprailiaco > 0)
                            {
                                double valorGrasaCorporal = formulas.Formula3PlieguesMujeres(EdadUsuario, P_muslo, P_tricipital, P_suprailiaco);
                                textBox24.Text = valorGrasaCorporal.ToString().Replace('.', ',');
                            }
                            else
                            {
                                MessageBox.Show("Error Ingreso de Datos: Debe ingresar el valor de los pliegues (muslo, tricipital y supreiliaco) del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error Ingreso de Datos: Debe ingresar edad del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    MessageBox.Show("Error Ingreso de Datos: Debe ingresar genero / sexo del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }





        private void button3_Click(object sender, EventArgs e)
        {
            double PesoUsuario = 0;
            double EstaturaUsuario = 0;
            double valorGrasaCorporal = 0;

            if (textBox12.Text != "" && textBox13.Text != "")
            {
                EstaturaUsuario = Convert.ToDouble(textBox12.Text);
                PesoUsuario = Convert.ToDouble(textBox13.Text);

                valorGrasaCorporal = formulas.IndiceMasaCorporal(PesoUsuario, EstaturaUsuario);
                textBox25.Text = valorGrasaCorporal.ToString().Replace('.', ',');
            }
            else
            {
                MessageBox.Show("Error Ingreso de Datos: Debe ingresar peso y estatura del usuario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }





        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked == true)
            {
                TextBox TxtGRASACORPORAL = textBox24;
                TxtGRASACORPORAL.Enabled = true;
                TxtGRASACORPORAL.Text = "";

                Button btnGrasaCorporal = button2;
                btnGrasaCorporal.Enabled = false;
            }
            else
            {
                TextBox TxtGRASACORPORAL = textBox24;
                TxtGRASACORPORAL.Enabled = false;
                TxtGRASACORPORAL.Text = "";

                Button btnGrasaCorporal = button2;
                btnGrasaCorporal.Enabled = true;
            }
        }





        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox13_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox15_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox16_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox17_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox18_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox19_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox20_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox21_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox22_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox25_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox24_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            Button btnGrasaCorporal = button2;
            btnGrasaCorporal.Enabled = true;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            Button btnGrasaCorporal = button2;
            btnGrasaCorporal.Enabled = true;
        }





        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TextBox monto_pago = textBox11;
                monto_pago.Enabled = true;
            }
            else
            {
                TextBox monto_pago = textBox11;
                monto_pago.Enabled = false;
            }
        }






        private void button1_Click_1(object sender, EventArgs e)
        {
            Int32 paso = 0;
            GetConexion conexion = new GetConexion();
            SQLiteConnection Conn = conexion.ObtenerConexion();

            string Query = "SELECT " +
                "GYM_USUARIO_NOMBRE_FOTO_PERFIL " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ID = " + IdUsuarioForm3 + " " +
                "AND length(GYM_USUARIO_NOMBRE_FOTO_PERFIL) > 0 " +
                "AND length(GYM_USUARIO_DIRECTORIO_FOTO_PERFIL) > 0;";
            SQLiteCommand CmdF = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = CmdF.ExecuteReader();
            while (DataReader.Read())
            {
                if (DataReader["GYM_USUARIO_NOMBRE_FOTO_PERFIL"].ToString().Length > 0)
                {
                    paso = 1;
                    SQLiteCommand Cmd = Conn.CreateCommand();
                    Cmd.CommandText = "UPDATE gym_usuarios SET GYM_USUARIO_NOMBRE_FOTO_PERFIL = '', GYM_USUARIO_DIRECTORIO_FOTO_PERFIL = '' WHERE GYM_USUARIO_ID = " + IdUsuarioForm3 + ";";
                    Cmd.ExecuteNonQuery();
                    MessageBox.Show("Fotografía quitada con exito", "Fotografía", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    pictureBox1.Image = null;
                    pictureBox1.Dispose();
                    label37.Text = "";
                }
                else
                {
                    MessageBox.Show("Primero debe cargar alguna fotografía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            DataReader.Close();
            Conn.Close();

            if (paso == 0)
            {
                MessageBox.Show("Primero debe cargar alguna fotografía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }








        /* -----> SENTENCIAS SQL NUEVAS <----- */
        public void SelectDatosUsuarios(SQLiteConnection Conn)
        {
            Funciones function = new Funciones();
            Conn.Open();

            string Query = "SELECT " +
                "GYM_USUARIO_RUT, " +
                "GYM_USUARIO_NOMBRES, " +
                "GYM_USUARIO_APELLIDO_PATERNO, " +
                "GYM_USUARIO_APELLIDO_MATERNO, " +
                "GYM_USUARIO_EDAD, " +
                "GYM_USUARIO_SEXO, " +
                "GYM_USUARIO_FONO_CELULAR, " +
                "GYM_USUARIO_FONO_FIJO, " +
                "GYM_USUARIO_EMAIL, " +
                "GYM_USUARIO_DIRECCION_PARTICULAR, " +
                "GYM_USUARIO_NOMBRE_FOTO_PERFIL, " +
                "GYM_USUARIO_FECHA_INGRESO, " +
                "GYM_USUARIO_ACTIVO, " +
                "GYM_USUARIO_FECHA_CONCRETADO_PAGO, " +
                "GYM_USUARIO_FECHA_VENCIMIENTO_PAGO,  " +
                "GYM_USUARIO_MONTO_PAGO, " +
                "GYM_USUARIO_ESTATURA, " +
                "GYM_USUARIO_PESO, " +
                "GYM_USUARIO_IMC, " +
                "GYM_USUARIO_GRASA_CORPORAL, " +
                "GYM_USUARIO_PLIEGUE_BICIPITAL, " +
                "GYM_USUARIO_PLIEGUE_TRICIPITAL, " +
                "GYM_USUARIO_PLIEGUE_SUBESCAPULAR, " +
                "GYM_USUARIO_PLIEGUE_SUPRAILIACO, " +
                "GYM_USUARIO_PLIEGUE_MUSLO, " +
                "GYM_USUARIO_PLIEGUE_ABDOMINAL, " +
                "GYM_USUARIO_PLIEGUE_PECHO, " +
                "GYM_USUARIO_PLIEGUE_AXILAR, " +
                "GYM_USUARIO_PLIEGUE_PIERNA, " +
                "GYM_USUARIO_FECHA_MEDICIONES " +
                "FROM gym_usuarios " +
                "WHERE GYM_USUARIO_ID = " + IdUsuarioForm3 + ";";
            SQLiteCommand Cmd1 = new SQLiteCommand(Query, Conn);
            SQLiteDataReader DataReader = Cmd1.ExecuteReader();
            while (DataReader.Read())
            {
                textBox1.Text = DataReader["GYM_USUARIO_RUT"].ToString();
                textBox2.Text = function.Digito(Convert.ToInt32(DataReader["GYM_USUARIO_RUT"])); 
                textBox3.Text = DataReader["GYM_USUARIO_NOMBRES"].ToString();
                textBox4.Text = DataReader["GYM_USUARIO_APELLIDO_PATERNO"].ToString();
                textBox5.Text = DataReader["GYM_USUARIO_APELLIDO_MATERNO"].ToString();
                textBox6.Text = DataReader["GYM_USUARIO_EDAD"].ToString();
                textBox7.Text = DataReader["GYM_USUARIO_FONO_CELULAR"].ToString();
                textBox8.Text = DataReader["GYM_USUARIO_FONO_FIJO"].ToString();
                textBox9.Text = DataReader["GYM_USUARIO_EMAIL"].ToString();
                textBox10.Text = DataReader["GYM_USUARIO_DIRECCION_PARTICULAR"].ToString();
                textBox11.Text = DataReader["GYM_USUARIO_MONTO_PAGO"].ToString();


                textBox12.Text = DataReader["GYM_USUARIO_ESTATURA"].ToString();
                textBox13.Text = DataReader["GYM_USUARIO_PESO"].ToString();

                textBox14.Text = DataReader["GYM_USUARIO_PLIEGUE_BICIPITAL"].ToString();
                textBox15.Text = DataReader["GYM_USUARIO_PLIEGUE_TRICIPITAL"].ToString();
                textBox16.Text = DataReader["GYM_USUARIO_PLIEGUE_SUBESCAPULAR"].ToString();

                textBox17.Text = DataReader["GYM_USUARIO_PLIEGUE_SUPRAILIACO"].ToString();
                textBox18.Text = DataReader["GYM_USUARIO_PLIEGUE_MUSLO"].ToString();
                textBox19.Text = DataReader["GYM_USUARIO_PLIEGUE_ABDOMINAL"].ToString();

                textBox20.Text = DataReader["GYM_USUARIO_PLIEGUE_PECHO"].ToString();
                textBox21.Text = DataReader["GYM_USUARIO_PLIEGUE_AXILAR"].ToString();
                textBox22.Text = DataReader["GYM_USUARIO_PLIEGUE_PIERNA"].ToString();

                textBox24.Text = DataReader["GYM_USUARIO_GRASA_CORPORAL"].ToString();
                textBox25.Text = DataReader["GYM_USUARIO_IMC"].ToString();


                /* FECHAS */
                dateTimePicker1.Text = DataReader["GYM_USUARIO_FECHA_INGRESO"].ToString();
                dateTimePicker2.Text = DataReader["GYM_USUARIO_FECHA_CONCRETADO_PAGO"].ToString();
                dateTimePicker3.Text = DataReader["GYM_USUARIO_FECHA_VENCIMIENTO_PAGO"].ToString();




                /* RADIO BUTTONS */
                if (DataReader["GYM_USUARIO_SEXO"].ToString() == "M")
                {
                    radioButton1.Checked = true; 
                }
                else if(DataReader["GYM_USUARIO_SEXO"].ToString() == "F")
                {
                    radioButton2.Checked = true;
                }


                if (Convert.ToInt32(DataReader["GYM_USUARIO_ACTIVO"]) == 1)
                {
                    radioButton3.Checked = true;
                }
                else if (Convert.ToInt32(DataReader["GYM_USUARIO_ACTIVO"]) == 0)
                {
                    radioButton4.Checked = true;
                }
            }
            DataReader.Close();
            Conn.Close();
        }
        


        public void InsertFotografia(SQLiteConnection Conn, String DirectorioFotoPerfil, String FotoPerfil, Int32 UsuarioId)
        {
            GetFileProfile file_system = new GetFileProfile();

            Conn.Open();

            SQLiteCommand Cmd1 = Conn.CreateCommand();
            Cmd1.CommandText = "UPDATE gym_usuarios " +
                "SET GYM_USUARIO_NOMBRE_FOTO_PERFIL = '" + FotoPerfil + "', " +
                "GYM_USUARIO_DIRECTORIO_FOTO_PERFIL = '" + DirectorioFotoPerfil + "' " +
                "WHERE GYM_USUARIO_ID = " + UsuarioId + ";";
            //MessageBox.Show(Cmd1.CommandText);
            int ResultadoInsert = Cmd1.ExecuteNonQuery();

            Conn.Close();

            if (ResultadoInsert > 0)
            {
                MessageBox.Show("Fotografia cargada exitosamente.", "Ingreso de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                String Fotografia_usuario2 = file_system.get_FileProfile(UsuarioId, Conn);
                //using (FileStream fs = File.Open(Fotografia_usuario2, FileMode.Open))
                //{
                    pictureBox1.Image = System.Drawing.Image.FromFile(Fotografia_usuario2);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                //}
            }
            else
            {
                MessageBox.Show("Error: No se puede cargar Fotografia.", "Error Ingreso de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }





        public void RespaldoFotografia(SQLiteConnection Conn, String DirectorioFotoPerfil, String FotoPerfil, Int32 UsuarioId)
        {
            GetFileProfile file_system = new GetFileProfile();

            Conn.Open();

            SQLiteCommand Cmd1 = Conn.CreateCommand();
            Cmd1.CommandText = "INSERT INTO gym_fotografias(" +
                "GYM_FOTOGRAFIA_USUARIO_ID, " +
                "GYM_FOTOGRAFIA_DIRECTORIO, " +
                "GYM_FOTOGRAFIA_NOMBRE_FOTO_PERFIL, " +
                "GYM_FOTOGRAFIA_FECHA" +
                ") VALUES (" +
                "" + UsuarioId + ", " +
                "'" + DirectorioFotoPerfil + "', " +
                "'" + FotoPerfil + "', " +
                "DATETIME('now', 'localtime')" +
                ")";
            int ResultadoInsert = Cmd1.ExecuteNonQuery();
            
            Conn.Close();

            if (ResultadoInsert > 0)
            {
                //MessageBox.Show("Fotografia cargada exitosamente.", "Ingreso de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        /* ------------------------------ */
    }
}
