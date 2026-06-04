using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRUD2_3196324
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            try
            {
                CONEXION cn = new CONEXION();
                cn.conec();

                using (SqlConnection conn = new SqlConnection(cn.cadena))
                {
                    string query = "SELECT * FROM MATERIA WHERE CodigoMateria = @cod";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // Mostramos los datos encontrados en los TextBox
                        txtNombreMat.Text = dr["NombreMateria"].ToString();
                        txtUV.Text = dr["UV"].ToString();
                        txtRequisitos.Text = dr["PreRequisitos"].ToString();

                        Response.Write("<script>alert('Materia encontrada.');</script>");
                    }
                    else
                    {
                        Response.Write("<script>alert('No existe una materia con ese código.');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error en la búsqueda: " + ex.Message + "');</script>");
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            // 1. Validamos primero que el campo UV sea un número para evitar que el programa se cierre
            if (!int.TryParse(txtUV.Text, out int uvNumerico))
            {
                Response.Write("<script>alert('Por favor, ingresa un número válido en el campo UV.');</script>");
                return;
            }

            try
            {
                CONEXION cn = new CONEXION();
                cn.conec();

                // Usamos 'using' para que la conexión se cierre sola pase lo que pase
                using (SqlConnection conn = new SqlConnection(cn.cadena))
                {
                    // Escribimos la consulta asegurando que los nombres sean idénticos a SQL
                    string sql = "INSERT INTO MATERIA (CodigoMateria, NombreMateria, UV, PreRequisitos) " + "VALUES (@cod, @nom, @uv, @pre)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Agregamos los parámetros uno por uno
                        cmd.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@nom", txtNombreMat.Text.Trim());
                        cmd.Parameters.AddWithValue("@uv", uvNumerico);
                        cmd.Parameters.AddWithValue("@pre", txtRequisitos.Text.Trim());

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        Response.Write("<Script>alert('Éxito! La materia se guardó correctamente'.);</Script>");

                        // Limpiamos los campos
                        txtCodigo.Text = "";
                        txtNombreMat.Text = "";
                        txtUV.Text = "";
                        txtRequisitos.Text = "";
                        txtCodigo.Focus(); // Ponemos el cursor de nuevo al inicio
                    }
                }
            }
            catch (Exception ex)
            {
                // Si sale un error, aquí nos dirá exactamente qué pasó
                Response.Write("<Script>alert('Error detectado: " + ex.Message + "');</Script>");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            txtCodigo.Text = "";
            txtNombreMat.Text = "";
            txtRequisitos.Text = "";
            txtUV.Text = "";

        }
        private void CargarGrilla(string filtro)
        {
            CONEXION cn = new CONEXION();
            cn.conec();

            using (SqlConnection con = new SqlConnection(cn.cadena))
            {
                string query = "SELECT * FROM MATERIA";

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    query += " WHERE CodigoMateria LIKE @filtro";
                }

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                    }

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();
                }
            }
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            CargarGrilla("");
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            try
            {
                CONEXION cn = new CONEXION();
                cn.conec();

                using (SqlConnection con = new SqlConnection(cn.cadena))
                {
                    string query = "DELETE FROM MATERIA WHERE CodigoMateria = @cod";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());

                    con.Open();
                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Eliminado')", true);
                        CargarGrilla("");
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se encontró ninguna materia con ese código')", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al eliminar: " + ex.Message + "')", true);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            if (!int.TryParse(txtUV.Text, out int uvNumerico))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, ingresa un número válido en el campo UV')", true);
                return;
            }

            try
            {
                CONEXION cn = new CONEXION();
                cn.conec();

                using (SqlConnection con = new SqlConnection(cn.cadena))
                {
                    string query = "UPDATE MATERIA SET NombreMateria = @nom, UV = @uv, PreRequisitos = @pre WHERE CodigoMateria = @cod";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nom", txtNombreMat.Text.Trim());
                    cmd.Parameters.AddWithValue("@uv", uvNumerico);
                    cmd.Parameters.AddWithValue("@pre", txtRequisitos.Text.Trim());
                    cmd.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());

                    con.Open();
                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Actualizado')", true);
                        CargarGrilla("");
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se encontró ninguna materia con ese código')", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al actualizar: " + ex.Message + "')", true);
            }
        }

        protected void Button7_Click(object sender, EventArgs e)
        {

            Response.Redirect("WebForm1.aspx");
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
