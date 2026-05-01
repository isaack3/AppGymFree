using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGymFree
{
    class FormulasPliegues
    {

        public Tuple<int, int> GetMultipleValue()
        {
            return Tuple.Create(1, 2);
        }
        




        public Tuple<double, double> ObtenerFormulaDurninWomesrsley(Int32 edad, String sexo)
        {
            double c = 0;
            double m = 0;

            if (sexo == "M")
            {

                if (edad >= 16 && edad <= 19)
                {
                    c = 1.1620;
                    m = 0.0630;
                }

                if (edad >= 20 && edad <= 29)
                {
                    c = 1.1631;
                    m = 0.0632;
                }

                if (edad >= 30 && edad <= 39)
                {
                    c = 1.1422;
                    m = 0.0544;
                }

                if (edad >= 40 && edad <= 49)
                {
                    c = 1.1620;
                    m = 0.0700;
                }

                if (edad >= 50)
                {
                    c = 1.1715;
                    m = 0.0779;
                }
            }




            if (sexo == "F")
            {

                if (edad >= 16 && edad <= 19)
                {
                    c = 1.1549;
                    m = 0.0678;
                }

                if (edad >= 20 && edad <= 29)
                {
                    c = 1.1599;
                    m = 0.0717;
                }

                if (edad >= 30 && edad <= 39)
                {
                    c = 1.1423;
                    m = 0.0632;
                }

                if (edad >= 40 && edad <= 49)
                {
                    c = 1.1333;
                    m = 0.0612;
                }

                if (edad >= 50)
                {
                    c = 1.1339;
                    m = 0.0645;
                }
            }
            return Tuple.Create(c, m);
        }





        public double PorcentajeGrasa(double densidad_corporal)
        {
            double factor_a = 4.95;
            double factor_b = 4.5;

            double porcentaje_grasa = ((factor_a / densidad_corporal ) - factor_b) * 100;
            //MessageBox.Show("densidad_corporal: " + densidad_corporal  + " / porcentaje_grasa: " + porcentaje_grasa);
            return porcentaje_grasa;
        }





        public double Formula4Pliegues(Int32 edad, String sexo, double bicep, double tricep, double subescapular, double suprailiaco)
        {
            //RETURN C Y M
            Tuple<double, double> resultadoCM = ObtenerFormulaDurninWomesrsley(edad, sexo);
            double c = resultadoCM.Item1;
            double m = resultadoCM.Item2;

            double suma_pliegues = Convert.ToDouble(bicep) + Convert.ToDouble(tricep) + Convert.ToDouble(subescapular) + Convert.ToDouble(suprailiaco);
            double densidad_corporal = Convert.ToDouble(c) - (Convert.ToDouble(m) * Math.Log(suma_pliegues, 10));
            //MessageBox.Show("suma_pliegues: " + suma_pliegues + " / densidad_corporal: " + densidad_corporal);
            double porcentaje_grasa = PorcentajeGrasa(densidad_corporal);

            return Math.Round(porcentaje_grasa, 3);
            //return porcentaje_grasa;
        }



        public double Formula3PlieguesHombres(Int32 edad, double muslo, double pectoral, double abdomen)
        {
            double c = 1.1093800;
            double m = 0.0008267;

            double factor_a = 0.0000016;
            double factor_b = 0.0002574;

            double suma_pliegues = Convert.ToDouble(muslo) + Convert.ToDouble(pectoral) + Convert.ToDouble(abdomen);

            double densidad_corporal = Convert.ToDouble(c) - (Convert.ToDouble(m) * suma_pliegues) + (factor_a * Math.Pow(suma_pliegues, 2)) - (factor_b * edad);

            double porcentaje_grasa = PorcentajeGrasa(densidad_corporal);
            //MessageBox.Show("suma_pliegues: " + suma_pliegues + " / densidad_corporal: " + densidad_corporal);
            return Math.Round(porcentaje_grasa, 3);
            //return porcentaje_grasa;
        }


        public double Formula3PlieguesMujeres(Int32 edad, double muslo, double tricep, double suprailiaco)
        {
            double c = 1.0994921;
            double m = 0.0009929;

            double factor_a = 0.0000023;
            double factor_b = 0.0001392;

            double suma_pliegues = Convert.ToDouble(muslo) + Convert.ToDouble(tricep) + Convert.ToDouble(suprailiaco);
            //MessageBox.Show("suma_pliegues: " + suma_pliegues.ToString());
            //MessageBox.Show("c: " + c);
            //MessageBox.Show("calculo 1: " + Convert.ToDouble(m) * suma_pliegues);
            //MessageBox.Show("calculo 2: " + factor_a * Math.Pow(suma_pliegues, 2));
            //MessageBox.Show("calculo 3: " + factor_b * edad);

            double densidad_corporal = Convert.ToDouble(c) - (Convert.ToDouble(m) * suma_pliegues) + (factor_a * Math.Pow(suma_pliegues, 2)) - (factor_b * edad);
            //MessageBox.Show("densidad_corporal: " + densidad_corporal);

            double porcentaje_grasa = PorcentajeGrasa(densidad_corporal);
            //MessageBox.Show("suma_pliegues: " + suma_pliegues + " / densidad_corporal: " + densidad_corporal);
            return Math.Round(porcentaje_grasa, 3);
            //return porcentaje_grasa;
        }



        public double IndiceMasaCorporal(double peso, double estatura)
        {
            double imc = (peso / Math.Pow(estatura, 2));
            return Math.Round(imc, 3);
        }
    }
}
