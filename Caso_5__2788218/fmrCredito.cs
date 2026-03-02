using System;
using System.Collections;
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
    public partial class fmrCredito : Form
    {
        // Arreglo para llenar el combo de productos
      

        public fmrCredito()
        {
            InitializeComponent();
            // Asegurar que el evento Load del formulario esté suscrito para ejecutar frmCredito_Load
            this.Load += new EventHandler(this.frmCredito_Load);
        }

        static int[] letras = { 3, 6, 9, 12 };
        static string[] productos = { "Lavadora", "Refrigeradora", "Licuadora",
        "Extractora", "Radiograbadora", "DVD", "BluRay" };
        // Declaración de los ArrayList
        ArrayList aProductos = new ArrayList(productos);
        ArrayList aLetras = new ArrayList(letras);

        double tSubtotal = 0;

        private void frmCredito_Load(object sender, EventArgs e)
        {
            cboLetras.DataSource = aLetras;
            cboProducto.DataSource = aProductos;

           
          
            mostrarFecha();
            mostrarHora();
            // Configurar columnas del ListView de detalle para que se vean los subitems
            lvDetalle.View = View.Details;
            lvDetalle.Columns.Clear();
            lvDetalle.Columns.Add("N", 40, HorizontalAlignment.Left);
            lvDetalle.Columns.Add("Producto", 160, HorizontalAlignment.Left);
            lvDetalle.Columns.Add("Cantidad", 70, HorizontalAlignment.Right);
            lvDetalle.Columns.Add("Precio", 90, HorizontalAlignment.Right);
            lvDetalle.Columns.Add("Subtotal", 100, HorizontalAlignment.Right);
            lvDetalle.FullRowSelect = true;

            // Configurar el control de resumen (es un CheckedListBox en el diseñador)
            lvResumen.Items.Clear();
            lvResumen.CheckOnClick = false;
            lvResumen.HorizontalScrollbar = true;
        }

        void mostrarFecha()
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }

        void mostrarHora()
        {
            lblHora.Text = DateTime.Now.ToShortTimeString();
        }

       

        void montoLetras(int le)
        {
            double montoMensual = double.Parse(lblMonto.Text) / le;

            lvResumen.Items.Clear();
            for (int i = 1; i <= le; i++)
            {
                ListViewItem fila = new ListViewItem(i.ToString());
                fila.SubItems.Add(montoMensual.ToString("C"));
                lvResumen.Items.Add(fila);
            }
        }

        public void btnAdquirir_Click(object sender, EventArgs e)
        {
            // Objeto de la clase Crédito
            Crédito objCr = new Crédito();

            // Datos del cliente
            objCr.cliente = txtCliente.Text;
            objCr.ruc = txtRuc.Text;
            objCr.fecha = DateTime.Parse(lblFecha.Text);
            objCr.hora = DateTime.Parse(lblHora.Text);

            // Datos del producto
            objCr.producto = cboProducto.Text;
            objCr.cantidad = int.Parse(txtCantidad.Text);
            /* objCr.letras = int.Parse(cboLetras.Text);*/

            // Imprimiendo en la lista
            ListViewItem fila = new ListViewItem(objCr.getX().ToString());
            fila.SubItems.Add(objCr.producto);
            fila.SubItems.Add(objCr.cantidad.ToString());
            fila.SubItems.Add(objCr.asignaPrecio().ToString("C"));
            fila.SubItems.Add(objCr.calculaSubtotal().ToString("C"));
            lvDetalle.Items.Add(fila);

            // Acumular subtotal
            tSubtotal += objCr.calculaSubtotal();
            lblMonto.Text = tSubtotal.ToString("0.00");
           
        }

        void listado(Crédito objCr)
        {
            // Mostrar resumen usando el subtotal acumulado (tSubtotal)
            lvResumen.Items.Clear(); // Limpiar lista antes de mostrar nuevos datos

            lvResumen.Items.Add("** RESUMEN DE VENTA **");
            lvResumen.Items.Add("----------------------------------");
            lvResumen.Items.Add("Cliente: " + objCr.cliente);
            lvResumen.Items.Add("RUC: " + objCr.ruc);
            lvResumen.Items.Add("Fecha: " + objCr.fecha.ToShortDateString());
            lvResumen.Items.Add("Hora: " + objCr.hora.ToShortTimeString());
            lvResumen.Items.Add("----------------------------------");

            lvResumen.Items.Add("SUBTOTAL: " + tSubtotal.ToString("C"));

            // Calcular interés y monto mensual según las letras seleccionadas
            double porcInteres = 0.0;
            switch (objCr.letras)
            {
                case 3: porcInteres = 0.05; break;
                case 6: porcInteres = 0.10; break;
                case 9: porcInteres = 0.15; break;
                case 12: porcInteres = 0.25; break;
                default: porcInteres = 0.0; break;
            }

            double interes = tSubtotal * porcInteres;
            double totalPagar = tSubtotal + interes;
            double montoMensual = (objCr.letras > 0) ? totalPagar / objCr.letras : 0.0;

            lvResumen.Items.Add("INTERÉS: " + interes.ToString("C"));
            lvResumen.Items.Add("TOTAL A PAGAR: " + totalPagar.ToString("C"));
            if (objCr.letras > 0)
            {
                lvResumen.Items.Add("LETRAS: " + objCr.letras);
                lvResumen.Items.Add("MONTO MENSUAL: " + montoMensual.ToString("C"));
            }
        }
        public void btnMostrar_Click(object sender, EventArgs e )
        {
            // Validar que haya al menos un artículo agregado
            if (tSubtotal <= 0)
            {
                MessageBox.Show("No hay productos agregados. Primero agregue al menos un producto.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Validar selección de letras
            if (string.IsNullOrWhiteSpace(cboLetras.Text) || !int.TryParse(cboLetras.Text, out int letrasSel))
            {
                MessageBox.Show("Seleccione la cantidad de letras para el crédito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Crear objeto Crédito con datos del cliente y letras seleccionadas (no modifica tSubtotal)
            Crédito objCr = new Crédito();
            objCr.cliente = txtCliente.Text;
            objCr.ruc = txtRuc.Text;
            objCr.fecha = DateTime.Parse(lblFecha.Text);
            objCr.hora = DateTime.Parse(lblHora.Text);
            objCr.letras = letrasSel;

            listado(objCr);
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
