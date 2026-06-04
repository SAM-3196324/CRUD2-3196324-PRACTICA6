using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CRUD2_3196324
{
    public class CONEXION
    {
        public string servidor, usuario, clave, db;
        public string cadena;

        public void conec()
        {
            servidor = @"SAM\SQLEXPRESS";
            db = "BD_3196324";
            // Usaremos seguridad integrada (tu usuario de Windows) que es lo más común en local
            cadena = $"Data Source={servidor};Initial Catalog={db};Integrated Security=True;TrustServerCertificate=True";
        }
    }
}