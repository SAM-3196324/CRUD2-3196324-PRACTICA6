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
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm2.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                // Reutilizamos tu lógica de conexión
                CONEXION cn = new CONEXION();
                cn.conec();
                using (SqlConnection conn = new SqlConnection(cn.cadena))
                {
                    string query = "INSERT INTO ALUMNO (CodigoAlumno, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, Edad, Direccion) " +
                                   "VALUES (@cod, @nom1, @nom2, @ape1, @ape2, @edad, @dir)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);
                    cmd.Parameters.AddWithValue("@nom1", txtPrimerN.Text);
                    cmd.Parameters.AddWithValue("@nom2", txtSegundoN.Text);
                    cmd.Parameters.AddWithValue("@ape1", txtPrimerA.Text);
                    cmd.Parameters.AddWithValue("@ape2", txtSegundoA.Text);
                    cmd.Parameters.AddWithValue("@edad", int.Parse(txtEdad.Text));
                    cmd.Parameters.AddWithValue("@dir", txtDireccion.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Alumno registrado correctamente.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al insertar: " + ex.Message + "');</script>");
            }
        }

        protected void Button6_Click(object sender, EventArgs e)
        {

            try
            {
                CONEXION cn = new CONEXION();
                cn.conec();
                using (SqlConnection conn = new SqlConnection(cn.cadena))
                {
                    string query = "SELECT * FROM ALUMNO WHERE CodigoAlumno = @cod";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtCodigo.Text = dr["CodigoAlumno"].ToString();
                        txtPrimerN.Text = dr["PrimerNombre"].ToString();
                        txtSegundoN.Text = dr["SegundoNombre"].ToString();
                        txtPrimerA.Text = dr["PrimerApellido"].ToString();
                        txtSegundoA.Text = dr["SegundoApellido"].ToString();
                        txtEdad.Text = dr["Edad"].ToString();
                        txtDireccion.Text = dr["Direccion"].ToString();
                        // ... llenar los demás campos
                        Response.Write("<script>alert('Registro encontrado.');</script>");
                    }
                    else
                    {
                        Response.Write("<script>alert('No se encontró ningún alumno con ese código.');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error en la búsqueda: " + ex.Message + "');</script>");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            txtCodigo.Text = "";
            txtPrimerN.Text = "";
            txtPrimerA.Text = "";
            txtSegundoA.Text = "";
            txtEdad.Text = "";
            txtDireccion.Text = "";
            txtSegundoN.Text = "";

        }

        private void CargarGrilla(string filtro)
        {
            CONEXION cn = new CONEXION();
            cn.conec();

            using (SqlConnection con = new SqlConnection(cn.cadena))
            {
                string query = "SELECT * FROM ALUMNO";

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    query += " WHERE CodigoAlumno LIKE @filtro";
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
                    string query = "DELETE FROM ALUMNO WHERE CodigoAlumno = @cod";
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
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se encontró ningún alumno con ese código')", true);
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

            try
            {
                CONEXION cn = new CONEXION();
                cn.conec();

                using (SqlConnection con = new SqlConnection(cn.cadena))
                {
                    string query = "UPDATE ALUMNO SET PrimerNombre = @nom1, SegundoNombre = @nom2, PrimerApellido = @ape1, SegundoApellido = @ape2, Edad = @edad, Direccion = @dir WHERE CodigoAlumno = @cod";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nom1", txtPrimerN.Text.Trim());
                    cmd.Parameters.AddWithValue("@nom2", txtSegundoN.Text.Trim());
                    cmd.Parameters.AddWithValue("@ape1", txtPrimerA.Text.Trim());
                    cmd.Parameters.AddWithValue("@ape2", txtSegundoA.Text.Trim());
                    cmd.Parameters.AddWithValue("@edad", int.Parse(txtEdad.Text.Trim()));
                    cmd.Parameters.AddWithValue("@dir", txtDireccion.Text.Trim());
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
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se encontró ningún alumno con ese código')", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al actualizar: " + ex.Message + "')", true);
            }
        }
    }
}
