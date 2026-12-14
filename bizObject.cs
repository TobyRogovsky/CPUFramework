using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CPUFramework
{
    public class bizObject
    {
        string _tablename = string.Empty; string _getsproc = string.Empty; string _updatesproc = string.Empty; string _deletesproc = string.Empty;
        string _primarykeyname = string.Empty; string _pkparamname = string.Empty;
        DataTable _datatable = new();
        public bizObject(string tablename)
        {
            _tablename = tablename;
            _getsproc = tablename + "Get";
            _updatesproc = tablename + "Update";
            _deletesproc = tablename + "Delete";
            _primarykeyname = tablename + "ID";
            _pkparamname = "@" + _primarykeyname;
        }
        public DataTable Load(int primarykeyvalue)
        {
            DataTable dt = new();
            SqlCommand cmd = SQLUtility.GetSQLCommand(_getsproc);
            SQLUtility.SetParamValue(cmd, _pkparamname, primarykeyvalue);
            dt = SQLUtility.GetDT(cmd);
            _datatable = dt;
            return dt;
        }
        public void Delete(DataTable datatable)
        {
            int id = (int)datatable.Rows[0][_primarykeyname];
            SqlCommand cmd = SQLUtility.GetSQLCommand(_deletesproc);
            SQLUtility.SetParamValue(cmd, _pkparamname, id);
            SQLUtility.ExecuteSQL(cmd);

        }
        public void Save(DataTable datatable)
        {
            datatable.Columns["PresidentId"]!.ReadOnly = false;

            if (datatable.Rows.Count == 0)
            {
                throw new Exception($"Cannot call {_tablename} save method because no rows in table");
            }
            DataRow r = datatable.Rows[0];
            SQLUtility.SaveDataRow(r, _updatesproc);
        }
    }
}
