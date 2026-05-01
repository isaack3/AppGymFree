using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGymFree
{
    class Funciones
    {
        public string Digito(int rut)
        {
            int suma = 0;
            int multiplicador = 1;
            while (rut != 0)
            {
                multiplicador++;
                if (multiplicador == 8)
                    multiplicador = 2;
                suma += (rut % 10) * multiplicador;
                rut = rut / 10;
            }
            suma = 11 - (suma % 11);
            if (suma == 11)
            {
                return "0";
            }
            else if (suma == 10)
            {
                return "K";
            }
            else
            {
                return suma.ToString();
            }
        }






        public void SoloNumeros(KeyPressEventArgs key)
        {
            if (Char.IsDigit(key.KeyChar))
            {
                key.Handled = false;
            }
            else
              if (Char.IsControl(key.KeyChar))
            {
                key.Handled = false;
            }
            else
            {
                key.Handled = true;
            }
        }





        public void SoloNumerosComas(KeyPressEventArgs key)
        {
            if (Char.IsDigit(key.KeyChar) ||  key.KeyChar == ',')
            {
                key.Handled = false;
            }
            else
              if (Char.IsControl(key.KeyChar))
            {
                key.Handled = false;
            }
            else
            {
                key.Handled = true;
            }
        }
    }
}
