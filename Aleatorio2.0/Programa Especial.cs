using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Aleatorio2._0
{
    
    public partial class Programa_Especial : Form
    {
        
        public Programa_Especial()
        {
          InitializeComponent();
        }
        private void DirectorioE_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }
        private void DirectorioE_DragDrop(object sender, DragEventArgs e)// Lee y muestra la direccion del programa especial
        {
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            DirectorioEs.Text = archivos[0];
        }       
        public string GetDirecctorioEs()
        {
            return DirectorioEs.Text;
        }
        
        private void ValidaciónE()//Valida que exista una direccion 
        {
            var vrf =!string.IsNullOrEmpty(DirectorioEs.Text);
            AcepVolverEs.Enabled = vrf;
        }     

        private void Cancelar_Click(object sender, EventArgs e)//cierra el formulario y NO guarda nada
        {
            Close();
        }
        private void DirectorioEs_TextChanged(object sender, EventArgs e)
        {
            ValidaciónE();
        }
        private void AcepVolverEs_Click(object sender, EventArgs e)//guarda la direccion y cierra el formulario
        {
            var Path = Directory.GetCurrentDirectory();
            string rutaArchivo = Path + "//Archivo//DirEspecial.mrf";
            if (File.Exists(rutaArchivo))//Si ya existe un archvio lo elimina y crea uno con la direccion nueva
            {
                File.Delete(rutaArchivo);
                var path = Directory.GetCurrentDirectory();
                StreamWriter DirJuegos = new StreamWriter(path + "//Archivo//DirEspecial.mrf", true);
                DirJuegos.WriteLine(DirectorioEs.Text);
                DirJuegos.Close();
            }
            else//Si no existe el archivo lo crea con la direccion nueva
            {
                var path = Directory.GetCurrentDirectory();
                StreamWriter DirJuegos = new StreamWriter(path + "///Archivo/DirEspecial.mrf", true);
                DirJuegos.WriteLine(DirectorioEs.Text);
                DirJuegos.Close();
            }
            Thread.Sleep(500);            
            MessageBox.Show(GetDirecctorioEs(),"El Programa Se Agrego Correctamente");//Mensaje de confirmacion
            Thread.Sleep(500);            
            Close();       

        }
        
    }
}
