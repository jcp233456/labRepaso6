using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labRepaso6
{
    internal class propiedad
    {
        string numcasa;
        string dpidueño;
        decimal cuotamantenimiento;

        public string Numcasa { get => numcasa; set => numcasa = value; }
        public string Dpidueño { get => dpidueño; set => dpidueño = value; }
        public decimal Cuotamantenimiento { get => cuotamantenimiento; set => cuotamantenimiento = value; }
    }
}
