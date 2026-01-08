using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A.GiaoDien
{
    public static class CsvExportHelper
    {
        public static void ExportToCsv(DataTable dt, string filePath)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                StringBuilder sb = new StringBuilder();

                // Get column headers
                string[] columnNames = dt.Columns.Cast<DataColumn>().Select(column => QuoteValue(column.ColumnName)).ToArray();
                sb.AppendLine(string.Join(",", columnNames));

                // Get rows
                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(field => QuoteValue(field.ToString())).ToArray();
                    sb.AppendLine(string.Join(",", fields));
                }

                // Write to file with UTF-8 BOM encoding for Excel compatibility
                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Xuất dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Lỗi khi xuất dữ liệu: {0}", ex.Message), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string QuoteValue(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }
            
            // Should quote if contains comma, quote, or newline
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}
