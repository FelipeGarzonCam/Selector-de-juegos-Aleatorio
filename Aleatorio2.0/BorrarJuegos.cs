using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Aleatorio2._0
{
    public partial class BorrarJuegos : Form
    {        
        public BorrarJuegos()
        {
            InitializeComponent();
        }
        List<string> Opciones = new List<string>();//Lista Nombres de juegos
        List<string> Direcciones = new List<string>();//Lista direccion de juegos       
        
        public void BorrarJuegos_Load(object sender, EventArgs e)
        {
            
            MostrarL();
            tbName.Clear();
            Directorio.Clear();
        }
        private void MostrarL()//Lee los archivos y guarda los datos en las listas 
        {
            Opciones.Clear();
            Direcciones.Clear();
            checkedListBox.Items.Clear();
            try
            {
                var Path = Directory.GetCurrentDirectory();
                StreamReader Lector = File.OpenText(Path + "//Archivo//NomJuegos.mrf");
                string linea = "";

                while ((linea = Lector.ReadLine()) != null)
                {
                    checkedListBox.Items.Add(linea);
                    Opciones.Add(linea);
                }
                Lector.Close();
                StreamReader Direc = File.OpenText(Path + "//Archivo//DirJuegos.mrf");
                string lineas = "";
                while ((lineas = Direc.ReadLine()) != null)
                {
                    Direcciones.Add(lineas);
                }
                Direc.Close();

                CantJuegos.Text = "Tienes "+ Opciones.Count +" juegos enlistados";
            }
            catch
            {
                checkedListBox.Enabled = false;
               
            }
        }
        String Seleccionado;
        String DirecSelec;
        public void checkedListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indice = checkedListBox.SelectedIndex;
            if (indice == -1)
            {
                indice = 0;
            }
            else
            {
                if (checkedListBox.GetItemChecked(indice) == true)//Si se selecciona una opcion 
                {
                    tbName.Clear();
                    Seleccionado = Opciones[indice];
                    tbName.Text += Seleccionado;
                    Directorio.Clear();
                    if (checkedListBox.CheckedItems.Count >= 2)
                    {
                        checkedListBox.ClearSelected();
                    }
                    
                    try
                    {
                        DirecSelec = Direcciones[indice];
                        Directorio.Text = DirecSelec;
                    }
                    catch
                    {
                        Directorio.Clear();
                    }
                }
            }
            
            if (indice != -1)
            {                               
               groupBox1.Enabled = true;
               tbName.Enabled = true;
               Directorio.Enabled = true;
               BorrarJuego.Enabled = true;
            }
        }        
        private void AcepVolver_Click(object sender, EventArgs e)//borra, los archivos y crea nuevos con la modificacion
        {
            string Select = Seleccionado;
            string selectdir = DirecSelec;
            Opciones.Remove(Select);
            Opciones.Add(tbName.Text);
            Direcciones.Remove(selectdir);
            Direcciones.Add(Directorio.Text);
            eliminartodo();
            Thread.Sleep(50);
            rearmar();
            Opciones.Clear();
            Direcciones.Clear();
            MessageBox.Show("Se ha modificado satisfactoriamente el juego");                      
            Select = "";
            selectdir = "";
            tbName.Clear();
            Directorio.Clear();
            MostrarL();
        }        

        public void rearmar()
        {            
            var Path = Directory.GetCurrentDirectory();
            StreamWriter NomJuegos = new StreamWriter(Path + "//Archivo//NomJuegos.mrf", true);//guarda el nuevo archivo con los juegos
            foreach(String Op in Opciones)
            NomJuegos.WriteLine(Op);
            NomJuegos.Close();

            var path = Directory.GetCurrentDirectory();
            StreamWriter DirJuegos = new StreamWriter(path + "//Archivo//DirJuegos.mrf", true);//guarda el nuevo archivo con las direcciones
            foreach (String Dir in Direcciones)
            DirJuegos.WriteLine(Dir);
            DirJuegos.Close();
        }
        public void eliminartodo()//Elimina los dos archivos pertenecientes a los nombres y direciones de los juegos
        {
            var path = Directory.GetCurrentDirectory();
            string rutaNom = path + "//Archivo//NomJuegos.mrf";
            string rutaDir = path + "//Archivo//DirJuegos.mrf";
            File.Delete(rutaNom);
            File.Delete(rutaDir);           
        }
        private void Validación()//Valida que los dos campos de "agregar Juego" contengan información
        {
            var vr = !string.IsNullOrEmpty(tbName.Text) && !string.IsNullOrEmpty(Directorio.Text);
            AcepVolver.Enabled = vr;
            CancelarAgre.Enabled = vr;
        }
        private void tbName_TextChanged(object sender, EventArgs e)
        {
            Validación();
        }
        private void Directorio_TextChanged(object sender, EventArgs e)
        {
            Validación();
        }
        public string GetDirecctorio()
        {
            return Directorio.Text;
        }
        public string GetNombre()
        {
            return tbName.Text;
        }

        private void CancelarAgre_Click(object sender, EventArgs e)
        {
            tbName.Clear();
            Directorio.Clear();
            checkedListBox.Items.Clear();
            MostrarL();
        }

        private void BorrarTodo_Click(object sender, EventArgs e)//borra los dos archivos con los datos del juegos-pregunta antes
        {
            MessageBoxButtons botones = MessageBoxButtons.OKCancel;
            DialogResult dr = MessageBox.Show("Esta acción NO se puede revertir y deberás agregar los juegos de nuevo", 
                "¿Seguro que desea borrar todos los juegos?", botones, MessageBoxIcon.Exclamation);
            if (dr == DialogResult.OK)
            {
                eliminartodo();
                Opciones.Clear();
                Direcciones.Clear();
                Close(); 
            }
        }

        private void Volver_Click(object sender, EventArgs e)//cierra el form
        {
            Opciones.Clear();
            Direcciones.Clear();           
            Close();
        }

        private void BorrarJuego_Click(object sender, EventArgs e)//Borra el juego seleccionado
        {
            
            MessageBoxButtons botones = MessageBoxButtons.OKCancel;
            DialogResult dr = MessageBox.Show("¿Seguro que desea borrar " + Seleccionado + "?", Seleccionado, botones, MessageBoxIcon.Exclamation);
            if (dr == DialogResult.OK)
            {
                string Select = Seleccionado;
                string selectdir = DirecSelec;
                Opciones.Remove(Select);                
                Direcciones.Remove(selectdir);
                eliminartodo();
                Thread.Sleep(50);
                rearmar();
                Opciones.Clear();
                Direcciones.Clear();
                //MessageBox.Show("Se ha borrado satisfactoriamente el juego");
                Select = "";
                selectdir = "";                
                MostrarL();
                tbName.Clear();
                Directorio.Clear();
            }
        }
        private void pictureBox2_Click(object sender, EventArgs e)//Abre El link de Telegram
        {
            Process.Start("explorer", "https://t.me/joinchat/DrbXpXG9wdM0ZjFh");
        }
    }

}
