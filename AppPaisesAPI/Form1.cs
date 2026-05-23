using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppPaisesAPI
{
    public partial class frm1 : Form
    {
        public frm1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.ReadOnly = true;
            dgvResultados.AllowUserToAddRows = false;

            picBandera.SizeMode = PictureBoxSizeMode.Zoom;
            lblEstado.Text = "Estado: Listo";
            LimpiarLabels();
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            await ConsultarPais();
        }

        private async Task ConsultarPais()
        {
            string paisBuscado = txtPais.Text.Trim();

            if (paisBuscado == "")
            {
                MessageBox.Show("Ingrese el nombre de un país.");
                txtPais.Focus();
                return;
            }

            try
            {
                lblEstado.Text = "Estado: Consultando API...";
                btnConsultar.Enabled = false;

                string url = "https://restcountries.com/v3.1/name/" + Uri.EscapeDataString(paisBuscado);

                using (HttpClient cliente = new HttpClient())
                {
                    cliente.Timeout = TimeSpan.FromSeconds(15);

                    HttpResponseMessage respuesta = await cliente.GetAsync(url);
                    string json = await respuesta.Content.ReadAsStringAsync();

                    if (!respuesta.IsSuccessStatusCode)
                    {
                        MessageBox.Show("No se encontró información del país ingresado.");
                        lblEstado.Text = "Estado: País no encontrado.";
                        return;
                    }

                    List<Pais> listaPaises = JsonConvert.DeserializeObject<List<Pais>>(json);

                    if (listaPaises == null || listaPaises.Count == 0)
                    {
                        MessageBox.Show("No se encontraron resultados.");
                        lblEstado.Text = "Estado: Sin resultados.";
                        return;
                    }

                    Pais datosPais = listaPaises[0];

                    MostrarDatosPais(datosPais);
                    MostrarTabla(listaPaises);

                    lblEstado.Text = "Estado: Consulta realizada correctamente.";
                }
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("La consulta tardó demasiado. Revise su conexión a internet.");
                lblEstado.Text = "Estado: Tiempo agotado.";
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("No se pudo conectar con la API. Revise su conexión a internet.");
                lblEstado.Text = "Estado: Error de conexión.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message);
                lblEstado.Text = "Estado: Error.";
            }
            finally
            {
                btnConsultar.Enabled = true;
            }
        }

        private void MostrarDatosPais(Pais datosPais)
        {
            lblNombre.Text = datosPais.name != null ? datosPais.name.common : "-";
            lblNombreOficial.Text = datosPais.name != null ? datosPais.name.official : "-";
            lblCapital.Text = datosPais.capital != null && datosPais.capital.Count > 0 ? datosPais.capital[0] : "-";
            lblRegion.Text = datosPais.region ?? "-";
            lblSubregion.Text = datosPais.subregion ?? "-";
            lblPoblacion.Text = datosPais.population.ToString("N0");
            lblArea.Text = datosPais.area.ToString("N2") + " km²";
            lblIdiomas.Text = ObtenerIdiomas(datosPais.languages);
            lblMonedas.Text = ObtenerMonedas(datosPais.currencies);

            if (datosPais.flags != null && datosPais.flags.png != null)
                picBandera.Load(datosPais.flags.png);
            else
                picBandera.Image = null;
        }

        private string ObtenerIdiomas(Dictionary<string, string> idiomas)
        {
            if (idiomas == null || idiomas.Count == 0)
                return "-";

            string texto = "";

            foreach (var item in idiomas)
            {
                texto += item.Value + ", ";
            }

            return texto.TrimEnd(',', ' ');
        }

        private string ObtenerMonedas(Dictionary<string, Moneda> monedas)
        {
            if (monedas == null || monedas.Count == 0)
                return "-";

            string texto = "";

            foreach (var item in monedas)
            {
                string simbolo = item.Value.symbol != null ? item.Value.symbol : "";
                texto += item.Value.name + " " + simbolo + ", ";
            }

            return texto.TrimEnd(',', ' ');
        }

        private void MostrarTabla(List<Pais> listaPaises)
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Capital");
            tabla.Columns.Add("Región");
            tabla.Columns.Add("Subregión");
            tabla.Columns.Add("Población");
            tabla.Columns.Add("Área");

            foreach (Pais p in listaPaises)
            {
                string nombre = p.name != null ? p.name.common : "-";
                string capital = p.capital != null && p.capital.Count > 0 ? p.capital[0] : "-";
                string region = p.region ?? "-";
                string subregion = p.subregion ?? "-";

                tabla.Rows.Add(
                    nombre,
                    capital,
                    region,
                    subregion,
                    p.population.ToString("N0"),
                    p.area.ToString("N2")
                );
            }

            dgvResultados.DataSource = tabla;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPais.Clear();
            dgvResultados.DataSource = null;
            picBandera.Image = null;
            lblEstado.Text = "Estado: Listo";
            LimpiarLabels();
            txtPais.Focus();
        }

        private void LimpiarLabels()
        {
            lblNombre.Text = "-";
            lblNombreOficial.Text = "-";
            lblCapital.Text = "-";
            lblRegion.Text = "-";
            lblSubregion.Text = "-";
            lblPoblacion.Text = "-";
            lblArea.Text = "-";
            lblIdiomas.Text = "-";
            lblMonedas.Text = "-";
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}