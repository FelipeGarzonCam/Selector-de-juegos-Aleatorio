
namespace Aleatorio2._0
{
    partial class BorrarJuegos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {            
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BorrarJuegos));
            this.checkedListBox = new System.Windows.Forms.CheckedListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CancelarAgre = new System.Windows.Forms.Button();
            this.Directorio = new System.Windows.Forms.TextBox();
            this.AcepVolver = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.lbarchivo = new System.Windows.Forms.Label();
            this.BorrarTodo = new System.Windows.Forms.Button();
            this.Volver = new System.Windows.Forms.Button();
            this.BorrarJuego = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.CantJuegos = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // checkedListBox
            // 
            this.checkedListBox.BackColor = System.Drawing.SystemColors.Menu;
            this.checkedListBox.CheckOnClick = true;
            this.checkedListBox.FormattingEnabled = true;
            this.checkedListBox.Location = new System.Drawing.Point(27, 22);
            this.checkedListBox.Name = "checkedListBox";
            this.checkedListBox.Size = new System.Drawing.Size(471, 490);
            this.checkedListBox.TabIndex = 7;
            this.checkedListBox.SelectedIndexChanged += new System.EventHandler(this.checkedListBox_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.CancelarAgre);
            this.groupBox1.Controls.Add(this.Directorio);
            this.groupBox1.Controls.Add(this.AcepVolver);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbName);
            this.groupBox1.Controls.Add(this.lbarchivo);
            this.groupBox1.Enabled = false;
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Window;
            this.groupBox1.Location = new System.Drawing.Point(546, 114);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(363, 180);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Editar Juego";
            // 
            // CancelarAgre
            // 
            this.CancelarAgre.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelarAgre.Enabled = false;
            this.CancelarAgre.FlatAppearance.BorderSize = 0;
            this.CancelarAgre.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.CancelarAgre.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.CancelarAgre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelarAgre.ForeColor = System.Drawing.Color.Gainsboro;
            this.CancelarAgre.Location = new System.Drawing.Point(21, 145);
            this.CancelarAgre.Name = "CancelarAgre";
            this.CancelarAgre.Size = new System.Drawing.Size(75, 23);
            this.CancelarAgre.TabIndex = 7;
            this.CancelarAgre.Text = "Cancelar";
            this.CancelarAgre.UseVisualStyleBackColor = true;
            this.CancelarAgre.Click += new System.EventHandler(this.CancelarAgre_Click);
            // 
            // Directorio
            // 
            this.Directorio.AllowDrop = true;
            this.Directorio.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Directorio.Enabled = false;
            this.Directorio.Location = new System.Drawing.Point(21, 107);
            this.Directorio.Name = "Directorio";
            this.Directorio.Size = new System.Drawing.Size(320, 23);
            this.Directorio.TabIndex = 6;
            this.Directorio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Directorio.TextChanged += new System.EventHandler(this.Directorio_TextChanged);
            // 
            // AcepVolver
            // 
            this.AcepVolver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AcepVolver.Enabled = false;
            this.AcepVolver.FlatAppearance.BorderSize = 0;
            this.AcepVolver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.AcepVolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.AcepVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AcepVolver.ForeColor = System.Drawing.Color.Gainsboro;
            this.AcepVolver.Location = new System.Drawing.Point(267, 145);
            this.AcepVolver.Name = "AcepVolver";
            this.AcepVolver.Size = new System.Drawing.Size(75, 23);
            this.AcepVolver.TabIndex = 5;
            this.AcepVolver.Text = "Aceptar";
            this.AcepVolver.UseVisualStyleBackColor = true;
            this.AcepVolver.Click += new System.EventHandler(this.AcepVolver_Click);
            // 
            // label3
            // 
            this.label3.AllowDrop = true;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(21, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nombre del juego";
            // 
            // tbName
            // 
            this.tbName.Enabled = false;
            this.tbName.Location = new System.Drawing.Point(21, 54);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(321, 23);
            this.tbName.TabIndex = 3;
            this.tbName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbName.TextChanged += new System.EventHandler(this.tbName_TextChanged);
            // 
            // lbarchivo
            // 
            this.lbarchivo.AllowDrop = true;
            this.lbarchivo.AutoSize = true;
            this.lbarchivo.ForeColor = System.Drawing.Color.White;
            this.lbarchivo.Location = new System.Drawing.Point(21, 89);
            this.lbarchivo.Name = "lbarchivo";
            this.lbarchivo.Size = new System.Drawing.Size(133, 15);
            this.lbarchivo.TabIndex = 2;
            this.lbarchivo.Text = "Dirección del ejecutable";
            // 
            // BorrarTodo
            // 
            this.BorrarTodo.BackColor = System.Drawing.Color.Transparent;
            this.BorrarTodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BorrarTodo.FlatAppearance.BorderSize = 0;
            this.BorrarTodo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.BorrarTodo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.BorrarTodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BorrarTodo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BorrarTodo.ForeColor = System.Drawing.Color.Gainsboro;
            this.BorrarTodo.Location = new System.Drawing.Point(759, 372);
            this.BorrarTodo.Name = "BorrarTodo";
            this.BorrarTodo.Size = new System.Drawing.Size(150, 30);
            this.BorrarTodo.TabIndex = 8;
            this.BorrarTodo.Text = "Borrar Todo";
            this.BorrarTodo.UseVisualStyleBackColor = false;
            this.BorrarTodo.Click += new System.EventHandler(this.BorrarTodo_Click);
            // 
            // Volver
            // 
            this.Volver.BackColor = System.Drawing.Color.Transparent;
            this.Volver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Volver.FlatAppearance.BorderSize = 0;
            this.Volver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.Volver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Volver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Volver.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Volver.ForeColor = System.Drawing.Color.Gainsboro;
            this.Volver.Location = new System.Drawing.Point(780, 495);
            this.Volver.Name = "Volver";
            this.Volver.Size = new System.Drawing.Size(150, 30);
            this.Volver.TabIndex = 10;
            this.Volver.Text = "Volver";
            this.Volver.UseVisualStyleBackColor = false;
            this.Volver.Click += new System.EventHandler(this.Volver_Click);
            // 
            // BorrarJuego
            // 
            this.BorrarJuego.BackColor = System.Drawing.Color.Transparent;
            this.BorrarJuego.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BorrarJuego.Enabled = false;
            this.BorrarJuego.FlatAppearance.BorderSize = 0;
            this.BorrarJuego.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.BorrarJuego.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.BorrarJuego.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BorrarJuego.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BorrarJuego.ForeColor = System.Drawing.Color.Gainsboro;
            this.BorrarJuego.Location = new System.Drawing.Point(759, 318);
            this.BorrarJuego.Name = "BorrarJuego";
            this.BorrarJuego.Size = new System.Drawing.Size(150, 30);
            this.BorrarJuego.TabIndex = 11;
            this.BorrarJuego.Text = "Borrar Juego";
            this.BorrarJuego.UseVisualStyleBackColor = false;
            this.BorrarJuego.Click += new System.EventHandler(this.BorrarJuego_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(793, 539);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 15);
            this.label2.TabIndex = 13;
            this.label2.Text = "MrFahrenheit720 2021 \r\n";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Selector_Aleatorio.Properties.Resources.tg_icon;
            this.pictureBox2.Location = new System.Drawing.Point(759, 531);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(46, 29);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 21;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // CantJuegos
            // 
            this.CantJuegos.BackColor = System.Drawing.Color.Transparent;
            this.CantJuegos.Font = new System.Drawing.Font("Segoe UI Emoji", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point);
            this.CantJuegos.ForeColor = System.Drawing.SystemColors.Window;
            this.CantJuegos.Location = new System.Drawing.Point(546, 37);
            this.CantJuegos.Name = "CantJuegos";
            this.CantJuegos.Size = new System.Drawing.Size(363, 32);
            this.CantJuegos.TabIndex = 22;
            this.CantJuegos.Text = ".";
            this.CantJuegos.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // BorrarJuegos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.BackgroundImage = global::Selector_Aleatorio.Properties.Resources.bcfdd829f4ea1f346ba5de24d48962a0;
            this.ClientSize = new System.Drawing.Size(941, 562);
            this.Controls.Add(this.CantJuegos);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BorrarJuego);
            this.Controls.Add(this.Volver);
            this.Controls.Add(this.BorrarTodo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.checkedListBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrarJuegos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modificar Juegos";
            this.Load += new System.EventHandler(this.BorrarJuegos_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion
        private System.Windows.Forms.CheckedListBox checkedListBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button CancelarAgre;
        private System.Windows.Forms.TextBox Directorio;
        private System.Windows.Forms.Button AcepVolver;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.Label lbarchivo;
        private System.Windows.Forms.Button BorrarTodo;
        private System.Windows.Forms.Button Volver;
        private System.Windows.Forms.Button BorrarJuego;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label CantJuegos;
    }
}