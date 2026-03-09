using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;

namespace XzPsh
{
    //此类为Excel基础类，可参考学习
    public class ExcelHelper : IDisposable
    {
        private Excel._Application excelApplication = null;
        public Excel._Workbook workbook = null;
        public Excel._Worksheet worksheet = null;
        private object missing = System.Reflection.Missing.Value;

        public ExcelHelper()
        {
            if (excelApplication == null)
            {
                excelApplication = new Excel.Application();
            }
        }

        /// <summary>
        /// ~
        /// </summary>
        ~ExcelHelper()
        {
            if (excelApplication != null)
                excelApplication.Quit();
        }

        /// <summary>
        /// 释放非托管资源
        /// </summary>
        public void Dispose()
        {
            try
            {
                if (excelApplication != null)
                {
                    if (!workbook.Saved)
                        this.Close(false);
                    excelApplication.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApplication);

                    GC.Collect(System.GC.GetGeneration(worksheet));
                    GC.Collect(System.GC.GetGeneration(workbook));
                    GC.Collect(System.GC.GetGeneration(excelApplication));
                    if (excelApplication != null)
                    {
                        excelApplication = null;
                    }
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }
            }
            catch
            {
            }
            finally
            {
                GC.Collect();
            }
        }

        /// <summary>
        /// 设置当前工作表
        /// </summary>
        public int CurrentWorksheetIndex
        {
            set
            {
                if (value <= 0 || value > workbook.Worksheets.Count)
                    throw new ArgumentException("索引超出范围");
                else
                {
                    object index = value;
                    worksheet = workbook.Worksheets[index] as Excel._Worksheet;
                }
            }
        }

        /// <summary>
        /// 打开一个Excel工作薄
        /// </summary>
        /// <param name="fileName"></param>
        public void OpenWorkbook(string fileName)
        {
            workbook = excelApplication.Workbooks.Open(fileName, missing, missing, missing, missing, missing,
                missing, missing, missing, missing, missing, missing, missing, missing, missing);
            if (workbook.Worksheets.Count > 0)
            {
                int index = 1;
                worksheet = workbook.Worksheets[index] as Excel._Worksheet;
            }
        }

        /// <summary>
        /// 添加一个工作表
        /// </summary>
        /// <param name="SheetName"></param>
        /// <returns></returns>
        public Excel.Worksheet AddSheet(string sheetName)
        {
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Worksheets.Add(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
            worksheet.Name = sheetName;
            return worksheet;
        }

        /// <summary>
        /// 删除一个Sheet
        /// </summary>
        /// <param name="sheetName"></param>
        public void DeleteSheet(string sheetName)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            excelApplication.DisplayAlerts = false;
            sheet.Delete();
            excelApplication.DisplayAlerts = true;
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        public void Save()
        {
            if (workbook != null)
            {
                workbook.Save();
            }
        }

        /// <summary>
        /// 关闭文档
        /// </summary>
        /// <param name="isSave"></param>
        public void Close(bool isSave)
        {
            object obj_Save = isSave;
            workbook.Close(obj_Save, missing, missing);
        }

        /// <summary>
        /// 设置当前工作表中某单元格的值
        /// </summary>
        /// <param name="range"></param>
        /// <param name="value"></param>
        public void SetRangeValue(string range, object value)
        {
            SetRangeValue(worksheet.Name, range, value);
        }

        /// <summary>
        /// 设置工作表中某单元格的值
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="range"></param>
        /// <param name="value"></param>
        public void SetRangeValue(string sheetName, string range, object value)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            sheet.get_Range(range, missing).Value2 = value;
        }

