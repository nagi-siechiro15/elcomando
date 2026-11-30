using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.IO;

namespace eydvzegvfbh
{
    public partial class product_ctrl : UserControl
    {
        public product_ctrl()
        {
            InitializeComponent();
        }
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=gestionprouduit;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0";
        DataTable Dt_produit_category = new DataTable();
        DataTable Dt_category = new DataTable();
        SqlDataAdapter adapterProduit;
        SqlDataAdapter adapterCategory;

        DataSet ds = new DataSet();
        SqlDataAdapter adapterJoin;
        private void product_ctrl_Load(object sender, EventArgs e)
        {
            refresh();
        }
        private void refresh()
        {
            SqlConnection cnx = new SqlConnection(connectionString);

            adapterProduit = new SqlDataAdapter("SELECT * FROM products", cnx);
            adapterCategory = new SqlDataAdapter("SELECT * FROM category", cnx);

            adapterProduit.Fill(ds, "products");
            adapterCategory.Fill(ds, "category");

            string req = "SELECT p.id_product, p.name_product, c.id_category, c.name_category, p.prix, p.quantity, p.descriptions " +
                "FROM products p INNER JOIN category c ON p.id_category = c.id_category";

            adapterJoin = new SqlDataAdapter(req, cnx);

            adapterJoin.Fill(ds, "ProduitCategory");

            dataGridView1.DataSource = ds.Tables["ProduitCategory"];

            comboBox1.DataSource = ds.Tables["products"];
            comboBox1.DisplayMember = "id_product";
            comboBox1.ValueMember = "id_product";

            comboBox2.DataSource = ds.Tables["category"];
            comboBox2.DisplayMember = "name_category";
            comboBox2.ValueMember = "id_category";


        }

        private void button10_Click(object sender, EventArgs e)
        {
            var visibleColumns = dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .Where(column => column.Visible)
                .ToList();

            var dataRows = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .ToList();

            if (visibleColumns.Count == 0 || dataRows.Count == 0)
            {
                MessageBox.Show("Aucune donnée à imprimer.", "Impression",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string fileName = Path.Combine(
                     Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Liste_produits_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".rtf"
                        );
                using var writer = new System.IO.StreamWriter(fileName,
                    false, System.Text.Encoding.Unicode);

                writer.WriteLine("<html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word'>");
                writer.WriteLine("<head><meta charset='utf-16'><style>");
                writer.WriteLine("body { font-family: Calibri; font-size: 11pt; }");
                writer.WriteLine("table { border-collapse: collapse; width: 100%; }");
                writer.WriteLine("th, td { border: 1px solid black; padding: 5px; }");
                writer.WriteLine("th { background-color: #D9E2F3; font-weight: bold; }");
                writer.WriteLine("h1 { font-size: 16pt; }");
                writer.WriteLine("@page Section1 { size: 8.5in 11in; margin: 0.5in; } div.Section1 { page: Section1; }");
                writer.WriteLine("</style></head><body><div class='Section1'>");
                writer.WriteLine("<h1>Liste des produits</h1><table><thead><tr>");

                foreach (var column in visibleColumns)
                    writer.WriteLine("<th>" + EscapeHtml(column.HeaderText) + "</th>");

                writer.WriteLine("</tr></thead><tbody>");

                foreach (var row in dataRows)
                {
                    writer.WriteLine("<tr>");
                    foreach (var column in visibleColumns)
                    {
                        string value = row.Cells[column.Index].Value?.ToString() ?? string.Empty;
                        writer.WriteLine("<td>" + EscapeHtml(value) + "</td>");
                    }
                    writer.WriteLine("</tr>");
                }

                writer.WriteLine("</tbody></table></div></body></html>");

                var processStartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = fileName,
                    UseShellExecute = true
                };

                System.Diagnostics.Process.Start(processStartInfo);
            }
            catch (Exception exception)
            {
                MessageBox.Show("Impossible d'imprimer le tableau dans Word : " + exception.Message,
                    "Erreur d'impression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeHtml(string text)
        {
            return System.Net.WebUtility.HtmlEncode(text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataRow dr = ds.Tables["products"].NewRow();

            dr["name_product"] = textBox1.Text;
            dr["prix"] = Convert.ToDecimal(textBox2.Text);
            dr["quantity"] = numericUpDown1.Value;
            dr["id_category"] = comboBox2.SelectedValue;
            dr["descriptions"] = richTextBox1.Text;

            ds.Tables["products"].Rows.Add(dr);




            MessageBox.Show("Produit ajouté !");
            refresh();





        }

        private void button9_Click(object sender, EventArgs e)
        {
            SqlCommandBuilder cb = new SqlCommandBuilder(adapterProduit);

            adapterProduit.Update(ds.Tables["products"]);

            MessageBox.Show("Enregistrement réussi !");
            ds.Tables["ProduitCategory"].Clear();

            adapterJoin.Fill(ds, "ProduitCategory");

            dataGridView1.DataSource = ds.Tables["ProduitCategory"];
        }
    }
}
