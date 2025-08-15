using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//Encabezados para trabajar con .JSON
using System.IO; //Lee y escribe archivos
using System.Text.Json; //Serializar y deserializar JSON
using CITAS;

namespace CITAS {
    public partial class FormularioHabitante : Form {
        public FormularioHabitante() {
            InitializeComponent();
        }
        private void FormularioHabitante_Load(object sender, EventArgs e) {

            fechaHoraSeleccion.Value = DateTime.Now; //Verifica la fecha del día de hoy

            List<Departamento> departamentos; //Lista para departamentos
            string jsonArchivo = "departamentos.json"; //Archivo JSON

            //Desabilita las Text Box
            txtNombre.Enabled = false;
            txtTelefono.Enabled = false;
            txtEdad.Enabled = false;
          
            cmbDepartamentos.SelectedIndexChanged += cmbDepartamentos_SelectedIndexChanged; //Evento de Text Box

            try {
                string jsonString = File.ReadAllText(jsonArchivo); //Se lee todo el archivo JSON
                departamentos = JsonSerializer.Deserialize<List<Departamento>>(jsonString); //Convertimos JSON a una lista

                cmbDepartamentos.DataSource = departamentos; //Asignar la lista a el Combo Box
                cmbDepartamentos.DisplayMember = "departamentoNumero"; //Lo que se muestra en el Combo Box
            } catch (Exception ex) {
                MessageBox.Show("Error al leer el archivo .JSON" + ex.Message); //Error al leer el archivo
            }

        }
        private void cmbDepartamentos_SelectedIndexChanged(object sender, EventArgs e) {
            
            Departamento dept = (Departamento)cmbDepartamentos.SelectedItem; //Departamento seleccionado
            //Llenado de campos
            if(dept != null && dept.habitante != null && dept.habitante.edad != 0) {
                txtNombre.Text = dept.habitante.nombreCompleto;
                txtTelefono.Text = dept.habitante.numeroTelefono;
                txtEdad.Text = dept.habitante.edad.ToString();
            } else {
                txtNombre.Text = "";
                txtTelefono.Text = "";
                txtEdad.Text = "";
            }
        }
        private void btnCita_Click(object sender, EventArgs e) {

            //Departamento seleccionado en el ComboBox
            Departamento dept = (Departamento)cmbDepartamentos.SelectedItem;

            //Validación de que haya un departamento seleccionado y que no esté vacío
            if (dept == null || string.IsNullOrEmpty(dept.departamentoNumero)) {
                MessageBox.Show("Por favor, selecciona un departamento válido.");
                return;
            }

            //Obtener la fecha y hora seleccionadas en el DateTimePicker
            DateTime fechaHora = fechaHoraSeleccion.Value;

            //Validación que la fecha y hora no sean anteriores a la hora y fecha actual
            if (fechaHora < DateTime.Now) {
                MessageBox.Show("La fecha y hora de la cita no pueden ser anteriores al momento actual.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salimos si la fecha es inválida
            }

            //Obtener el propósito seleccionado en el ComboBox
            string proposito;
            
           if(cmbTipoCita.SelectedItem != null) {
                proposito = cmbTipoCita.SelectedItem.ToString();
            } else {
                proposito = null;
            }


            //Validar que haya un propósito elegido
            if (string.IsNullOrEmpty(proposito)) {
                MessageBox.Show("Por favor, selecciona un propósito para la visita.");
                return;
            }

            //Obtener el texto del campo de detalles
            string detalles = detallesCita.Text.Trim();

            //Crear un nuevo objeto Cita con los datos
            Cita nuevaCita = new Cita {
                departamentoNumero = dept.departamentoNumero, // El número del departamento
                fechaHora = fechaHora,                        // Fecha y hora de la cita
                proposito = proposito,                        // Motivo de la cita
                estado = "pendiente",                         // Estado inicial de la cita
                detalles = detalles                           // Detalles
            };

            //Lista donde se guardan las citas
            List<Cita> citas = new List<Cita>();

            //Ruta del archivo .JSON donde se guardan las
            string rutaCitas = "citas.json";

            //Archivo de citas existente en .JSON
            if (File.Exists(rutaCitas)) {
                string citasJson = File.ReadAllText(rutaCitas); //Lee contenido del archivo

                var resultado = JsonSerializer.Deserialize<List<Cita>>(citasJson); //Convertir a lista

                if (resultado != null) {
                    citas = resultado;
                } else {
                    citas = new List<Cita>();
                }  
            }
            //Agregar la nueva cita a la lista
            citas.Add(nuevaCita);

            //Convertir la lista a .JSON 
            string jsonGuardar = JsonSerializer.Serialize(citas, new JsonSerializerOptions { WriteIndented = true });

            //Guardar el .JSON
            File.WriteAllText(rutaCitas, jsonGuardar);

            //Desplegar la cita en MessageBox
            string mensaje = $"Cita guardada:\n" +
                             $"Departamento: {nuevaCita.departamentoNumero}\n" +
                             $"Fecha y Hora: {nuevaCita.fechaHora}\n" +
                             $"Propósito: {nuevaCita.proposito}\n" +
                             $"Detalles: {nuevaCita.detalles}\n" +
                             $"Estado: {nuevaCita.estado}";

            MessageBox.Show(mensaje, "Detalles de la Cita");

            //Confirmación de cita guardada
            MessageBox.Show("Cita guardada correctamente.");

            //Limpiar el formulario
            cmbDepartamentos.SelectedIndex = 0; // Vuelve al primer elemento
            fechaHoraSeleccion.Value = DateTime.Now; // Restablece la fecha/hora
            cmbTipoCita.SelectedIndex = -1;   // Quita selección del propósito
            detallesCita.Clear();               // Limpia el campo de detalles

        }
        private void btnAbrirAdmin_Click(object sender, EventArgs e) {
            FormularioAdministrador adminFormulario = new FormularioAdministrador();
            adminFormulario.ShowDialog();
        }

    }
}
