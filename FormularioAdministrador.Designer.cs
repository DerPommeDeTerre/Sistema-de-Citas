namespace CITAS {
    partial class FormularioAdministrador {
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
            this.vistaCitas = new System.Windows.Forms.DataGridView();
            this.btnEliminarCita = new System.Windows.Forms.Button();
            this.btnEditarCita = new System.Windows.Forms.Button();
            this.lblRegistro = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.vistaCitas)).BeginInit();
            this.SuspendLayout();
            // 
            // vistaCitas
            // 
            this.vistaCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.vistaCitas.Location = new System.Drawing.Point(29, 63);
            this.vistaCitas.Name = "vistaCitas";
            this.vistaCitas.Size = new System.Drawing.Size(542, 150);
            this.vistaCitas.TabIndex = 0;
            // 
            // btnEliminarCita
            // 
            this.btnEliminarCita.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarCita.Location = new System.Drawing.Point(71, 230);
            this.btnEliminarCita.Name = "btnEliminarCita";
            this.btnEliminarCita.Size = new System.Drawing.Size(153, 36);
            this.btnEliminarCita.TabIndex = 1;
            this.btnEliminarCita.Text = "Eliminar Cita";
            this.btnEliminarCita.UseVisualStyleBackColor = true;
            this.btnEliminarCita.Click += new System.EventHandler(this.btnEliminarCita_Click);
            // 
            // btnEditarCita
            // 
            this.btnEditarCita.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarCita.Location = new System.Drawing.Point(357, 230);
            this.btnEditarCita.Name = "btnEditarCita";
            this.btnEditarCita.Size = new System.Drawing.Size(153, 36);
            this.btnEditarCita.TabIndex = 2;
            this.btnEditarCita.Text = "Editar Cita";
            this.btnEditarCita.UseVisualStyleBackColor = true;
            this.btnEditarCita.Click += new System.EventHandler(this.btnEditarCita_Click);
            // 
            // lblRegistro
            // 
            this.lblRegistro.AutoSize = true;
            this.lblRegistro.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegistro.Location = new System.Drawing.Point(24, 23);
            this.lblRegistro.Name = "lblRegistro";
            this.lblRegistro.Size = new System.Drawing.Size(170, 26);
            this.lblRegistro.TabIndex = 3;
            this.lblRegistro.Text = "Registro de citas";
            // 
            // FormularioAdministrador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 292);
            this.Controls.Add(this.lblRegistro);
            this.Controls.Add(this.btnEditarCita);
            this.Controls.Add(this.btnEliminarCita);
            this.Controls.Add(this.vistaCitas);
            this.Name = "FormularioAdministrador";
            this.Text = "FormularioAdministrador";
            this.Load += new System.EventHandler(this.FormularioAdministrador_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vistaCitas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView vistaCitas;
        private System.Windows.Forms.Button btnEliminarCita;
        private System.Windows.Forms.Button btnEditarCita;
        private System.Windows.Forms.Label lblRegistro;
    }
}