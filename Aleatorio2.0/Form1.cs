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
using System.Runtime.InteropServices;
using SlimDX.DirectInput;


namespace Aleatorio2._0
{

    public partial class SeleccionadorDeJuegosAleatorio : Form
    {
        Programa_Especial PE = new Programa_Especial();
        About about = new About();        
        BorrarJuegos Borrarjuegos = new BorrarJuegos();
        public SeleccionadorDeJuegosAleatorio()
        {
            InitializeComponent();
            Volumen();
            MostrarL();
            VerificadorEsp();
            GetSticks();
            Sticks = GetSticks();
            timer1.Enabled = true;

        }
        //SharpDX.XInput.BatteryInformation         
        DirectInput Input = new DirectInput();
        Joystick stick;
        Joystick[] Sticks;
        bool mouseClicked = false;

        int yValue = 0;
        int xValue = 0;
        int zValue = 0;


        [DllImport("user32.dll", CharSet = CharSet.Auto)]

        public static extern void mouse_event(uint flag, uint _x, uint _y, uint btn, uint exInfo);
        private const int MOUSEEVENT_LEFTDOWN = 0x02;
        private const int MOUSEEVENT_LEFTUP = 0x04;



        public Joystick[] GetSticks()
        {
            List<Joystick> sticks = new List<Joystick>();
            foreach (DeviceInstance device in Input.GetDevices(DeviceClass.GameController, DeviceEnumerationFlags.AttachedOnly))
            {
                try
                {
                    stick = new Joystick(Input, device.InstanceGuid);
                    stick.Acquire();

                    foreach (DeviceObjectInstance deviceObject in stick.GetObjects())
                    {
                        if ((deviceObject.ObjectType & ObjectDeviceType.Axis) != 0)
                        {
                            stick.GetObjectPropertiesById((int)deviceObject.ObjectType).SetRange(-100, 100);
                        }
                    }
                    sticks.Add(stick);
                }
                catch (DirectInputException)
                {

                }
            }
            return sticks.ToArray();
        }

        void stickHandle(Joystick stick, int id)
        {
            JoystickState state = new JoystickState();
            state = stick.GetCurrentState();

            yValue = state.Y;
            xValue = state.X;
            zValue = state.Z;
            MouseMove(xValue, yValue);

            bool[] buttons = state.GetButtons();

            if (id == 0)
            {
                if (buttons[0])
                {
                    if (mouseClicked == false)
                    {
                        mouse_event(MOUSEEVENT_LEFTDOWN, 0, 0, 0, 0);
                        mouseClicked = true;
                    }
                }
                else
                {
                    if (mouseClicked == true)
                    {
                        mouse_event(MOUSEEVENT_LEFTUP, 0, 0, 0, 0);
                        mouseClicked = false;
                    }
                }
            }
        }

        public void MouseMove(int posx, int posy)
        {
            Cursor.Position = new Point(Cursor.Position.X + posx, Cursor.Position.Y + posy);
            Cursor.Clip = new Rectangle(this.Location, this.Size);
        }


        private void timer1_Tick_1(object sender, EventArgs e)
        {
            for (int i = 0; i < Sticks.Length; i++)
            {
                stickHandle(Sticks[i], i);
            }
        }    

