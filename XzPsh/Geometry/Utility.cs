using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Office.Interop.Excel;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.ApplicationServices;
using System.IO;
using System.Windows.Forms;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace XzPsh
{
    class Utility
    {
        public static double Deg2Rad(double rad)
        {
            return rad * 180.0 / Math.PI;
        }

        public static double Rad2Deg(double deg)
        {
            return deg / 180.0 * Math.PI;
        }
        /// <summary>
        /// 将数据表输出到Excel中
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="fileName"></param>
        public static void SaveTo(System.Data.DataTable dt, string fileName)
        {
            int columnIndex = 1;
            int rowIndex = 1;
            var xlApp = new Microsoft.Office.Interop.Excel.Application();
            xlApp.DefaultFilePath = fileName;
            xlApp.DisplayAlerts = true;
            xlApp.SheetsInNewWorkbook = 1;
            Workbook xlBook = xlApp.Workbooks.Add(true);
            //将DataTable的列名导入Excel第一行
            foreach (System.Data.DataColumn column in dt.Columns)
            {
                xlApp.Cells[rowIndex, columnIndex] = column.ColumnName;
                Range range = xlApp.Cells[rowIndex, columnIndex];
                range.Font.Size = "16";
                range.Font.Bold = true;
                range.EntireRow.AutoFit();
                range.EntireColumn.AutoFit();
                columnIndex++;
            }
            //将DataTable中的数据导入到Excel表中
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                columnIndex = 1;
                rowIndex++;
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    xlApp.Cells[rowIndex, columnIndex] = dt.Rows[i][j].ToString();
                    Range range = xlApp.Cells[rowIndex, columnIndex];
                    range.EntireRow.AutoFit();
                    range.Font.Size = "14";
                    range.HorizontalAlignment = Constants.xlCenter;
                    range.EntireColumn.AutoFit();
                    columnIndex++;
                }
            }
            xlBook.SaveCopyAs(fileName);
            xlApp = null;
            xlBook = null;
        }

        /// <summary>
        /// 数据表中第一列元素相同的，将其余列进行sum求和  并且 合并起来
        /// </summary>
        /// <param name="dt">数据表</param>
        /// <returns>数据表</returns>
        public static System.Data.DataTable MergeDt(System.Data.DataTable dt)
        {
            //将第一列按列名进行排序 
            DataRow[] rows = dt.Select(null, dt.Columns[0].ColumnName);
            string name = null;
            for (int i = rows.Length - 1; i >= 0; i--)
            {
                //如果1个列中有不同的，则为新的分组
                if (rows[i][dt.Columns[0].ColumnName].ToString() != name)
                {
                    name = rows[i][dt.Columns[0].ColumnName].ToString();
                }
                else
                {
                    //将其余列元素进行sum求和
                    rows[i][dt.Columns[1].ColumnName] = Convert.ToInt32(rows[i + 1][dt.Columns[1].ColumnName].ToString()) + Convert.ToInt32(rows[i][dt.Columns[1].ColumnName].ToString());
                    rows[i][dt.Columns[2].ColumnName] = Convert.ToInt32(rows[i + 1][dt.Columns[2].ColumnName].ToString()) + Convert.ToInt32(rows[i][dt.Columns[2].ColumnName].ToString());
                    rows[i + 1].Delete();//将上一行从原来的DataTable中移除。
                }
            }
            return dt;
        }

        /// <summary>
        /// Excel表中，列数及字母的对应
        /// </summary>
        /// <param name="num">列数</param>
        /// <returns>列数对应字母</returns>
        public static string NumToAlph(int num)
        {
            string alph = null;
            int asc;
            if (num < 27)
            {
                asc = num + 64;
                alph = char.ToString((char)asc);
            }
            else
            {
                asc = num + 38;
                alph = "A" + (char)asc;
            }
            return alph;

        }

        /// <summary>
        /// 匹配串联块中的车位数
        /// </summary>
        /// <param name="connectText"></param>
        /// <returns></returns>
        public static string MatchNumText(MText connectText)
        {
            var connectString = connectText.Text;
            var pattern = "-[0-9]+车位|-[0-9]+组";
            var match = Regex.Match(connectString, pattern);
            var carCountText = Regex.Match(match.Value, "[0-9]+");
            return carCountText.Value;
        }


        /// <summary>
        /// 打开CA图纸
        /// </summary>
        /// <param name="FileName">图纸路径</param>
        public static void OpenCadDrawing(string FileName)
        {
            DocumentCollection d = ZwSoft.ZwCAD.ApplicationServices.Application.DocumentManager;
            if (File.Exists(FileName))
            {
                Document doc = d.Open(FileName, false);
                d.MdiActiveDocument = doc;
            }
            else
            {
                ZwSoft.ZwCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nDrawing can not be found !");
            }
        }


    }
}
