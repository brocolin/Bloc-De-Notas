namespace P1U6_252310063_2APOO
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            nuevoToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            fuenteToolStripMenuItem = new ToolStripMenuItem();
            alineacionToolStripMenuItem = new ToolStripMenuItem();
            izquierdaToolStripMenuItem = new ToolStripMenuItem();
            centroToolStripMenuItem = new ToolStripMenuItem();
            derechaToolStripMenuItem = new ToolStripMenuItem();
            ocultarToolStripMenuItem = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            fontDialog1 = new FontDialog();
            txtArchivo = new TextBox();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.DarkSeaGreen;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, fuenteToolStripMenuItem, alineacionToolStripMenuItem, ocultarToolStripMenuItem, ayudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(513, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoToolStripMenuItem, guardarToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 24);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // nuevoToolStripMenuItem
            // 
            nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            nuevoToolStripMenuItem.Size = new Size(145, 26);
            nuevoToolStripMenuItem.Text = "Nuevo";
            nuevoToolStripMenuItem.Click += nuevoToolStripMenuItem_Click;
            // 
            // guardarToolStripMenuItem
            // 
            guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            guardarToolStripMenuItem.Size = new Size(145, 26);
            guardarToolStripMenuItem.Text = "Guardar";
            guardarToolStripMenuItem.Click += guardarToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(145, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // fuenteToolStripMenuItem
            // 
            fuenteToolStripMenuItem.Name = "fuenteToolStripMenuItem";
            fuenteToolStripMenuItem.Size = new Size(67, 24);
            fuenteToolStripMenuItem.Text = "Fuente";
            fuenteToolStripMenuItem.Click += fuenteToolStripMenuItem_Click;
            // 
            // alineacionToolStripMenuItem
            // 
            alineacionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { izquierdaToolStripMenuItem, centroToolStripMenuItem, derechaToolStripMenuItem });
            alineacionToolStripMenuItem.Name = "alineacionToolStripMenuItem";
            alineacionToolStripMenuItem.Size = new Size(93, 24);
            alineacionToolStripMenuItem.Text = "Alineacion";
            // 
            // izquierdaToolStripMenuItem
            // 
            izquierdaToolStripMenuItem.Name = "izquierdaToolStripMenuItem";
            izquierdaToolStripMenuItem.Size = new Size(154, 26);
            izquierdaToolStripMenuItem.Text = "Izquierda";
            izquierdaToolStripMenuItem.Click += izquierdaToolStripMenuItem_Click;
            // 
            // centroToolStripMenuItem
            // 
            centroToolStripMenuItem.Name = "centroToolStripMenuItem";
            centroToolStripMenuItem.Size = new Size(154, 26);
            centroToolStripMenuItem.Text = "Centro";
            centroToolStripMenuItem.Click += centroToolStripMenuItem_Click;
            // 
            // derechaToolStripMenuItem
            // 
            derechaToolStripMenuItem.Name = "derechaToolStripMenuItem";
            derechaToolStripMenuItem.Size = new Size(154, 26);
            derechaToolStripMenuItem.Text = "Derecha";
            derechaToolStripMenuItem.Click += derechaToolStripMenuItem_Click;
            // 
            // ocultarToolStripMenuItem
            // 
            ocultarToolStripMenuItem.Name = "ocultarToolStripMenuItem";
            ocultarToolStripMenuItem.Size = new Size(71, 24);
            ocultarToolStripMenuItem.Text = "Ocultar";
            ocultarToolStripMenuItem.Click += ocultarToolStripMenuItem_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(65, 24);
            ayudaToolStripMenuItem.Text = "Ayuda";
            ayudaToolStripMenuItem.Click += ayudaToolStripMenuItem_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // txtArchivo
            // 
            txtArchivo.BackColor = Color.Beige;
            txtArchivo.Location = new Point(0, 31);
            txtArchivo.Multiline = true;
            txtArchivo.Name = "txtArchivo";
            txtArchivo.Size = new Size(514, 419);
            txtArchivo.TabIndex = 1;
            txtArchivo.KeyPress += txtArchivo_KeyPress;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(513, 450);
            Controls.Add(txtArchivo);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem fuenteToolStripMenuItem;
        private ToolStripMenuItem alineacionToolStripMenuItem;
        private ToolStripMenuItem ocultarToolStripMenuItem;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private FontDialog fontDialog1;
        private TextBox txtArchivo;
        private ToolStripMenuItem izquierdaToolStripMenuItem;
        private ToolStripMenuItem centroToolStripMenuItem;
        private ToolStripMenuItem derechaToolStripMenuItem;
    }
}
