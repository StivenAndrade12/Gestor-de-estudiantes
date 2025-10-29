using DataSerializers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace GestorEstudiantes
{
    public partial class Form1 : Form
    {
        private List<Estudiante> estudiantesMemoria = new List<Estudiante>();
        private Estudiante estudianteSeleccionado = null;
        private string rutaFichaActual = "";

        public Form1()
        {
            InitializeComponent();

            // --- INICIO DE LA CORRECCIÓN ---
            // Conectamos manualmente el botón 'Filtrar', ya que el diseñador a veces no lo hace.
            if (this.btnFiltrar != null)
            {
                this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            }

            // Se eliminó la conexión para btnBuscar porque el botón fue eliminado.
            // --- FIN DE LA CORRECCIÓN ---

            // Conexión manual del evento Load
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        // Taller Paso 1.3: Se ejecuta al cargar el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            if (ProbarConexion())
            {
                CargarDatosDesdeBD();
            }
            // Taller Paso 3.1: Configura el ComboBox de filtros
            cbFiltroGenero.Items.AddRange(new object[] { "Todos", "Masculino", "Femenino" });
            cbFiltroGenero.SelectedIndex = 0;
        }

        private bool ProbarConexion()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["GestorEstudiantesConnection"].ConnectionString))
                {
                    conn.Open();
                    MessageBox.Show("Conexión a la base de datos exitosa!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}\nAsegúrate de que el script de la BD se haya ejecutado y la cadena de conexión sea correcta.");
                Logger.LogError("ProbarConexion: " + ex.Message);
                return false;
            }
        }

        private void CargarDatosDesdeBD()
        {
            try
            {
                // Taller 2.1: Llama al método actualizado
                estudiantesMemoria = DbSerializer.LoadFromDb();
                ActualizarVisualizacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos desde la base de datos: " + ex.Message);
                Logger.LogError("CargarDatosDesdeBD: " + ex.Message);
            }
        }

        // Taller 2.2: Actualizado para la nueva lógica de inserción
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            // Taller 1.2: Usa la nueva clase Estudiante
            var nuevoEstudiante = new Estudiante
            {
                Nombre = txtNombre.Text.Trim(),
                Edad = int.Parse(txtEdad.Text.Trim()),
                Nota1 = double.Parse(txtNota1.Text.Trim().Replace('.', ',')), // Usamos double
                Nota2 = double.Parse(txtNota2.Text.Trim().Replace('.', ',')), // Usamos double
                Nota3 = double.Parse(txtNota3.Text.Trim().Replace('.', ',')), // Usamos double
                Genero = rbMasculino.Checked ? "Masculino" : "Femenino",
            };

            // Recoge las actividades para pasarlas al método Insert
            var actividades = new List<string>();
            if (chkDeportes.Checked) actividades.Add("Deportes");
            if (chkMusica.Checked) actividades.Add("Música");
            if (chkArte.Checked) actividades.Add("Arte");

            try
            {
                // Taller 2.2: Llama al nuevo método Insert con dos parámetros
                DbSerializer.Insert(nuevoEstudiante, actividades);
                MessageBox.Show("Estudiante registrado exitosamente.");
                LimpiarRegistro();
                CargarDatosDesdeBD(); // Recarga los datos
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el estudiante: " + ex.Message);
                Logger.LogError($"InsertarEstudiante ({nuevoEstudiante.Nombre}): {ex.Message}");
            }
        }

        // Taller 3.2: Botón Guardar Cambios (Actualizar)
        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (estudianteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un estudiante para editar.");
                return;
            }

            if (!ValidarCampos()) return;

            // Actualiza el objeto en memoria
            estudianteSeleccionado.Nombre = txtNombre.Text.Trim();
            estudianteSeleccionado.Edad = int.Parse(txtEdad.Text.Trim());
            estudianteSeleccionado.Nota1 = double.Parse(txtNota1.Text.Trim().Replace('.', ','));
            estudianteSeleccionado.Nota2 = double.Parse(txtNota2.Text.Trim().Replace('.', ','));
            estudianteSeleccionado.Nota3 = double.Parse(txtNota3.Text.Trim().Replace('.', ','));
            estudianteSeleccionado.Genero = rbMasculino.Checked ? "Masculino" : "Femenino";

            var actividades = new List<string>();
            if (chkDeportes.Checked) actividades.Add("Deportes");
            if (chkMusica.Checked) actividades.Add("Música");
            if (chkArte.Checked) actividades.Add("Arte");

            try
            {
                // Llama al nuevo método Update
                DbSerializer.Update(estudianteSeleccionado, actividades);
                MessageBox.Show("Cambios guardados correctamente.");
                LimpiarRegistro();
                CargarDatosDesdeBD();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios: " + ex.Message);
                Logger.LogError($"UpdateEstudiante ({estudianteSeleccionado.Nombre}): {ex.Message}");
            }
        }

        // Taller 4.1: Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (estudianteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un estudiante para eliminar.");
                return;
            }

            var confirmResult = MessageBox.Show($"¿Estás seguro de eliminar a {estudianteSeleccionado.Nombre}?",
                                             "Confirmar Eliminación", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    DbSerializer.Delete(estudianteSeleccionado.Id);
                    MessageBox.Show("Estudiante eliminado correctamente.");
                    LimpiarRegistro();
                    CargarDatosDesdeBD();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar el estudiante: " + ex.Message);
                    Logger.LogError($"DeleteEstudiante ({estudianteSeleccionado.Id}): {ex.Message}");
                }
            }
        }

        // Taller 3.3: Botón para filtrar (ahora es el único método de búsqueda)
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                string genero = cbFiltroGenero.SelectedItem?.ToString();
                if (genero == "Todos") genero = null;

                // Usamos el TxtFiltroNombre que creaste
                string nombre = txtFiltroNombre.Text.Trim();
                if (string.IsNullOrEmpty(nombre)) nombre = null;

                // Llama al nuevo método de filtrado en la DLL
                estudiantesMemoria = DbSerializer.GetFilteredEstudiantes(genero, nombre);
                ActualizarVisualizacion();

                if (estudiantesMemoria.Count == 0)
                {
                    MessageBox.Show("No se encontraron estudiantes con esos filtros.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}");
                Logger.LogError("btnFiltrar_Click: " + ex.Message);
            }
        }

        // Taller 4.2: Botón de Reporte
        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            try
            {
                // Llama al método de reporte en la DLL
                string reporte = DbSerializer.GenerarReporte();
                MessageBox.Show(reporte, "Reporte de Estudiantes");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message);
                Logger.LogError("GenerarReporte: " + ex.Message);
            }
        }

        // Taller 3.1: Muestra Promedio y Estado en la tabla
        private void ActualizarVisualizacion()
        {
            dgvDatos.DataSource = null;

            // Usamos LINQ para crear una lista anónima que incluya las propiedades calculadas
            var displayList = estudiantesMemoria.Select(est => new {
                est.Id, // Ocultaremos esta
                est.Nombre,
                est.Edad,
                est.Genero,
                Promedio = est.Promedio.ToString("N2"), // Formatea el promedio a 2 decimales
                est.Estado
            }).ToList();

            dgvDatos.DataSource = displayList;

            // Oculta la columna Id
            if (dgvDatos.Columns.Count > 0 && dgvDatos.Columns["Id"] != null)
                dgvDatos.Columns["Id"].Visible = false;

            // Actualiza la lista de nombres
            lstNombres.Items.Clear();
            foreach (var estudiante in estudiantesMemoria)
            {
                lstNombres.Items.Add(estudiante.Nombre);
            }
        }

        // Método actualizado para cargar actividades por separado
        private void SeleccionarEstudiante(int index)
        {
            if (index < 0 || index >= estudiantesMemoria.Count) return;

            estudianteSeleccionado = estudiantesMemoria[index];

            // Rellena los campos de texto
            txtNombre.Text = estudianteSeleccionado.Nombre;
            txtEdad.Text = estudianteSeleccionado.Edad.ToString();
            txtNota1.Text = estudianteSeleccionado.Nota1.ToString();
            txtNota2.Text = estudianteSeleccionado.Nota2.ToString();
            txtNota3.Text = estudianteSeleccionado.Nota3.ToString();
            rbMasculino.Checked = estudianteSeleccionado.Genero == "Masculino";
            rbFemenino.Checked = estudianteSeleccionado.Genero == "Femenino";

            // --- Lógica nueva para cargar actividades ---
            // Cada vez que seleccionamos un estudiante, hacemos una consulta rápida 
            // para traer solo sus actividades.
            List<string> actividades = new List<string>();
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["GestorEstudiantesConnection"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Actividad FROM Actividades WHERE EstudianteId = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", estudianteSeleccionado.Id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                actividades.Add(reader["Actividad"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar actividades: " + ex.Message);
                Logger.LogError("SeleccionarEstudiante/Actividades: " + ex.Message);
            }
            // Actualiza los checkboxes
            chkDeportes.Checked = actividades.Contains("Deportes");
            chkMusica.Checked = actividades.Contains("Música");
            chkArte.Checked = actividades.Contains("Arte");
            // --- Fin de la lógica nueva ---

            ActualizarEstadoPictureBox(estudianteSeleccionado);
        }

        // Sincroniza la Lista y la Tabla
        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null && dgvDatos.CurrentRow.Index < estudiantesMemoria.Count)
            {
                int index = dgvDatos.CurrentRow.Index;
                if (lstNombres.SelectedIndex != index)
                {
                    // Evita un bucle infinito de eventos
                    if (lstNombres.Items.Count > index)
                    {
                        lstNombres.SelectedIndex = index;
                    }
                }
                SeleccionarEstudiante(index);
            }
        }

        // Sincroniza la Tabla y la Lista
        private void lstNombres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNombres.SelectedIndex != -1)
            {
                int index = lstNombres.SelectedIndex;
                if (dgvDatos.CurrentRow == null || (dgvDatos.CurrentRow != null && dgvDatos.CurrentRow.Index != index))
                {
                    dgvDatos.ClearSelection();
                    if (index < dgvDatos.Rows.Count)
                    {
                        dgvDatos.Rows[index].Selected = true;
                        // Mueve el foco de la celda actual en la tabla
                        dgvDatos.CurrentCell = dgvDatos.Rows[index].Cells["Nombre"]; // O la primera celda visible
                    }
                }
                SeleccionarEstudiante(index);
            }
        }

        #region Métodos Auxiliares (No cambian mucho)

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtNota1.Text) || string.IsNullOrWhiteSpace(txtNota2.Text) || string.IsNullOrWhiteSpace(txtNota3.Text))
            {
                MessageBox.Show("Faltan campos obligatorios.");
                return false;
            }
            if (!rbMasculino.Checked && !rbFemenino.Checked)
            {
                MessageBox.Show("Debes seleccionar el género.");
                return false;
            }
            return true;
        }

        private void LimpiarRegistro()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
            chkDeportes.Checked = false;
            chkMusica.Checked = false;
            chkArte.Checked = false;
            estudianteSeleccionado = null;
            pictureBoxEstado.Image = null;
            if (dgvDatos.Rows.Count > 0) dgvDatos.ClearSelection();
            lstNombres.ClearSelected();
        }

        private void ActualizarEstadoPictureBox(Estudiante datos)
        {
            try
            {
                // Usa la propiedad calculada de la clase Estudiante
                pictureBoxEstado.Image = (datos.Estado == "Aprobado") ?
                    System.Drawing.Image.FromFile("Resources/aprobado.png") :
                    System.Drawing.Image.FromFile("Resources/reprobado.png");
            }
            catch (FileNotFoundException)
            {
                pictureBoxEstado.Image = null; // No muestra nada si no encuentra las imágenes
            }
            catch (Exception ex)
            {
                Logger.LogError("ActualizarEstadoPictureBox: " + ex.Message);
            }
        }

        private void btnGenerarFicha_Click(object sender, EventArgs e)
        {
            if (estudianteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un estudiante para generar la ficha.");
                return;
            }

            rutaFichaActual = GenerarFichaEstudiante(estudianteSeleccionado);
            if (!string.IsNullOrEmpty(rutaFichaActual))
            {
                MessageBox.Show($"Ficha generada correctamente en:\n{Path.GetFullPath(rutaFichaActual)}");
                lstLog.Items.Add($"Ficha generada para {estudianteSeleccionado.Nombre}");
            }
        }

        private string GenerarFichaEstudiante(Estudiante datos)
        {
            // Añadimos Promedio y Estado a la ficha
            string contenido = $"Ficha del Estudiante\n\n" +
                              $"Nombre: {datos.Nombre}\n" +
                              $"Edad: {datos.Edad}\n" +
                              $"Nota 1: {datos.Nota1}\n" +
                              $"Nota 2: {datos.Nota2}\n" +
                              $"Nota 3: {datos.Nota3}\n" +
                              $"Promedio: {datos.Promedio:N2}\n" + // Añadido
                              $"Estado: {datos.Estado}\n" +       // Añadido
                              $"Género: {datos.Genero}\n";

            string rutaFicha = "ficha_estudiante_seleccionado.txt";
            try
            {
                File.WriteAllText(rutaFicha, contenido);
            }
            catch (Exception ex)
            {
                Logger.LogError("GenerarFichaEstudiante: " + ex.Message);
                MessageBox.Show("Error al escribir la ficha: " + ex.Message);
                return null;
            }
            return rutaFicha;
        }

        private void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            string destino = txtEmailDestino.Text.Trim();
            string asunto = txtAsunto.Text.Trim();
            string cuerpo = txtCuerpo.Text.Trim();

            if (string.IsNullOrEmpty(rutaFichaActual) || !File.Exists(rutaFichaActual))
            {
                MessageBox.Show("No se ha generado la ficha del estudiante. Genera la ficha antes de enviar el correo.");
                return;
            }

            try
            {
                string usuario = ConfigurationManager.AppSettings["smtpUser"];
                string pass = ConfigurationManager.AppSettings["smtpPass"];
                string host = ConfigurationManager.AppSettings["smtpHost"];
                int port = int.Parse(ConfigurationManager.AppSettings["smtpPort"]);

                using (MailMessage mensaje = new MailMessage(usuario, destino, asunto, cuerpo))
                {
                    mensaje.Attachments.Add(new Attachment(rutaFichaActual));
                    using (SmtpClient cliente = new SmtpClient(host, port))
                    {
                        cliente.EnableSsl = true;
                        cliente.Credentials = new NetworkCredential(usuario, pass);
                        cliente.Send(mensaje);
                    }
                }
                lstLog.Items.Add("Correo enviado con la ficha adjunta.");
                MessageBox.Show("Correo enviado exitosamente.");
            }
            catch (Exception ex)
            {
                lstLog.Items.Add($"Error enviando correo: {ex.Message}");
                MessageBox.Show("Error enviando correo: " + ex.Message);
                Logger.LogError("btnEnviarCorreo_Click: " + ex.Message);
            }
        }

        // --- MÉTODO btnBuscar_Click ELIMINADO ---
        // La funcionalidad ahora está en btnFiltrar_Click

        #endregion
    }
}