        public void VerificadorEsp()//Verificar si existe el archivo de un program especial 
        {
            var Path = Directory.GetCurrentDirectory();
            string rutaArchivo = Path+ "//Archivo//DirEspecial.mrf";
            if (File.Exists(rutaArchivo))
            {
                Especial.Enabled = false;
                BorrarEps.Enabled = true;
                LanzadorPE.Enabled = true;
            }
            else
            {
                Especial.Enabled = true;
                LanzadorPE.Enabled = false;
                BorrarEps.Enabled = false;
            }          
        }                 
        public void MostrarLCaller()
        {
            MostrarL();
        }
        List<string> Opciones = new List<string>();//Lista Nombres de juegos
        List<string> Direcciones = new List<string>();//Lista direccion de juegos
        private void MostrarL()
        {            
            MostrarLista.Text = "";
            MostrarLista.BackColor = Color.FromArgb(30, 0, 0, 0);            
            Selector.Enabled = true;
           
            try //Si existen los dos archivos, los pasa a las dos listas y muestra los nombres 
            {
                var Path = Directory.GetCurrentDirectory();

                StreamReader Lector = File.OpenText(Path + "//Archivo//NomJuegos.mrf");
                string linea = "";
                while ((linea = Lector.ReadLine()) != null)
                {
                    MostrarLista.Text += linea + "\r\n";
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
                if(Opciones.Count >= 25)
                {
                    Masde.Enabled = true;
                    Masde.Text = "Hay "+ Opciones.Count + " juegos agregados pero solo se muestran 25";
                }
                else 
                { 
                    Masde.Enabled = false;
                }
               NumJuegos.Text = "" + Opciones.Count ;
                if (Opciones.Count == 0)
                {
                    Borrarjuegos.eliminartodo();
                }
            }
            catch //Si no exiten muestra este mensaje
            {
                ModJuegos.Enabled = false;
                Selector.Enabled = false;
                MostrarLista.Text = "No hay juegos enlistados, por favor agrega tus juegos para comenzar";
                NumJuegos.Visible = false;
            }
            
        }
        public void reiniciar()//limpia todos los registros 
        {
             int Cantidad = (Opciones.Count);
            Opciones.RemoveRange(0,Cantidad);            
            Direcciones.RemoveRange(0, Cantidad);
            MostrarLista.Text = String.Empty;
            Opciones.Clear();
            Direcciones.Clear();
            MostrarL();          
        }
        int VolEnabled = 0;
        public void caracola()//ejecuta el sonido de la "caracola magica"
        {
            Caracola.Visible = true;
            var Patht = Directory.GetCurrentDirectory();
            System.Media.SoundPlayer Sound = new System.Media.SoundPlayer(Patht + "//Sonidos//Caracola.wav");
            switch (VolEnabled)
            {
                case 0:
                    Sound.Stop();
                    break;
                case 1:
                    Sound.Play();
                    break;
            }
        }
        public void Seleccionador()//selecciona el juego
        {
            Random();
            caracola();            
        }
        public void Volumen()//verifica si el sonido esta activo 
        {
            var path = Directory.GetCurrentDirectory();
            StreamReader rutaVol = File.OpenText(path + "//Archivo//Vol.b");

            VolEnabled = Convert.ToInt32(rutaVol.ReadLine());

            switch (VolEnabled)
            {
                case 0:
                    BtVol.Enabled = false;
                    BtVol.Visible = false;
                    VolApa.Enabled = true;
                    VolApa.Visible = true;                    
                    break;
                case 1:
                    BtVol.Enabled = true;
                    BtVol.Visible = true;
                    VolApa.Enabled = false;
                    VolApa.Visible = false;                    
                    break;
            }
            rutaVol.Close();
        }

        public void Selector_Click(object sender, EventArgs e)
        {
           Seleccionador();        
        }
        int Anterior = -1;//Numero generado previamente
        int generado = 0;//Numero de la posicion elegida
        public void Random()//Genera un numero random teniendo como rango la cantidad de juegos enlistados
        {
            int Cantidad = (Opciones.Count);
            Random random = new Random();
            generado = random.Next(0, Cantidad);
            String Resultado = Opciones[generado];
            Resultador.Text += Resultado;

            if(generado == Anterior && Cantidad != 1)//Si el juego elegido es el mismo que se eligio la ultima vez, se eliguira otro 
            {
                Resultador.Clear();
                Random();
            }
            Selector.Enabled = false;
            desertor.Enabled = true;
            Ejecutor.Enabled = true;            
        }
        private void desertor_Click(object sender, EventArgs e)//Desertor = Probar de nuevo
        {
            Anterior = generado;//guarda en nombre del juego anteriormente seleccionado
            Resultador.Clear();
            Seleccionador();
        }
        public void Ejecutor_Click(object sender, EventArgs e)//Ejecuta el juego seleccionado
        {            
            String ResultadoL = Direcciones[generado];
            Process.Start(new ProcessStartInfo(@ResultadoL) { UseShellExecute = true });
            Thread.Sleep(100);
            Environment.Exit(-1);
        }
        private void AcepVolver_Click(object sender, EventArgs e)//Guarda la direccion y el nombre del juego
        {
            ModJuegos.Enabled = true;
            var Path = Directory.GetCurrentDirectory();
            StreamWriter NomJuegos = new StreamWriter(Path + "//Archivo//NomJuegos.mrf", true);
            NomJuegos.WriteLine(tbName.Text);
            NomJuegos.Close();

            var path = Directory.GetCurrentDirectory();
            StreamWriter DirJuegos = new StreamWriter(path + "//Archivo//DirJuegos.mrf", true);
            DirJuegos.WriteLine(Directorio.Text);
            DirJuegos.Close();

            Thread.Sleep(500);
            
//            MessageBox.Show("El juego "+GetNombre() + "\r ubicado en " + GetDirecctorio() + " Se agrego Correctamente ", "El Juego Se Agrego Correctamente");// Mensaje de verificación de guardado
            Thread.Sleep(100);
            Directorio.Clear();
            tbName.Clear();
            MostrarLista.Text = String.Empty;
            Thread.Sleep(100);
            Opciones.Clear();
            Direcciones.Clear();
            MostrarL();
            
        }
        private void CancelarAgre_Click(object sender, EventArgs e)//Limpia los datos de agregar juego
        {
            tbName.Clear();
            Directorio.Clear();
           
        }
        public string GetDirecctorio()
        {
            return Directorio.Text;
        }
        public string GetNombre()
        {
            return tbName.Text;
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
       private void Directorio_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect= DragDropEffects.All;
        }

        private void Directorio_DragDrop(object sender, DragEventArgs e)//Registra los datos de los juegos arrastrados y soltados
        {
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop) ;           
            string filename = Path.GetFileNameWithoutExtension(archivos[0]);
            tbName.Text = filename;
            Directorio.Text = archivos[0];
        }        
        private void Especial_Click(object sender, EventArgs e)//Agrega programa especial
        {
            PE.ShowDialog();
            VerificadorEsp();
        }
        List<string> DireccionEsp = new List<string>();//Lista 
        private void LanzadorPE_Click(object sender, EventArgs e)//guarda la direccion del programa especial
        {
            var Path = Directory.GetCurrentDirectory();
            StreamReader DirEsp = File.OpenText(Path + "//Archivo//DirEspecial.mrf");
            string lineas = "";
            while ((lineas = DirEsp.ReadLine()) != null)
            {
                DireccionEsp.Add(lineas);
                Process.Start(new ProcessStartInfo(@lineas) { UseShellExecute = true });                
            }            
            DirEsp.Close();      
        }       

