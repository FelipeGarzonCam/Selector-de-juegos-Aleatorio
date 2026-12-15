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
    public partial class About : Form
    {
        public About()
        {            
            InitializeComponent();
        }
        private void About_Load(object sender, EventArgs e)//lee y muestra el archivo About
        {
            AboutText.BackColor = Color.FromArgb(50,0,0,0);
            AboutText.Text=String.Empty;
            List<string> about = new List<string>();
            var Path = Directory.GetCurrentDirectory();
            StreamReader Lector = File.OpenText(Path + "//Archivo//About.mrf");
            string linea = "";
            while ((linea = Lector.ReadLine()) != null)
            {
                AboutText.Text += linea + "\r\n";
                about.Add(linea);

            }
            Lector.Close();
        }

        private void Volver_Click(object sender, EventArgs e)//cierra el formulario y regresa al formulario principal
        {
            Close();
            AboutText.Text = String.Empty;
        }
        private void pictureBox2_Click(object sender, EventArgs e)//Ejecuta el link de Telegram
        {
            Process.Start("explorer", "https://t.me/joinchat/DrbXpXG9wdM0ZjFh");
        }
       
    }
}
