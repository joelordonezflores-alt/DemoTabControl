
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DemoTabControl
{
    public partial class frmDemoTabControl : Form
    {
        private TabPage tpBeca;
        private TextBox txtMotivoBeca;

        public frmDemoTabControl()
        {
            InitializeComponent();
        }

        private void frmDemoTabControl_Load(object sender, EventArgs e)
        {
            cmbMateria.Items.Add("Progracion Visual");
            cmbMatetia.Items.Add("Base de Datos");
            cmbMateria.Items.Add("Ingenieria de Software");
            cmdMateria.Items.Add("Redes de Computadoras");
        }

        private void btnSiguiente1_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 1;
        }

        private void btnAnterior2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 0;
        }

        private void btnSiguiente2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 2;
        }

        private void btnAnterior3_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = tabAsistente.SelectedIndex - 1;
        }

        private void tabAsistente_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex > 0 &&
                (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text)))
            {
                MessageBox.Show("Complete su nombre y correo antes de avanzar.");
                e.Cancel = true;
                return;
            }

            if (e.TabPageIndex > tabAsistente.TabPages.IndexOf(tpCurso) && cmbMateria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una materia antes de continuar.");
                e.Cancel = true;
            }
        

        private void chkBeca_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBeca.Checked)
            {
                tpBeca = new TabPage();
                tpBeca.Name = "tpBeca";
                tpBeca.Text = "Beca";
                tpBeca.UseVisualStyleBackColor = true;

                Label lblMotivoBeca = new Label();
                lblMotivoBeca.AutoSize = true;
                lblMotivoBeca.Location = new Point(24, 24);
                lblMotivoBeca.Text = "Motivo de solicitud:";

                txtMotivoBeca = new TextBox();
                txtMotivoBeca.Name = "txtMotivoBeca";
                txtMotivoBeca.Multiline = true;
                txtMotivoBeca.Location = new Point(24, 50);
                txtMotivoBeca.Size = new Size(430, 150);

                tpBeca.Controls.Add(lblMotivoBeca);
                tpBeca.Controls.Add(txtMotivoBeca);

                tabAsistente.TabPages.Insert(2, tpBeca);
            }
            else
            {
                tabAsistente.TabPages.Remove(tpBeca);
           