using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace labRepaso6
{
    public partial class Form1 : Form
    {
        List<object> datos = new List<object>();
        List<propietario> propietarios=new List<propietario>();
        List<propiedad>propiedades=new List<propiedad>();
        
        public Form1()
        {
            InitializeComponent();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LeerPropietarios();
            LeerPropiedades();
            mostrarPropietarios();



        }
        private void mostrarPropietarios()
        {
            datos.Clear();

            foreach (propiedad p in propiedades)
            {
                foreach (propietario pr in propietarios)
                {
                    if (p.Dpidueño == pr.Dpi)
                    {
                        datos.Add(new
                        {
                            pr.Nombre,
                            pr.Apellido,
                            Casa = p.Numcasa,
                            Cuota = p.Cuotamantenimiento
                        });
                    }
                }
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = datos;
        }

        private void LeerPropietarios()
        {
            string fileName = "Propietarios.txt";
            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);



            while (reader.Peek() > -1)

            {
                propietario leerpropietario = new propietario();
                leerpropietario.Dpi = reader.ReadLine();
                leerpropietario.Nombre = reader.ReadLine();
                leerpropietario.Apellido = reader.ReadLine();


                propietarios.Add(leerpropietario);
            }
            reader.Close();
            mostrarPropietarios();

        }

        private void LeerPropiedades()
        {
            string fileName = "Propiedades.txt";
            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);



            while (reader.Peek() > -1)

            {
                propiedad leerpropiedad = new propiedad();
                leerpropiedad.Numcasa = reader.ReadLine();
                leerpropiedad.Dpidueño= reader.ReadLine();
                
                leerpropiedad.Cuotamantenimiento = Convert.ToInt16(reader.ReadLine());


                propiedades.Add(leerpropiedad);
            }
            reader.Close();
            mostrarPropietarios();

        }

        private void buttonOrdenar_Click(object sender, EventArgs e)
        {
            propiedades = propiedades.OrderBy(p => p.Cuotamantenimiento).ToList();
            mostrarPropietarios();
        }
    }
}
