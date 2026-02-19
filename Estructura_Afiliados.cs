using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja_de_Compensacion
{
    class Estructura_Afiliados
    {
        public string TipoIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        public string Nombre { get; set; }
        public decimal Salario { get; set; }
        public int Estrato { get; set; }
        public bool AfiliadoSisben { get; set; }
        public decimal ValorSubsidio { get; set; }
        public DateTime FechaAfiliacion { get; set; }
        public string tipoEstructura { get; set; }

        public void CalcularSubsidio()
        {
            decimal subsidio = 0;

            if (AfiliadoSisben) // Si está en SISBEN
            {
                switch (Estrato)
                {
                    case 1: subsidio = 450000; break;
                    case 2: subsidio = 350000; break;
                    case 3: subsidio = 250000; break;
                    case 4: subsidio = 150000; break;
                    default: subsidio = 0; break;
                }

                if (Salario < 500000)
                {
                    subsidio += 50000; // Bono adicional por salario bajo
                }
            }
            else // Si NO está en SISBEN
            {
                switch (Estrato)
                {
                    case 1: subsidio = 300000; break;
                    case 2: subsidio = 200000; break;
                    case 3: subsidio = 100000; break;
                    case 4: subsidio = 50000; break;
                    default: subsidio = 0; break;
                }

                if (Salario < 1000000)
                {
                    subsidio += 150000;
                }
            }

            ValorSubsidio = subsidio; // Guardar resultado
        }
    }
}

