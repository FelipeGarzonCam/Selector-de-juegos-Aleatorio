
namespace Aleatorio2._0
{
    partial class Programa_Especial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Programa_Especial));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Cancelar = new System.Windows.Forms.Button();
            this.DirectorioEs = new System.Windows.Forms.TextBox();
            this.AcepVolverEs = new System.Windows.Forms.Button();
            this.lbarchivo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.Cancelar);
            this.groupBox1.Controls.Add(this.DirectorioEs);
            this.groupBox1.Controls.Add(this.AcepVolverEs);
            this.groupBox1.Controls.Add(this.lbarchivo);
            this.groupBox1.Location = new System.Drawing.Point(37, 64);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(423, 128);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // Cancelar
            // 
            this.Cancelar.FlatAppearance.BorderSize = 0;
            this.Cancelar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.Cancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Cancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cancelar.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Cancelar.Location = new System.Drawing.Point(21, 77);
            this.Cancelar.Name = "Cancelar";
            this.Cancelar.Size = new System.Drawing.Size(75, 23);
            this.Cancelar.TabIndex = 7;
            this.Cancelar.Text = "Cancelar";
            this.Cancelar.UseVisualStyleBackColor = true;
            this.Cancelar.Click += new System.EventHandler(this.Cancelar_Click);
            // 
            // DirectorioEs
            // 
            this.DirectorioEs.AllowDrop = true;
            this.DirectorioEs.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.DirectorioEs.Location = new System.Drawing.Point(21, 48);
            this.DirectorioEs.Name = "DirectorioEs";
            this.DirectorioEs.Size = new System.Drawing.Size(382, 23);
            this.DirectorioEs.TabIndex = 6;
            this.DirectorioEs.TextChanged += new System.EventHandler(this.DirectorioEs_TextChanged);
            this.DirectorioEs.DragDrop += new System.Windows.Forms.DragEventHandler(this.DirectorioE_DragDrop);
            this.DirectorioEs.DragEnter += new System.Windows.Forms.DragEventHandler(this.DirectorioE_DragEnter);
            // 
            // AcepVolverEs
            // 
            this.AcepVolverEs.Enabled = false;
            this.AcepVolverEs.FlatAppearance.BorderSize = 0;
            this.AcepVolverEs.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkMagenta;
            this.AcepVolverEs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.AcepVolverEs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AcepVolverEs.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.AcepVolverEs.Location = new System.Drawing.Point(328, 77);
            this.AcepVolverEs.Name = "AcepVolverEs";
            this.AcepVolverEs.Size = new System.Drawing.Size(75, 23);
            this.AcepVolverEs.TabIndex = 5;
            this.AcepVolverEs.Text = "Aceptar";
            this.AcepVolverEs.UseVisualStyleBackColor = true;
            this.AcepVolverEs.Click += new System.EventHandler(this.AcepVolverEs_Click);
            // 
            // lbarchivo
            // 
            this.lbarchivo.AllowDrop = true;
            this.lbarchivo.AutoSize = true;
            this.lbarchivo.ForeColor = System.Drawing.Color.White;
            this.lbarchivo.Location = new System.Drawing.Point(21, 19);
            this.lbarchivo.Name = "lbarchivo";
            this.lbarchivo.Size = new System.Drawing.Size(221, 15);
            this.lbarchivo.TabIndex = 2;
            this.lbarchivo.Text = "Arrastra el ejecutable o El Acceso Directo";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(117, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "En este espacio puedes agregar un programa especial ";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(181, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "(MSI Afterburner,Spotify,ETC)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(348, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "MrFahrenheit720 2021 \r\n";
            // 
            // Programa_Especial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = global::Selector_Aleatorio.Properties.Resources.bcfdd829f4ea1f346ba5de24d48962a0;
            this.ClientSize = new System.Drawing.Size(484, 223);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Programa_Especial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Programa Especial";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox DirectorioEs;
       // private System.Windows.Forms.Button AcepVolver;
        private System.Windows.Forms.Label lbarchivo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button AcepVolverEs;
        private System.Windows.Forms.Button Cancelar;
        private System.Windows.Forms.Label label3;
    }
}