        /// <summary>
        /// 删除某个Range，右侧左移
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="rangeStr"></param>
        public void DeleteRange(string sheetName, string rangeStr)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            sheet.get_Range(rangeStr, missing).Delete(Excel.XlDeleteShiftDirection.xlShiftToLeft);
        }

        /// <summary>
        /// 删除某个Range，右侧左移
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="rangeStr"></param>
        public void DeleteRange(string rangeStr)
        {
            DeleteRange(worksheet.Name, rangeStr);
        }

        /// <summary>
        /// 合并单元格
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="range1"></param>
        /// <param name="range2"></param>
        public void Merge(string sheetName, string range1, string range2)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            Excel.Range range = worksheet.get_Range(range1, range2);
            range.Merge(true);
        }

        /// <summary>
        /// 合并单元格
        /// </summary>
        /// <param name="range1"></param>
        /// <param name="range2"></param>
        public void Merge(string range1, string range2)
        {
            Merge(worksheet.Name, range1, range2);
        }

        /// <summary>
        /// 设置一个单元格的属性
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="range"></param>
        /// <param name="size">大小</param>
        /// <param name="name">字体</param>
        /// <param name="color">颜色</param>
        /// <param name="HorizontalAlignment">对齐方式</param>
        public void SetCellProperty(string sheetName, string rangeStr, double fontSize, string fontName,
            double height, Excel.Constants horizontalStyle)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            Excel.Range range = sheet.get_Range(rangeStr, missing);
            range.Font.Size = fontSize;
            range.Font.Name = fontName;
            //range.Font.Color = fontColor;
            range.RowHeight = height;
            range.HorizontalAlignment = horizontalStyle;
        }

        /// <summary>
        /// 设置一个单元格的属性
        /// </summary>
        /// <param name="range"></param>
        /// <param name="fontSize"></param>
        /// <param name="fontName"></param>
        /// <param name="fontColor"></param>
        /// <param name="horizontalStyle"></param>
        public void SetCellProperty(string range, double fontSize, string fontName,
            double height, Excel.Constants horizontalStyle)
        {
            SetCellProperty(worksheet.Name, range, fontSize, fontName,
                         height, horizontalStyle);
        }

        /// <summary>
        /// 设定Range的边框格式
        /// </summary>
        /// <param name="rangeStart"></param>
        /// <param name="rangeEnd"></param>
        /// <param name="topStyle"></param>
        /// <param name="rightStyle"></param>
        /// <param name="bottomStyle"></param>
        /// <param name="leftStyle"></param>
        public void SetRangeBorderStyle(string sheetName, string rangeStr, Excel.XlLineStyle topStyle,
            Excel.XlLineStyle rightStyle, Excel.XlLineStyle bottomStyle, Excel.XlLineStyle leftStyle)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            Excel.Range range = sheet.get_Range(rangeStr, missing);
            range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].LineStyle = topStyle;
            range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].LineStyle = rightStyle;
            range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].LineStyle = bottomStyle;
            range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle = leftStyle;
        }

        /// <summary>
        /// 设定Range的边框格式
        /// </summary>
        /// <param name="rangeStr"></param>
        /// <param name="topStyle"></param>
        /// <param name="rightStyle"></param>
        /// <param name="bottomStyle"></param>
        /// <param name="leftStyle"></param>
        public void SetRangeBorderStyle(string rangeStr, Excel.XlLineStyle topStyle,
            Excel.XlLineStyle rightStyle, Excel.XlLineStyle bottomStyle, Excel.XlLineStyle leftStyle)
        {
            SetRangeBorderStyle(worksheet.Name, rangeStr, topStyle,
             rightStyle, bottomStyle, leftStyle);
        }

        /// <summary>
        /// 设定Range数字格式
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="rangeStr"></param>
        /// <param name="format"></param>
        public void SetRangeNumberFormat(string sheetName, string rangeStr, string format)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            Excel.Range range = sheet.get_Range(rangeStr, missing);
            range.NumberFormat = format;//0%
        }

        /// <summary>
        /// 设定Range数字格式
        /// </summary>
        /// <param name="rangeStr"></param>
        /// <param name="format"></param>
        public void SetRangeNumberFormat(string rangeStr, string format)
        {
            SetRangeNumberFormat(worksheet.Name, rangeStr, format);
        }

        /// <summary>
        /// 将数据表格添加到Excel指定工作表的指定位置
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="ws"></param>
        /// <param name="startX"></param>
        /// <param name="startY"></param>
        public void AddTable(System.Data.DataTable dt, int startX, int startY)
        {
            for (int i = 0; i <= dt.Rows.Count - 1; i++)
            {
                for (int j = 0; j <= dt.Columns.Count - 1; j++)
                {

                    worksheet.Cells[i + startX, j + startY] = dt.Rows[i][j];
                }
            }
        }

        /// <summary>
        /// 加入分页符
        /// </summary>
        /// <param name="rangeStr"></param>
        /// <param name="lineNumber"></param>
        public void AddPageBreak(string rangeStr, int lineNumber)
        {
            Excel.Range range = worksheet.get_Range("A" + lineNumber.ToString(), missing);
            worksheet.HPageBreaks.Add(range);
        }

        /// <summary>
        /// 加入分页符
        /// </summary>
        /// <param name="lineNumber"></param>
        public void AddPageBreak(int lineNumber)
        {
            AddPageBreak(worksheet.Name, lineNumber);
        }

        /// <summary>
        /// 从当前工作表数据区域复制数据到另一个区域
        /// </summary>
        /// <param name="sheetFromRange"></param>
        /// <param name="sheetToRange"></param>
        public void CopyRange2Range(string sheetFromRange, string sheetToRange)
        {
            CopyRange2Range(worksheet.Name, worksheet.Name, sheetFromRange, sheetToRange);
        }

        /// <summary>
        /// 从一个表的某个数据区域复制数据到另一个表的某个区域
        /// </summary>
        /// <param name="sheetFromName"></param>
        /// <param name="sheetToName"></param>
        /// <param name="sheetFromRange"></param>
        /// <param name="sheetToRange"></param>
        public void CopyRange2Range(string sheetFromName, string sheetToName, string sheetFromRange, string sheetToRange)
        {
            Excel.Worksheet sheetFrom = workbook.Worksheets[sheetFromName] as Excel.Worksheet;
            Excel.Worksheet sheetTo = workbook.Worksheets[sheetToName] as Excel.Worksheet;

            sheetFrom.get_Range(sheetFromRange, missing).Copy(sheetTo.get_Range(sheetToRange, missing));
        }

        /// <summary>
        /// 移动Range到另一个Range
        /// </summary>
        /// <param name="FromRange"></param>
        /// <param name="ToRange"></param>
        public void MoveRange2Range(string FromRange, string ToRange)
        {
            MoveRange2Range(worksheet.Name, FromRange, ToRange);
        }

        /// <summary>
        /// 移动Range到另一个Range
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="FromRange"></param>
        /// <param name="ToRange"></param>
        public void MoveRange2Range(string sheetName, string FromRange, string ToRange)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            sheet.get_Range(FromRange, missing).Cut(sheet.get_Range(ToRange, missing));
        }

        /// <summary>
        /// 重设当前工作目录的打印区域
        /// </summary>
        public void ResetPrintArea()
        {
            SetPrintArea(worksheet.Name, "");
        }

        /// <summary>
        /// 重设工作目录的打印区域
        /// </summary>
        public void ResetPrintArea(string sheetName)
        {
            SetPrintArea(sheetName, "");
        }

        /// <summary>
        /// 设定工作目录的打印区域
        /// </summary>
        /// <param name="area"></param>
        public void SetPrintArea(string area)
        {
            SetPrintArea(worksheet.Name, area);
        }

        /// <summary>
        /// 设定工作目录的打印区域
        /// </summary>
        /// <param name="sheetName"></param>
        /// <param name="area"></param>
        public void SetPrintArea(string sheetName, string area)
        {
            Excel.Worksheet sheet = workbook.Worksheets[sheetName] as Excel.Worksheet;
            sheet.PageSetup.PrintArea = area;
        }

        /// <summary>
        /// 将当前工作表中的表格数据复制到剪切板
        /// </summary>
        public void Copy()
        {
            if (worksheet != null)
            {
                try
                {
                    worksheet.UsedRange.Select();
                }
                catch { }
                worksheet.UsedRange.Copy(missing);
            }
        }
        /// <summary>
        /// 将图片插入到指定单元格位置，并设置图片的宽度和高度
        /// </summary>
        /// <param name="rng">单元格</param>
        /// <param name="sheet">工作表</param>
        /// <param name="picturePath">图片路径</param>
        public void InsertPicture(Excel.Range rng, Excel._Worksheet sheet, string picturePath)
        {
            rng.Select();
            float picLeft, picTop, picWidth, picHeight;
            try
            {
                picLeft = Convert.ToSingle(rng.Left);
                picTop = Convert.ToSingle(rng.Top);
                picWidth = Convert.ToSingle(rng.Width);
                picHeight = Convert.ToSingle(rng.Height);
                //参数含义：
                //图片路径
                //是否链接到文件
                //图片插入时是否随文档一起保存
                //图片在文档中的坐标位置 
                //图片显示的宽度和高度
                sheet.Shapes.AddPicture(picturePath, Microsoft.Office.Core.MsoTriState.msoFalse,
                Microsoft.Office.Core.MsoTriState.msoTrue, picLeft, picTop, picWidth, picHeight);
            }
            catch (Exception ex)
            {
                MessageBox.Show("错误：" + ex.Message);
            }

        }




    }
}
