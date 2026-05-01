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
using System.IO;

namespace AppGymFree
{
    public partial class Form2 : Form
    {
        Funciones function = new Funciones();
        SelectDataBD validaSelect = new SelectDataBD();
        FormulasPliegues formulas = new FormulasPliegues();


        public Form2()
        {
            InitializeComponent();
            //this.MinimumSize = new System.Drawing.Size(1355, 608);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 6, (screen.Height - h) / 8);
            this.Size = new Size(w, h);

            /*DISABLED CAMPOS MEDICIONES*/
            TextBox TxtEstatura = textBox12;
            TextBox TxtPeso = textBox13;
            TxtEstatura.Enabled = false;
            TxtPeso.Enabled = false;

            TextBox TxtBICIPITAL = textBox14;
            TextBox TxtTRICIPITAL = textBox15;
            TextBox TxtSUBESCAPULAR = textBox16;
            TxtBICIPITAL.Enabled = false;
            TxtTRICIPITAL.Enabled = false;
            TxtSUBESCAPULAR.Enabled = false;

            TextBox TxtSUPRAILIACO = textBox17;
            TextBox TxtMUSLO = textBox18;
            TextBox TxtABDOMINAL = textBox19;
            TxtSUPRAILIACO.Enabled = false;
            TxtMUSLO.Enabled = false;
            TxtABDOMINAL.Enabled = false;

            TextBox TxtPECHO = textBox20;
            TextBox TxtAXILAR = textBox21;
            TextBox TxtPIERNA = textBox22;
            TxtPECHO.Enabled = false;
            TxtAXILAR.Enabled = false;
            TxtPIERNA.Enabled = false;

            TextBox TxtIMC = textBox25;
            TextBox TxtGRASACORPORAL = textBox24;
            TxtIMC.Enabled = false;
            TxtGRASACORPORAL.Enabled = false;


            Button btnCalculo = button2;
            Button btnIMC = button3;
            RadioButton radioFormulaDurnin = radioButton3;
            RadioButton radioFormulaJackson = radioButton4;
            RadioButton radioFormulaNormal = radioButton5;

            btnCalculo.Enabled = false;
            btnIMC.Enabled = false;
            radioFormulaDurnin.Enabled = false;
            radioFormulaJackson.Enabled = false;
            radioFormulaNormal.Enabled = false;

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd-MM-yyyy";

            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd-MM-yyyy";

            dateTimePicker3.Format = DateTimePickerFormat.Custom;
            dateTimePicker3.CustomFormat = "dd-MM-yyyy";


            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }



        private void button5_Click(object sender, EventArgs e)
        {
            Int32 textos_completos = 0;

            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0 && textBox3.Text.Length > 0 && textBox4.Text.Length > 0 && textBox5.Text.Length > 0 && textBox6.Text.Length > 0 &&  textBox9.Text.Length > 0 && textBox10.Text.Length > 0 && textBox11.Text.Length > 0 && (radioButton1.Checked || radioButton2.Checked))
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

                String FotoPerfil = "";

                String fis = dateTimePicker1.Text.Replace("'", "");
                String[] fecha_ingreso_socio = fis.Split('-');

                String FechaIngresoSocio = fecha_ingreso_socio[2].ToString() + "-" + fecha_ingreso_socio[1].ToString() + "-" + fecha_ingreso_socio[0].ToString();

                String fcp = dateTimePicker2.Text.Replace("'", "");
                String[] fecha_concreta_pago = fcp.Split('-');
                String FechaConcretaPago = fecha_concreta_pago[2].ToString() + "-" + fecha_concreta_pago[1].ToString() + "-" + fecha_concreta_pago[0].ToString();

                String fvp = dateTimePicker3.Text.Replace("'", "");
                String[] fecha_vencimiento_pago = fvp.Split('-');
                String FechaVencimientoPago = fecha_vencimiento_pago[2].ToString() + "-" + fecha_vencimiento_pago[1].ToString() + "-" + fecha_vencimiento_pago[0].ToString();

                //MessageBox.Show("FechaIngresoSocio: " + FechaIngresoSocio + " \n FechaConcretaPago: " + FechaConcretaPago + " \n FechaVencimientoPago: " + FechaVencimientoPago);

                String Sexo = "";
                if (radioButton1.Checked == true) { Sexo = "M"; }
                if (radioButton2.Checked == true) { Sexo = "F"; }

                
                String dv_rut = function.Digito(RutUsuario);

                String ESTATURA = textBox12.Text.Replace("'", "");
                String PESO = textBox13.Text.Replace("'", "");

