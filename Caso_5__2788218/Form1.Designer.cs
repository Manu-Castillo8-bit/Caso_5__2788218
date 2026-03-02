namespace Caso_5__2788218
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.CRÉDITO = new System.Windows.Forms.LinkLabel();
            this.CONTADO = new System.Windows.Forms.LinkLabel();
            this.btnCredito = new System.Windows.Forms.Button();
            this.btnContado = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(202, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "VENTA DE PRODUCTOS";
            // 
            // CRÉDITO
            // 
            this.CRÉDITO.AutoSize = true;
            this.CRÉDITO.Location = new System.Drawing.Point(99, 227);
            this.CRÉDITO.Name = "CRÉDITO";
            this.CRÉDITO.Size = new System.Drawing.Size(110, 13);
            this.CRÉDITO.TabIndex = 1;
            this.CRÉDITO.TabStop = true;
            this.CRÉDITO.Text = "VENTA AL CRÉDITO";
            this.CRÉDITO.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.CRÉDITO_LinkClicked);
            // 
            // CONTADO
            // 
            this.CONTADO.AutoSize = true;
            this.CONTADO.Location = new System.Drawing.Point(324, 227);
            this.CONTADO.Name = "CONTADO";
            this.CONTADO.Size = new System.Drawing.Size(115, 13);
            this.CONTADO.TabIndex = 2;
            this.CONTADO.TabStop = true;
            this.CONTADO.Text = "VENTA AL CONTADO";
            this.CONTADO.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.CONTADO_LinkClicked);
            // 
            // btnCredito
            // 
            this.btnCredito.Location = new System.Drawing.Point(66, 126);
            this.btnCredito.Name = "btnCredito";
            this.btnCredito.Size = new System.Drawing.Size(167, 40);
            this.btnCredito.TabIndex = 3;
            this.btnCredito.Text = "VENTA AL CRÉDITO";
            this.btnCredito.UseVisualStyleBackColor = true;
            this.btnCredito.Click += new System.EventHandler(this.btnCredito_Click_1);
            // 
            // btnContado
            // 
            this.btnContado.Location = new System.Drawing.Point(315, 126);
            this.btnContado.Name = "btnContado";
            this.btnContado.Size = new System.Drawing.Size(124, 40);
            this.btnContado.TabIndex = 4;
            this.btnContado.Text = "VENTA AL CONTADO";
            this.btnContado.UseVisualStyleBackColor = true;
            this.btnContado.Click += new System.EventHandler(this.btnContado_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 316);
            this.Controls.Add(this.btnContado);
            this.Controls.Add(this.btnCredito);
            this.Controls.Add(this.CONTADO);
            this.Controls.Add(this.CRÉDITO);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel CRÉDITO;
        private System.Windows.Forms.LinkLabel CONTADO;
        private System.Windows.Forms.Button btnCredito;
        private System.Windows.Forms.Button btnContado;
    }
}

