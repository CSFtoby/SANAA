using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using System.Data.OracleClient;

namespace Pry_SANAA_Interface
{
    static class InterfaceSANAA
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        
        public static string string_db_oracle;
        public static OracleConnection connOracle;
        public static string vl_tnsnames = "";
        public static string vl_user = "";
        public static string vl_pass = "";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmListener());
            
        }
        public static void p_obtener_string_conexion_oracle(out string pa_string)
        {
            string vl_string = "Data Source=" + vl_tnsnames + ";Persist Security Info=True;User ID=" + vl_user + ";Password=" + vl_pass;
            pa_string = vl_string;
        }
    }
}
