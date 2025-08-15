using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CITAS {
    public partial class FormularioAdministrador : Form {
        public FormularioAdministrador() {
            InitializeComponent();
        }

        private void FormularioAdministrador_Load(object sender, EventArgs e) {

            CargarTodasCitas();
        }
        private void CargarTodasCitas() {
            string rutaCitas = "citas.json";
            if (!File.Exists(rutaCitas)) {
                File.WriteAllText(rutaCitas, "[]");
            }

            string citasJson = File.ReadAllText(rutaCitas);
            List<Cita> citas = JsonSerializer.Deserialize<List<Cita>>(citasJson) ?? new List<Cita>();

            vistaCitas.DataSource = citas;


        }
        private void btnEliminarCita_Click(object sender, EventArgs e) {
                      
            //Obtener la cita seleccionada
            Cita citaSeleccionada = (Cita)vistaCitas.CurrentRow.DataBoundItem;

            //Leer todas las citas
            string rutaCitas = "citas.json";
            List<Cita> citas = new List<Cita>();
            if (File.Exists(rutaCitas)) {
                string citasJson = File.ReadAllText(rutaCitas);
                citas = JsonSerializer.Deserialize<List<Cita>>(citasJson) ?? new List<Cita>();
            }

            if (vistaCitas.CurrentRow == null) { //Validación para eliminar una cita
                MessageBox.Show("Selecciona una cita para eliminar.");
                return;
            }

            //Validación de eliminación de la cita
            var result = MessageBox.Show("¿Deseas eliminar esta cita?", "Confirma la eliminación", MessageBoxButtons.YesNo);
            if (result == DialogResult.No) {
                return;
            }

            //Quitar la cita seleccionada
            citas.RemoveAll(c =>
                c.departamentoNumero == citaSeleccionada.departamentoNumero &&
                c.fechaHora == citaSeleccionada.fechaHora &&
                c.proposito == citaSeleccionada.proposito);

            //Guardar los cambios
            File.WriteAllText(rutaCitas, JsonSerializer.Serialize(citas, new JsonSerializerOptions { WriteIndented = true }));

            //Recargar lista de citas en el DataGridView
            CargarTodasCitas();

            MessageBox.Show("Cita eliminada.");
        }
        private void btnEditarCita_Click(object sender, EventArgs e) {
            // Obtener la lista actual desde el DataGridView
            var citasEditadas = (List<Cita>)vistaCitas.DataSource;

            // Guardar en el archivo JSON
            string rutaCitas = "citas.json";
            File.WriteAllText(rutaCitas, JsonSerializer.Serialize(citasEditadas, new JsonSerializerOptions { WriteIndented = true }));

            MessageBox.Show("Cambios guardados.");
        }
    }
}


        

