namespace Vistas.Forms.Clientes
{
    partial class FrmCreaciondelosTicketss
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
            this.btnActualizarTicket = new System.Windows.Forms.Button();
            this.btnEliminarTicket = new System.Windows.Forms.Button();
            this.btnAgregarTicket = new System.Windows.Forms.Button();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblMotivoTicket = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscarUser = new System.Windows.Forms.TextBox();
            this.txtMotivoTicket = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.dtgMostrasTicket = new System.Windows.Forms.DataGridView();
            this.dtpFechaTicket = new System.Windows.Forms.DateTimePicker();
            this.lblFechaDeTicket = new System.Windows.Forms.Label();
            this.lblTituloTicket = new System.Windows.Forms.Label();
            this.txtTituloTicket = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgMostrasTicket)).BeginInit();
            this.SuspendLayout();
            // 
            // btnActualizarTicket
            // 
            this.btnActualizarTicket.Location = new System.Drawing.Point(996, 474);
            this.btnActualizarTicket.Name = "btnActualizarTicket";
            this.btnActualizarTicket.Size = new System.Drawing.Size(130, 56);
            this.btnActualizarTicket.TabIndex = 31;
            this.btnActualizarTicket.Text = "Actualizar";
            this.btnActualizarTicket.UseVisualStyleBackColor = true;
            // 
            // btnEliminarTicket
            // 
            this.btnEliminarTicket.Location = new System.Drawing.Point(996, 397);
            this.btnEliminarTicket.Name = "btnEliminarTicket";
            this.btnEliminarTicket.Size = new System.Drawing.Size(130, 56);
            this.btnEliminarTicket.TabIndex = 30;
            this.btnEliminarTicket.Text = "Eliminar";
            this.btnEliminarTicket.UseVisualStyleBackColor = true;
            // 
            // btnAgregarTicket
            // 
            this.btnAgregarTicket.Location = new System.Drawing.Point(996, 324);
            this.btnAgregarTicket.Name = "btnAgregarTicket";
            this.btnAgregarTicket.Size = new System.Drawing.Size(130, 56);
            this.btnAgregarTicket.TabIndex = 29;
            this.btnAgregarTicket.Text = "Agregar";
            this.btnAgregarTicket.UseVisualStyleBackColor = true;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.Location = new System.Drawing.Point(748, 37);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(98, 23);
            this.lblDescripcion.TabIndex = 26;
            this.lblDescripcion.Text = "Descripcion";
            // 
            // lblMotivoTicket
            // 
            this.lblMotivoTicket.AutoSize = true;
            this.lblMotivoTicket.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotivoTicket.Location = new System.Drawing.Point(39, 84);
            this.lblMotivoTicket.Name = "lblMotivoTicket";
            this.lblMotivoTicket.Size = new System.Drawing.Size(139, 23);
            this.lblMotivoTicket.TabIndex = 25;
            this.lblMotivoTicket.Text = "Motivo de Ticket";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.Location = new System.Drawing.Point(39, 250);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(110, 23);
            this.lblBuscar.TabIndex = 24;
            this.lblBuscar.Text = "Buscar Ticket";
            // 
            // txtBuscarUser
            // 
            this.txtBuscarUser.Location = new System.Drawing.Point(43, 276);
            this.txtBuscarUser.Multiline = true;
            this.txtBuscarUser.Name = "txtBuscarUser";
            this.txtBuscarUser.Size = new System.Drawing.Size(927, 33);
            this.txtBuscarUser.TabIndex = 22;
            // 
            // txtMotivoTicket
            // 
            this.txtMotivoTicket.Location = new System.Drawing.Point(201, 84);
            this.txtMotivoTicket.Multiline = true;
            this.txtMotivoTicket.Name = "txtMotivoTicket";
            this.txtMotivoTicket.Size = new System.Drawing.Size(350, 23);
            this.txtMotivoTicket.TabIndex = 18;
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(632, 63);
            this.txtApellido.Multiline = true;
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(350, 190);
            this.txtApellido.TabIndex = 17;
            // 
            // dtgMostrasTicket
            // 
            this.dtgMostrasTicket.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgMostrasTicket.Location = new System.Drawing.Point(43, 324);
            this.dtgMostrasTicket.Name = "dtgMostrasTicket";
            this.dtgMostrasTicket.RowHeadersWidth = 51;
            this.dtgMostrasTicket.RowTemplate.Height = 24;
            this.dtgMostrasTicket.Size = new System.Drawing.Size(923, 218);
            this.dtgMostrasTicket.TabIndex = 16;
            // 
            // dtpFechaTicket
            // 
            this.dtpFechaTicket.Location = new System.Drawing.Point(201, 133);
            this.dtpFechaTicket.Name = "dtpFechaTicket";
            this.dtpFechaTicket.Size = new System.Drawing.Size(350, 22);
            this.dtpFechaTicket.TabIndex = 32;
            // 
            // lblFechaDeTicket
            // 
            this.lblFechaDeTicket.AutoSize = true;
            this.lblFechaDeTicket.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDeTicket.Location = new System.Drawing.Point(39, 132);
            this.lblFechaDeTicket.Name = "lblFechaDeTicket";
            this.lblFechaDeTicket.Size = new System.Drawing.Size(128, 23);
            this.lblFechaDeTicket.TabIndex = 33;
            this.lblFechaDeTicket.Text = "Fecha de Ticket";
            // 
            // lblTituloTicket
            // 
            this.lblTituloTicket.AutoSize = true;
            this.lblTituloTicket.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTicket.Location = new System.Drawing.Point(39, 37);
            this.lblTituloTicket.Name = "lblTituloTicket";
            this.lblTituloTicket.Size = new System.Drawing.Size(127, 23);
            this.lblTituloTicket.TabIndex = 34;
            this.lblTituloTicket.Text = "Titulo de Ticket";
            // 
            // txtTituloTicket
            // 
            this.txtTituloTicket.Location = new System.Drawing.Point(201, 37);
            this.txtTituloTicket.Multiline = true;
            this.txtTituloTicket.Name = "txtTituloTicket";
            this.txtTituloTicket.Size = new System.Drawing.Size(350, 23);
            this.txtTituloTicket.TabIndex = 35;
            // 
            // FrmCreaciondelosTicketss
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1165, 576);
            this.Controls.Add(this.txtTituloTicket);
            this.Controls.Add(this.lblTituloTicket);
            this.Controls.Add(this.lblFechaDeTicket);
            this.Controls.Add(this.dtpFechaTicket);
            this.Controls.Add(this.btnActualizarTicket);
            this.Controls.Add(this.btnEliminarTicket);
            this.Controls.Add(this.btnAgregarTicket);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.lblMotivoTicket);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscarUser);
            this.Controls.Add(this.txtMotivoTicket);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.dtgMostrasTicket);
            this.Name = "FrmCreaciondelosTicketss";
            this.Text = "FrmAsignarTickets";
            ((System.ComponentModel.ISupportInitialize)(this.dtgMostrasTicket)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnActualizarTicket;
        private System.Windows.Forms.Button btnEliminarTicket;
        private System.Windows.Forms.Button btnAgregarTicket;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblMotivoTicket;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscarUser;
        private System.Windows.Forms.TextBox txtMotivoTicket;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.DataGridView dtgMostrasTicket;
        private System.Windows.Forms.DateTimePicker dtpFechaTicket;
        private System.Windows.Forms.Label lblFechaDeTicket;
        private System.Windows.Forms.Label lblTituloTicket;
        private System.Windows.Forms.TextBox txtTituloTicket;
    }
}