        private void BorrarEps_Click_1(object sender, EventArgs e)//Elimina el archivo de la direcion del programa especial
        {
            var path = Directory.GetCurrentDirectory();
            string ruta = path + "//Archivo//DirEspecial.mrf";
            File.Delete(ruta);
            Thread.Sleep(100);
            MessageBox.Show("El Programa Fue Eliminado De La Lista");
            VerificadorEsp();
        }
        private void About_Click(object sender, EventArgs e)//Ejecuta la ventana de About
        {
            about.ShowDialog();            
        }
        private void label2_Click(object sender, EventArgs e)//Ejecuta la ventana de About
        {
            about.ShowDialog();
        }
        public void eliminartodo()//Elimina los dos archivos pertenecientes a los nombres y direciones de los juegos
        {

            var path = Directory.GetCurrentDirectory();
            string rutaNom = path + "//Archivo//NomJuegos.mrf";
            string rutaDir = path + "//Archivo//DirJuegos.mrf";
            File.Delete(rutaNom);
            File.Delete(rutaDir);
            MessageBox.Show("Se han eliminado exitosamente todos los juegos");
            Ejecutor.Enabled = false;
            Resultador.Clear();
            desertor.Enabled = false;
            reiniciar();
        }      

        public void button4_Click(object sender, EventArgs e)//llama a "eliminar todo"
        {       
            Borrarjuegos.ShowDialog();
            try
            {
                if (Opciones.Count == 0)
                {
                    Borrarjuegos.eliminartodo();
                }
            }
            catch { }
            Ejecutor.Enabled = false;
            Caracola.Visible = false;
            desertor.Enabled = false;
            Selector.Enabled = false;
            Resultador.Clear();
            Opciones.Clear();
            Direcciones.Clear();
            MostrarL();            
        }
        private void pictureBox2_Click(object sender, EventArgs e)//Ejecuta el link de invitacion a Telegram
        {
            Process.Start("explorer","https://t.me/joinchat/DrbXpXG9wdM0ZjFh");
        }               
        
        private void VolApa_Click(object sender, EventArgs e)//Enciende el Sonido
        {
            var path = Directory.GetCurrentDirectory();
            string rutaVol = path + "//Archivo//Vol.b";
            File.Delete(rutaVol);
            Thread.Sleep(100);
            StreamWriter NrutaVol = new StreamWriter(path + "///Archivo//Vol.b", true);           
            NrutaVol.WriteLine("1");
            NrutaVol.Close();
            Volumen();
        }
        private void BtVol_Click(object sender, EventArgs e)//Apaga el sonido
        {
            var path = Directory.GetCurrentDirectory();
            string rutaVol = path + "//Archivo//Vol.b";
            File.Delete(rutaVol);
            Thread.Sleep(100);
            StreamWriter NrutaVol = new StreamWriter(path + "///Archivo//Vol.b", true);
            NrutaVol.WriteLine("0");
            NrutaVol.Close();            
            Volumen();
           // caracola();
        }

        private void SeleccionadorDeJuegosAleatorio_DragDrop(object sender, DragEventArgs e)
        {
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            string filename = Path.GetFileNameWithoutExtension(archivos[0]);
            tbName.Text = filename;
            Directorio.Text = archivos[0];            
            AcepVolver.Enabled = true;
            CancelarAgre.Enabled = true;
        }

        private void SeleccionadorDeJuegosAleatorio_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
            

        }
        
    }
}