                /*RESULTADO MEDICIONES GRASAS*/
                String IMC = textBox25.Text.Replace("'", "");
                String GRASA_CORPORAL = textBox24.Text.Replace("'", "");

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

                //String filtro_fecha_medicion = "";

                if (checkBox1.Checked == true) {

                    if (textBox12.Text.Replace("'", "").Length > 0 && textBox13.Text.Replace("'", "").Length > 0 && textBox25.Text.Replace("'", "").Length > 0 && textBox24.Text.Replace("'", "").Length > 0)
                    {
                        textos_completos = 1;

                        //filtro_fecha_medicion = "DATETIME('now', 'localtime')";

                        ESTATURA = textBox12.Text.Replace("'", "");
                        PESO = textBox13.Text.Replace("'", "");

                        /*RESULTADO MEDICIONES GRASAS*/
                        IMC = textBox25.Text.Replace("'", "");
                        GRASA_CORPORAL = textBox24.Text.Replace("'", "");

                        /*PLIEGUES CUTANEOS*/
                        BICIPITAL = textBox14.Text.Replace("'", "");
                        TRICIPITAL = textBox15.Text.Replace("'", "");
                        SUBESCAPULAR = textBox16.Text.Replace("'", "");

                        SUPRAILIACO = textBox17.Text.Replace("'", "");
                        MUSLO = textBox18.Text.Replace("'", "");
                        ABDOMINAL = textBox19.Text.Replace("'", "");

                        PECHO = textBox20.Text.Replace("'", "");
                        AXILAR = textBox21.Text.Replace("'", "");
                        PIERNA = textBox22.Text.Replace("'", "");
                    }
                }
                else
                {
                    if (checkBox1.Checked == false)
                    {
                        textos_completos = 1;

                        //filtro_fecha_medicion = "";
                    }
                }

