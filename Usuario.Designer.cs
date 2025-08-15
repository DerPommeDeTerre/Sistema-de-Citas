namespace CITAS {
    partial class FormularioHabitante {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.cmbDepartamentos = new System.Windows.Forms.ComboBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.fechaHoraSeleccion = new System.Windows.Forms.DateTimePicker();
            this.cmbTipoCita = new System.Windows.Forms.ComboBox();
            this.detallesCita = new System.Windows.Forms.TextBox();
            this.btnCita = new System.Windows.Forms.Button();
            this.btnAbrirAdmin = new System.Windows.Forms.Button();
            this.lblSeleccion = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblTipoVisita = new System.Windows.Forms.Label();
            this.lblDetalles = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbDepartamentos
            // 
            this.cmbDepartamentos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartamentos.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartamentos.FormattingEnabled = true;
            this.cmbDepartamentos.Location = new System.Drawing.Point(46, 49);
            this.cmbDepartamentos.Name = "cmbDepartamentos";
            this.cmbDepartamentos.Size = new System.Drawing.Size(340, 34);
            this.cmbDepartamentos.TabIndex = 0;
            this.cmbDepartamentos.SelectedIndexChanged += new System.EventHandler(this.cmbDepartamentos_SelectedIndexChanged);
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(143, 124);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(243, 31);
            this.txtNombre.TabIndex = 1;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelefono.Location = new System.Drawing.Point(143, 201);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(243, 31);
            this.txtTelefono.TabIndex = 2;
            // 
            // txtEdad
            // 
            this.txtEdad.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEdad.Location = new System.Drawing.Point(143, 280);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(243, 31);
            this.txtEdad.TabIndex = 3;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.Location = new System.Drawing.Point(41, 204);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(96, 26);
            this.lblTelefono.TabIndex = 5;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(41, 124);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(95, 26);
            this.lblNombre.TabIndex = 6;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblEdad
            // 
            this.lblEdad.AutoSize = true;
            this.lblEdad.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEdad.Location = new System.Drawing.Point(41, 285);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(66, 26);
            this.lblEdad.TabIndex = 7;
            this.lblEdad.Text = "Edad:";
            // 
            // fechaHoraSeleccion
            // 
            this.fechaHoraSeleccion.CustomFormat = "dd/mm/yyyy - HH:mm";
            this.fechaHoraSeleccion.Font = new System.Drawing.Font("Segoe MDL2 Assets", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fechaHoraSeleccion.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fechaHoraSeleccion.Location = new System.Drawing.Point(503, 49);
            this.fechaHoraSeleccion.Name = "fechaHoraSeleccion";
            this.fechaHoraSeleccion.Size = new System.Drawing.Size(245, 31);
            this.fechaHoraSeleccion.TabIndex = 8;
            this.fechaHoraSeleccion.Value = new System.DateTime(2025, 8, 13, 0, 0, 0, 0);
            // 
            // cmbTipoCita
            // 
            this.cmbTipoCita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoCita.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoCita.FormattingEnabled = true;
            this.cmbTipoCita.Items.AddRange(new object[] {
            "Entrega de paquetería",
            "Visitante",
            "Visita Técnica",
            "Servicio"});
            this.cmbTipoCita.Location = new System.Drawing.Point(503, 124);
            this.cmbTipoCita.Name = "cmbTipoCita";
            this.cmbTipoCita.Size = new System.Drawing.Size(245, 34);
            this.cmbTipoCita.TabIndex = 9;
            // 
            // detallesCita
            // 
            this.detallesCita.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.detallesCita.Location = new System.Drawing.Point(503, 192);
            this.detallesCita.Multiline = true;
            this.detallesCita.Name = "detallesCita";
            this.detallesCita.Size = new System.Drawing.Size(245, 119);
            this.detallesCita.TabIndex = 10;
            // 
            // btnCita
            // 
            this.btnCita.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCita.Location = new System.Drawing.Point(473, 322);
            this.btnCita.Name = "btnCita";
            this.btnCita.Size = new System.Drawing.Size(152, 43);
            this.btnCita.TabIndex = 11;
            this.btnCita.Text = "Guardar Cita";
            this.btnCita.UseVisualStyleBackColor = true;
            this.btnCita.Click += new System.EventHandler(this.btnCita_Click);
            // 
            // btnAbrirAdmin
            // 
            this.btnAbrirAdmin.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirAdmin.Location = new System.Drawing.Point(643, 322);
            this.btnAbrirAdmin.Name = "btnAbrirAdmin";
            this.btnAbrirAdmin.Size = new System.Drawing.Size(152, 43);
            this.btnAbrirAdmin.TabIndex = 12;
            this.btnAbrirAdmin.Text = "Abrir Admin.";
            this.btnAbrirAdmin.UseVisualStyleBackColor = true;
            this.btnAbrirAdmin.Click += new System.EventHandler(this.btnAbrirAdmin_Click);
            // 
            // lblSeleccion
            // 
            this.lblSeleccion.AutoSize = true;
            this.lblSeleccion.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeleccion.Location = new System.Drawing.Point(42, 20);
            this.lblSeleccion.Name = "lblSeleccion";
            this.lblSeleccion.Size = new System.Drawing.Size(233, 26);
            this.lblSeleccion.TabIndex = 13;
            this.lblSeleccion.Text = "Elige tu departamento:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(498, 20);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(287, 26);
            this.lblFecha.TabIndex = 14;
            this.lblFecha.Text = "Elige fecha y hora de la visita:";
            // 
            // lblTipoVisita
            // 
            this.lblTipoVisita.AutoSize = true;
            this.lblTipoVisita.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoVisita.Location = new System.Drawing.Point(498, 95);
            this.lblTipoVisita.Name = "lblTipoVisita";
            this.lblTipoVisita.Size = new System.Drawing.Size(209, 26);
            this.lblTipoVisita.TabIndex = 15;
            this.lblTipoVisita.Text = "Elige el tipo de visita:";
            // 
            // lblDetalles
            // 
            this.lblDetalles.AutoSize = true;
            this.lblDetalles.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalles.Location = new System.Drawing.Point(498, 163);
            this.lblDetalles.Name = "lblDetalles";
            this.lblDetalles.Size = new System.Drawing.Size(190, 26);
            this.lblDetalles.TabIndex = 16;
            this.lblDetalles.Text = "Detalles de la vista:";
            // 
            // FormularioHabitante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 376);
            this.Controls.Add(this.lblDetalles);
            this.Controls.Add(this.lblTipoVisita);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblSeleccion);
            this.Controls.Add(this.btnAbrirAdmin);
            this.Controls.Add(this.btnCita);
            this.Controls.Add(this.detallesCita);
            this.Controls.Add(this.cmbTipoCita);
            this.Controls.Add(this.fechaHoraSeleccion);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.cmbDepartamentos);
            this.Name = "FormularioHabitante";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormularioHabitante_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbDepartamentos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.DateTimePicker fechaHoraSeleccion;
        private System.Windows.Forms.ComboBox cmbTipoCita;
        private System.Windows.Forms.TextBox detallesCita;
        private System.Windows.Forms.Button btnCita;
        private System.Windows.Forms.Button btnAbrirAdmin;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblTipoVisita;
        private System.Windows.Forms.Label lblDetalles;
    }
}

