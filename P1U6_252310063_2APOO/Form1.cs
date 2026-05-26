using System.Media;

namespace P1U6_252310063_2APOO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamReader leer = new StreamReader(openFileDialog1.FileName);
                txtArchivo.Text = leer.ReadToEnd();
                leer.Close();
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1 == null)
            {
                saveFileDialog1 = new SaveFileDialog();
            }
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog1.FileName;
                FileStream archivo = new FileStream(path, FileMode.Create, FileAccess.Write);

                StreamWriter escribir = new StreamWriter(archivo);
                escribir.WriteLine(txtArchivo.Text);
                escribir.Close();
            }
            else
            {
                MessageBox.Show("No eres tu soy yo");
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowColor = true;

            fontDialog1.Font = txtArchivo.Font;
            fontDialog1.Color = txtArchivo.ForeColor;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtArchivo.Font = fontDialog1.Font;
                txtArchivo.ForeColor = fontDialog1.Color;
            }
        }

        private void izquierdaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtArchivo.TextAlign = HorizontalAlignment.Left;
        }

        private void centroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtArchivo.TextAlign = HorizontalAlignment.Center;
        }

        private void derechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtArchivo.TextAlign = HorizontalAlignment.Right;
        }

        private void ocultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (txtArchivo.PasswordChar == '\0')
            {
                txtArchivo.PasswordChar = '*';
                ocultarToolStripMenuItem.Text = "Mostrar";
            }
            else
            {
                txtArchivo.PasswordChar = '\0';
                ocultarToolStripMenuItem.Text = "Ocultar";
            }
        }

        private void txtArchivo_KeyPress(object sender, KeyPressEventArgs e)
        {
            SoundPlayer sonido = new SoundPlayer("C:\\Users\\jossi\\Downloads\\Tecla.wav");
            sonido.Play();
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Le recomendamos llamar a sistemas");
            txtArchivo.Clear();
            this.Close();
        }
    }
}