                if (textos_completos == 1)
                {

                    if (DvRutUsuario != dv_rut)
                    {
                        MessageBox.Show("¡Rut Mal Ingresado!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        Int32 retorno_socio_id = validaSelect.valida_usuario_existente(RutUsuario);

                        /*ESTE METODO ABRE LA CONEXION Conn.Open()*/
                        GetConexion conexion = new GetConexion();
                        SQLiteConnection Conn = conexion.ObtenerConexion();

                        if (retorno_socio_id == 0)
                        {
                            SQLiteCommand Cmd1 = Conn.CreateCommand();
                            Cmd1.CommandText = "INSERT INTO gym_usuarios(" +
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
                                "GYM_USUARIO_FECHA_CREACION_USUARIO_AUTOMATICO, " +
                                "GYM_USUARIO_FECHA_INGRESO, " +
                                "GYM_USUARIO_FECHA_ACTIVIDAD, " +
                                "GYM_USUARIO_FECHA_CONCRETADO_PAGO, " +
                                "GYM_USUARIO_FECHA_VENCIMIENTO_PAGO, " +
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
                                "GYM_USUARIO_PLIEGUE_PIERNA" +
                                ") VALUES (" +
                                "" + RutUsuario + ", " +
                                "'" + Nombres + "', " +
                                "'" + ApellidoPaterno + "', " +
                                "'" + ApellidoMaterno + "', " +
                                "" + Edad + ", " +
                                "'" + Sexo + "', " +
                                "'" + FonoCelular + "', " +
                                "'" + FonoFijo + "', " +
                                "'" + Email + "', " +
                                "'" + Direccion + "', " +
                                "'" + FotoPerfil + "', " +
                                "DATETIME('now', 'localtime'), " +
                                "'" + FechaIngresoSocio + "', " +
                                "'" + FechaIngresoSocio + "', " +
                                "'" + FechaConcretaPago + "', " +
                                "'" + FechaVencimientoPago + "', " +
                                "" + MontoPago + ", " +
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
                                "'" + PIERNA + "'" +
                                ");";

                            Int32 ResultadoInsert = Cmd1.ExecuteNonQuery();
                            long usuario_id = Conn.LastInsertRowId;
                            Conn.Close();

                            if (ResultadoInsert > 0)
                            {
                                MessageBox.Show("Datos ingresados correctamente.", "Ingreso de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                Conn.Open();

                                SQLiteCommand Cmd2 = Conn.CreateCommand();
                                Cmd2.CommandText = "INSERT INTO gym_pagos(" +
                                    "GYM_PAGO_USUARIO_ID, " +
                                    "GYM_PAGO_FECHA, " +
                                    "GYM_PAGO_MONTO" +
                                    ") VALUES (" +
                                    "" + Convert.ToInt32(usuario_id) + ", " +
                                    "DATETIME('now', 'localtime'), " +
                                    "" + MontoPago + "" +
                                    ");";
                                Cmd2.ExecuteNonQuery();

                                Conn.Close();


                                if (Convert.ToInt32(usuario_id) > 0 && PESO.Length > 0 && ESTATURA.Length > 0 && IMC.Length > 0 && GRASA_CORPORAL.Length > 0)
                                {
                                    Conn.Open();
                                    SQLiteCommand CmdAux = Conn.CreateCommand();
                                    CmdAux.CommandText = "UPDATE gym_usuarios SET GYM_USUARIO_FECHA_MEDICIONES = DATETIME('now', 'localtime') WHERE GYM_USUARIO_ID = " + Convert.ToInt32(usuario_id) + ";";
                                    CmdAux.ExecuteNonQuery();
                                    Conn.Close();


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
                                        "" + Convert.ToInt32(usuario_id) + ", " +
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
                                };
                            }
                            else
                            {
                                MessageBox.Show("Error: No se han ingresado los datos.", "Error Ingreso de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Socio: Rut ya se encuentra registrado en el sistema.", "Validación de Socios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Datos: Debe completar el formulario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else
            {
                MessageBox.Show("Formulario: Debe completar el formulario.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            this.Hide();
            frm1.Show();
        }



        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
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
            textBox9.Text = "";
            textBox10.Text = "";

            textBox11.Text = "";
            textBox12.Text = "";
            textBox13.Text = "";
            textBox14.Text = "";
            textBox15.Text = "";

            textBox16.Text = "";
            textBox17.Text = "";
            textBox18.Text = "";
            textBox19.Text = "";
            textBox20.Text = "";

            textBox21.Text = "";
            textBox22.Text = "";
            textBox24.Text = "";
            textBox25.Text = "";
        }



        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void button8_Click(object sender, EventArgs e)
        {
            MacAddress mac = new MacAddress();
            String mac_address = mac.GetMACAddress();

            MessageBox.Show("Desarrollado por DScode\n Key: " + mac_address + "\n\n Visítanos en: www.dscode.cl", "Acerca DScode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
        }



        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumeros(e);
        }



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TextBox TxtEstatura = textBox12;
                TextBox TxtPeso = textBox13;

                TxtEstatura.Enabled = true;
                TxtPeso.Enabled = true;

                TextBox TxtBICIPITAL = textBox14;
                TextBox TxtTRICIPITAL = textBox15;
                TextBox TxtSUBESCAPULAR = textBox16;

                TxtBICIPITAL.Enabled = true;
                TxtTRICIPITAL.Enabled = true;
                TxtSUBESCAPULAR.Enabled = true;

                TextBox TxtSUPRAILIACO = textBox17;
                TextBox TxtMUSLO = textBox18;
                TextBox TxtABDOMINAL = textBox19;

                TxtSUPRAILIACO.Enabled = true;
                TxtMUSLO.Enabled = true;
                TxtABDOMINAL.Enabled = true;

                TextBox TxtPECHO = textBox20;
                TextBox TxtAXILAR = textBox21;
                TextBox TxtPIERNA = textBox22;

                TxtPECHO.Enabled = true;
                TxtAXILAR.Enabled = true;
                TxtPIERNA.Enabled = true;

                TextBox TxtIMC = textBox25;
                //TextBox TxtGRASACORPORAL = textBox24;

                TxtIMC.Enabled = true;
                //TxtGRASACORPORAL.Enabled = true;


                Button btnCalculo = button2;
                Button btnIMC = button3;
                RadioButton radioFormulaDurnin = radioButton3;
                RadioButton radioFormulaJackson = radioButton4;
                RadioButton radioFormulaNormal = radioButton5;

                btnCalculo.Enabled = true;
                radioFormulaDurnin.Enabled = true;
                radioFormulaJackson.Enabled = true;
                radioFormulaNormal.Enabled = true;
                btnIMC.Enabled = true;
            }
            else
            {
                if (checkBox1.Checked == false)
                {
                    TextBox TxtEstatura = textBox12;
                    TextBox TxtPeso = textBox13;

                    TxtEstatura.Enabled = false;
                    TxtPeso.Enabled = false;

                    TxtEstatura.Text = "";
                    TxtPeso.Text = "";

                    TextBox TxtBICIPITAL = textBox14;
                    TextBox TxtTRICIPITAL = textBox15;
                    TextBox TxtSUBESCAPULAR = textBox16;

                    TxtBICIPITAL.Enabled = false;
                    TxtTRICIPITAL.Enabled = false;
                    TxtSUBESCAPULAR.Enabled = false;

                    TxtBICIPITAL.Text = "";
                    TxtTRICIPITAL.Text = "";
                    TxtSUBESCAPULAR.Text = "";

                    TextBox TxtSUPRAILIACO = textBox17;
                    TextBox TxtMUSLO = textBox18;
                    TextBox TxtABDOMINAL = textBox19;

                    TxtSUPRAILIACO.Enabled = false;
                    TxtMUSLO.Enabled = false;
                    TxtABDOMINAL.Enabled = false;

                    TxtSUPRAILIACO.Text = "";
                    TxtMUSLO.Text = "";
                    TxtABDOMINAL.Text = "";

                    TextBox TxtPECHO = textBox20;
                    TextBox TxtAXILAR = textBox21;
                    TextBox TxtPIERNA = textBox22;

                    TxtPECHO.Enabled = false;
                    TxtAXILAR.Enabled = false;
                    TxtPIERNA.Enabled = false;

                    TxtPECHO.Text = "";
                    TxtAXILAR.Text = "";
                    TxtPIERNA.Text = "";

                    TextBox TxtIMC = textBox25;
                    //TextBox TxtGRASACORPORAL = textBox24;

                    TxtIMC.Enabled = false;
                    //TxtGRASACORPORAL.Enabled = false;

                    TxtIMC.Text = "";
                    //TxtGRASACORPORAL.Text = "";


                    Button btnCalculo = button2;
                    Button btnIMC = button3;
                    RadioButton radioFormulaDurnin = radioButton3;
                    RadioButton radioFormulaJackson = radioButton4;
                    RadioButton radioFormulaNormal = radioButton5;

                    btnCalculo.Enabled = false;
                    radioFormulaDurnin.Enabled = false;
                    radioFormulaJackson.Enabled = false;
                    radioFormulaNormal.Enabled = false;
                    btnIMC.Enabled = false;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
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

            //if (textBox14.Text != "") { if (textBox14.Text.Substring(0, 1) != ",") { P_bicipital = Convert.ToDouble(textBox14.Text); }; };
            //if (textBox15.Text != "") { if (textBox15.Text.Substring(0, 1) != ",") { P_tricipital = Convert.ToDouble(textBox15.Text); }; };
            //if (textBox16.Text != "") { if (textBox16.Text.Substring(0, 1) != ",") { P_subescapular = Convert.ToDouble(textBox16.Text); }; };
            //if (textBox17.Text != "") { if (textBox17.Text.Substring(0, 1) != ",") { P_suprailiaco = Convert.ToDouble(textBox17.Text); }; };
            //if (textBox18.Text != "") { if (textBox18.Text.Substring(0, 1) != ",") { P_muslo = Convert.ToDouble(textBox18.Text); }; };
            //if (textBox19.Text != "") { if (textBox19.Text.Substring(0, 1) != ",") { P_abdominal = Convert.ToDouble(textBox19.Text); }; };
            //if (textBox20.Text != "") { if (textBox20.Text.Substring(0, 1) != ",") { P_pecho = Convert.ToDouble(textBox20.Text); }; };
            //if (textBox21.Text != "") { if (textBox21.Text.Substring(0, 1) != ",") { P_axilar = Convert.ToDouble(textBox21.Text); }; };
            //if (textBox22.Text != "") { if (textBox22.Text.Substring(0, 1) != ",") { P_pierna = Convert.ToDouble(textBox22.Text); }; };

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
            if (radioButton3.Checked == true)
            {

                if (radioButton1.Checked == true || radioButton2.Checked == true)
                {
                    if (EdadUsuario > 0)
                    {
                        if (P_bicipital > 0 && P_tricipital > 0 && P_subescapular > 0 && P_suprailiaco > 0)
                        {
                            double valorGrasaCorporal = formulas.Formula4Pliegues(EdadUsuario, SexoUsuario, P_bicipital, P_tricipital, P_subescapular, P_suprailiaco);
                            textBox24.Text = valorGrasaCorporal.ToString().Replace('.',',');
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
            if (radioButton4.Checked == true)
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

        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            function.SoloNumerosComas(e);
        }

        private void textBox13_KeyPress(object sender, KeyPressEventArgs e)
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

        private void Form2_Load(object sender, EventArgs e)
        {
            //this.MinimumSize = new System.Drawing.Size(1355, 608);
            //this.StartPosition = FormStartPosition.CenterParent;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int w = Width >= screen.Width ? screen.Width : (screen.Width + Width) / 3;
            int h = Height >= screen.Height ? screen.Height : (screen.Height + Height) / 4;

            this.Location = new Point((screen.Width - w) / 6, (screen.Height - h) / 8);
            this.Size = new Size(w, h);
        }
    }
}
