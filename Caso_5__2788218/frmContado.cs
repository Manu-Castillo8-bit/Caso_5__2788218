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
    public partial class frmContado : Form
    {
        // Inicialización del arreglo de productos
        static string[] productos = { "Lavadora", "Refrigeradora", "Licuadora",
        "Extractora", "Radiograbadora", "DVD", "BluRay" };

        // Creando el objeto de la clase ArrayList
        ArrayList aProductos = new ArrayList(productos);

        // Variable acumuladora de totales
        double tSubtotal = 0;
        public frmContado()
        {
            InitializeComponent();
            // Asegurar que el evento Load del formulario esté suscrito para ejecutar frmCredito_Load
            this.Load += new EventHandler(this.frmContado_Load);
        }
        private void frmContado_Load(object sender, EventArgs e)
        {
            cboProducto.DataSource = aProductos;
            mostrarfecha();
            mostrarthora();
            // Asegurar que lvDetalle tenga columnas para ver subitems en View.Details
            lvDetalle.View = View.Details;
            lvDetalle.Columns.Clear();
            lvDetalle.Columns.Add("N", 40, HorizontalAlignment.Left);
            lvDetalle.Columns.Add("Producto", 180, HorizontalAlignment.Left);
            lvDetalle.Columns.Add("Cantidad", 70, HorizontalAlignment.Right);
            lvDetalle.Columns.Add("Precio", 80, HorizontalAlignment.Right);
            lvDetalle.Columns.Add("Subtotal", 90, HorizontalAlignment.Right);
            lvDetalle.FullRowSelect = true;
        }
        void listado(Contado objC)
        {
            // Acumular subtotal
            tSubtotal += objC.calculaSubtotal();

            // Mostrar resumen
            lstResumen.Items.Clear(); // Limpiar lista antes de mostrar nuevos datos

            lstResumen.Items.Add("** RESUMEN DE VENTA **");
            lstResumen.Items.Add("----------------------------------");
            lstResumen.Items.Add("Cliente: " + objC.cliente);
            lstResumen.Items.Add("RUC: " + objC.ruc);
            lstResumen.Items.Add("Fecha: " + objC.fecha);
            lstResumen.Items.Add("Hora: " + objC.hora);
            lstResumen.Items.Add("----------------------------------");


            lstResumen.Items.Add("SUBTOTAL: " + tSubtotal.ToString("C"));

            double descuento = objC.calculaDescuento(tSubtotal);
            double neto = objC.calculaNeto(tSubtotal, descuento);

            lstResumen.Items.Add("DESCUENTO: " + descuento.ToString("C"));
            lstResumen.Items.Add("NETO: " + neto.ToString("C"));

            // Hallar el monto total sin descuento
            lblNeto.Text = neto.ToString("C");
        }

        // Métodos auxiliares (deben estar implementados)
        void mostrarfecha()
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }

        void mostrarthora()
        {
            lblHora.Text = DateTime.Now.ToShortTimeString();
        }

        private void btnAdquirir_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar cantidad
                if (string.IsNullOrWhiteSpace(txtCantidad.Text) || !int.TryParse(txtCantidad.Text, 
                    out int cantidad) || cantidad <= 0)
                {
                    MessageBox.Show("Ingrese una cantidad válida (entero mayor que 0).",
                        "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCantidad.Focus();
                    return;
                }

                // Objeto de la clase Contado
                Contado objC = new Contado();

                // Datos del cliente
                objC.cliente = txtCliente.Text;
                objC.ruc = txtRuc.Text;
                objC.fecha = DateTime.Parse(lblFecha.Text);
                objC.hora = DateTime.Parse(lblHora.Text);

                // Datos del producto
                objC.producto = cboProducto.Text;
                objC.cantidad = cantidad;

                // Imprimiendo en la lista
                ListViewItem fila = new ListViewItem(objC.getN().ToString());
                fila.SubItems.Add(objC.producto); // Corregido: era "produto"
                fila.SubItems.Add(objC.cantidad.ToString());
                fila.SubItems.Add(objC.asignaPrecio().ToString("C"));
                fila.SubItems.Add(objC.calculaSubtotal().ToString("C")); // Agregado formato moneda
                lvDetalle.Items.Add(fila);

                listado(objC);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
