using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso_5__2788218
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /*   private void btnCredito_Click(object sender, EventArgs e)
           {

           }

           private void btnContado_Click(object sender, EventArgs e)
           {
           }


           private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
           {

           }

           private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
           {

           }
        */
        private void btnCredito_Click_1(object sender, EventArgs e)
        {
            try
            {
                fmrCredito frmCre = new fmrCredito();
                frmCre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error al abrir formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnContado_Click_1(object sender, EventArgs e)
        {
            try
            {
                frmContado frmC = new frmContado();
                frmC.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error al abrir formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CRÉDITO_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                fmrCredito frmCre = new fmrCredito();
                frmCre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error al abrir formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CONTADO_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                frmContado frmC = new frmContado();
                frmC.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error al abrir formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }


