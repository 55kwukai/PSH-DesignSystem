using System;
using System.Collections.Generic;
using System.Linq;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.DatabaseServices;
using System.IO;
using System.Data;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    public static class Statistics
    {

        public static int TotalCarCount { get; set; }

        /// <summary>
        /// 统计车位总数
        /// </summary>
        /// <returns></returns>
        public static void CalParkCount()
        {
            int totalParkCount = 0;
            //室内车位数统计
            if (LayerOp.ExistLayerLike("ParkArea"))
            {
                var connects = EntityOp.GetEntitiesOnLayer(LayerEnum.ParkArea1);
                connects.AddRange(EntityOp.GetEntitiesOnLayerLike(LayerEnum.ParkArea2));
                connects.AddRange(EntityOp.GetEntitiesOnLayerLike(LayerEnum.ParkArea3));
                totalParkCount = GetCarFromConnects(connects);
            }
            //室外车位数统计
            else if (LayerOp.ExistLayer(LayerEnum.OutdoorCar))
            {
                var connects = EntityOp.GetEntitiesOnLayer(LayerEnum.OutdoorConnect);
                totalParkCount = GetCarFromConnects(connects);
            }

            TotalCarCount = totalParkCount;

        }

        /// <summary>
        /// 读取串联块获得车位数
        /// </summary>
        /// <param name="connects">串联块</param>
        /// <returns></returns>
        public static int GetCarFromConnects(List<Entity> connects)
        {
            int totalParkCount = 0;
            foreach (var connect in connects)
            {
                var carCount = GetCarFromConnect(connect);
                totalParkCount += carCount;
            }
            return totalParkCount;

        }

        /// <summary>
        /// 从单个串联块获得车位数
        /// </summary>
        /// <param name="connect"></param>
        /// <returns></returns>
        public static int GetCarFromConnect(Entity connect)
        {
            int carCount = 0;
            if (connect is BlockReference br)
            {
                var dbObjects = new DBObjectCollection();
                br.Explode(dbObjects);
                foreach (DBObject dbObject in dbObjects)
                {
                    if (dbObject is MText connectString)
                    {
                        var carCountText = Utility.MatchNumText(connectString);
                        int.TryParse(carCountText, out carCount);
                    }
                }
            }
            else if (connect is MText connectString)
            {
                var carCountText = Utility.MatchNumText(connectString);
                int.TryParse(carCountText, out carCount);
            }
            return carCount;
        }

        /// <summary>
        /// 计算每个机型所提供的车位
        /// </summary>
        /// <param name="ep">机型参数</param>
        /// <returns>车位个数</returns>
        public static int CalCarCount(EquipParam ep)
        {
            int carCount = 0;
            if (ep.m_type == EquipEnum._AA || ep.m_type == EquipEnum._AB)
            {
                if (ep.m_number == "01")
                {
                    carCount = ep.m_tierCount * ep.m_columnCount - 1;
                }
                else
                {
                    carCount = (ep.m_tierCount * ep.m_columnCount - 1) * 2;
                }
            }
            else if (ep.m_type == EquipEnum._AC)
            {
                if (ep.m_number == "01")
                {
                    carCount = ep.m_tierCount * ep.m_columnCount - 2;
                }
                else
                {
                    carCount = (ep.m_tierCount * ep.m_columnCount - 2) * 2;
                }
            }
            else if (ep.m_type == EquipEnum._H2 || ep.m_type == EquipEnum._H3)
            {
                if (ep.m_number == "01")
                {
                    carCount = ep.m_columnCount;
                }
                else
                {
                    carCount = ep.m_columnCount * 2;
                }
            }
            else if (ep.m_type == EquipEnum._AE)
            {
                if (ep.m_number == "01")
                {
                    carCount = ep.m_tierCount * ep.m_columnCount - 3;
                }
                else
                {
                    carCount = (ep.m_tierCount * ep.m_columnCount - 3) * 2;
                }
            }
            //其余则是(PSH+数字)系列
            else
            {
                for (int i = 2; i < 9; i++)
                {
                    if (ep.m_type == "PSH" + i)
                    {
                        if (ep.m_number == "01")
                        {
                            carCount = ep.m_tierCount * ep.m_columnCount - (i - 1);
                        }
                        else
                        {
                            carCount = (ep.m_tierCount * ep.m_columnCount - (i - 1)) * 2;
                        }
                        break;
                    }
                }
            }
            return carCount;

        }

        /// <summary>
        /// 计算两个设备串联增加的车位
        /// </summary>
        /// <returns>串联增加的车位个数</returns>
        public static int CalConAddCount(EquipParam ep)
        {
            int conAddCount = 0;
            for (int i = 2; i < 9; i++)
            {
                if (ep.m_type == "PSH" + i)
                {
                    conAddCount = i - 1;
                    break;
                }
            }
            if (ep.m_type == EquipEnum._AA || ep.m_type == EquipEnum._AB)
            {
                conAddCount = 1;
            }
            else if (ep.m_type == EquipEnum._AC)
            {
                conAddCount = 2;
            }
            else if (ep.m_type == EquipEnum._AE)
            {
                conAddCount = 3;
            }
            return conAddCount;
        }

        /// <summary>
        /// 计算三个设备串联增加的车位
        /// </summary>
        /// <param name="ep"></param>
        /// <returns>增加车位数是两个串联的两倍</returns>
        public static int CalConAddCount2(EquipParam ep)
        {
            return CalConAddCount(ep) * 2;
        }

        /// <summary>
        /// 将数据表输出到Excel中 即统计表
        /// </summary>
        /// <param name="dt">数据统计表</param>
        /// <param name="fileName">统计表保存路径</param>
        public static void SaveToStati(List<System.Data.DataTable> dts, string fileName)
        {
            //声明Excel应用程序
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
            //默认文件路径
            xlApp.DefaultFilePath = fileName;
            //Excel中显示特定的警告和信息，true为显示
            xlApp.DisplayAlerts = true;
            //工作表数目
            xlApp.SheetsInNewWorkbook = 6;
            Workbooks books = xlApp.Workbooks;
            //创建新的Excel文件
            Workbook workBook = books.Add(true);
            Worksheet sheet;
            int n = 0;
            foreach (var dt in dts)
            {
                if (n == 0)
                {
                    sheet = workBook.Sheets[1] as Worksheet;
                }
                else
                {
                    sheet = workBook.Worksheets.Add(Type.Missing, Type.Missing, 1, XlSheetType.xlWorksheet);
                }
                sheet = GetSheetHeader(sheet, n);
                int columnIndex = 3;
                int rowIndex = 7;
                //将DataTable中的数据导入到Excel表中       ***不包含DataTable的表头
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    columnIndex = 3;
                    rowIndex++;
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        xlApp.Cells[rowIndex, columnIndex] = dt.Rows[i][j].ToString();
                        Range range = xlApp.Cells[rowIndex, columnIndex];
                        range.EntireRow.AutoFit();
                        range.Font.Size = "10";
                        range.HorizontalAlignment = Constants.xlCenter;
                        range.EntireColumn.AutoFit();
                        columnIndex++;
                    }
                }
                n++;
            }
            workBook.SaveCopyAs(fileName);
            xlApp = null;
            workBook = null;
        }

        /// <summary>
        /// 获取Equip统计表的表头
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        public static Worksheet GetSheetHeader(Worksheet sheet, int n)
        {
            //依次定义表头及其属性（合并单元格、字体字号等）
            Database db = CadEnv.GetDataBase();
            sheet.Cells[2, 3] = "PSH机型区数对应表";
            sheet.Cells[3, 3] = "项目名称";
            sheet.Cells[3, 4] = db.Filename;
            sheet.Cells[4, 3] = "项目型号";
            sheet.Cells[4, 4] = Setting._dataBag._carTypeCount.Keys.ElementAt(n);
            sheet.Cells[5, 3] = "项目总车位数";
            sheet.Cells[5, 4] = Setting._dataBag._carTypeCount.Values.ElementAt(n);
            sheet.Cells[6, 3] = "系统区号";
            sheet.Cells[6, 4] = "方案图区号";
            sheet.Cells[6, 5] = "车长";
            sheet.Cells[6, 6] = "车宽";
            sheet.Cells[6, 7] = "车高";
            sheet.Cells[6, 8] = "载重";
            sheet.Cells[6, 9] = "车位数";
            sheet.Cells[6, 10] = "边梁宽度";
            sheet.Cells[6, 11] = "车板内径";
            sheet.get_Range("C2", "K2").Merge();
            sheet.get_Range("C2", "K2").Font.Size = 18;
            //设置表头上部分字体、列宽、行高等
            sheet.get_Range("C3", "O7");
            sheet.get_Range("C3", "O7").Font.Size = 10;
            sheet.get_Range("C3", "O7").ColumnWidth = 15;
            sheet.get_Range("C3", "O7").RowHeight = 24;

            sheet.get_Range("D3", "K3").Merge();
            sheet.get_Range("D4", "K4").Merge();
            sheet.get_Range("D5", "K5").Merge();

            sheet.get_Range("C6", "C7").Merge();
            sheet.get_Range("D6", "D7").Merge();
            sheet.get_Range("E6", "E7").Merge();
            sheet.get_Range("F6", "F7").Merge();
            sheet.get_Range("G6", "G7").Merge();
            sheet.get_Range("H6", "H7").Merge();
            sheet.get_Range("I6", "I7").Merge();
            sheet.get_Range("J6", "J7").Merge();
            sheet.get_Range("K6", "K7").Merge();

            sheet.Columns.HorizontalAlignment = XlHAlign.xlHAlignCenter;
            sheet.Name = Setting._dataBag._carTypeCount.Keys.ElementAt(n);

            return sheet;
        }


        #region 老版本插入到CAD中图表
        /// <summary>
        /// 插入到CAD中的车位表
        /// </summary>
        /// <param name="sheet">输入的sheet表</param>
        /// <returns></returns>
        public static void GetCadTable(string filePath, List<System.Data.DataTable> tables)
        {
            //声明Excel应用程序
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
            //默认文件路径
            xlApp.DefaultFilePath = filePath;
            //Excel中显示特定的警告和信息，true为显示
            xlApp.DisplayAlerts = true;
            //工作表数目
            xlApp.SheetsInNewWorkbook = 1;
            Workbooks books = xlApp.Workbooks;
            //创建新的Excel文件
            Workbook workBook = books.Add(true);
            Worksheet sheet;
            sheet = workBook.Sheets[1] as Worksheet;
            sheet.Cells[5, 3] = "停车位统计表";
            sheet.Cells[6, 2] = "机型";
            sheet.Cells[6, 3] = "序号";
            sheet.Cells[6, 4] = "容车规格";
            sheet.Cells[7, 4] = "车长(mm)";
            sheet.Cells[7, 5] = "车宽(mm)";
            sheet.Cells[7, 6] = "地面一层";
            sheet.Cells[7, 8] = "地面二层";
            sheet.Cells[6, 10] = "车位数";
            sheet.Cells[6, 11] = "对应区域";
            sheet.Cells[6, 12] = "区数量";
            sheet.Cells[8, 6] = "车高(mm)";
            sheet.Cells[8, 7] = "载重(KG)";
            sheet.Cells[8, 8] = "车高(mm)";
            sheet.Cells[8, 9] = "载重(KG)";

            sheet.get_Range("C5", "K5").Merge();
            sheet.get_Range("B6", "B8").Merge();
            sheet.get_Range("C6", "C8").Merge();
            sheet.get_Range("D6", "I6").Merge();
            sheet.get_Range("D7", "D8").Merge();
            sheet.get_Range("E7", "E8").Merge();

            sheet.get_Range("F7", "G7").Merge();
            sheet.get_Range("H7", "I7").Merge();
            sheet.get_Range("J6", "J8").Merge();
            sheet.get_Range("K6", "K8").Merge();
            sheet.get_Range("L6", "L8").Merge();

            Statistics.GetCadTableContent(tables, sheet);
            workBook.SaveCopyAs(filePath);
            sheet.UsedRange.Select();
            sheet.UsedRange.Copy(Type.Missing);
            xlApp = null;
            workBook = null;
        }

        /// <summary>
        /// 获取插入到CAD中表格的内容
        /// </summary>
        /// <param name="tables">DataTables</param>
        /// <param name="sheet">Excel中一个sheet</param>
        public static void GetCadTableContent(List<System.Data.DataTable> tables, Worksheet sheet)
        {
            int rowIndex = 9;
            int columnIndex = 3;
            int n = 0;
            foreach (var table in tables)
            {
                sheet.Cells[rowIndex, 2] = Setting._dataBag._carTypeCount.Keys.ElementAt(n);
                sheet.get_Range("B" + rowIndex, "B" + (rowIndex + table.Rows.Count - 1)).Merge();
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    columnIndex = 3;
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        sheet.Cells[rowIndex, columnIndex] = table.Rows[i][j];
                        Range range = sheet.Cells[rowIndex, columnIndex];
                        range.EntireRow.AutoFit();
                        range.Font.Size = "10";
                        range.HorizontalAlignment = Constants.xlCenter;
                        range.EntireColumn.AutoFit();
                        columnIndex++;
                    }
                    rowIndex++;
                }
                n++;
            }
            sheet.Columns.HorizontalAlignment = XlHAlign.xlHAlignCenter;
            sheet.Cells[rowIndex, 2] = "机械车位数总计：" + Statistics.TotalCarCount.ToString();
            sheet.get_Range("B" + rowIndex, "G" + rowIndex).Merge(); ;
            rowIndex++;
            sheet.Cells[rowIndex, 2] = "备注说明：";
            Range r1 = sheet.get_Range("B" + rowIndex, "K" + rowIndex);
            r1.Merge();
            r1.HorizontalAlignment = Constants.xlLeft;
            rowIndex++;
            sheet.Cells[rowIndex, 2] = "图中符号 代表电源引入点、接地点。";
            //插入电源引入点图片
            //ExcelHelper eh = new ExcelHelper();
            //eh.InsertPicture(sheet.Cells[rowIndex, 3], sheet, Setting.PowerFileDir);
            Range r2 = sheet.get_Range("B" + rowIndex, "L" + rowIndex);
            r2.Merge();
            r2.HorizontalAlignment = Constants.xlLeft;
            rowIndex++;
            sheet.Cells[rowIndex, 2] = "设备所使用的电源为三相五线制380V、50HZ，设备电源及接地点请甲方自行迁至图示所示位置。";
            Range r3 = sheet.get_Range("B" + rowIndex, "L" + rowIndex);
            r3.Merge();
            r3.HorizontalAlignment = Constants.xlLeft;
            rowIndex++;
            sheet.Cells[rowIndex, 2] = "消防管道、通风管道、风管等设备在施工时，确保设备区域梁下净高满足结构图的高度要求。";
            Range r4 = sheet.get_Range("B" + rowIndex, "L" + rowIndex);
            r4.Merge();
            r4.HorizontalAlignment = Constants.xlLeft;
        }

        #endregion

        #region 在原点处绘制CAD表格
        /// <summary>
        /// 绘制CAD中的统计表格   ***更改后
        /// </summary>
        /// <param name="tables">数据表</param>
        /// <param name="pos">插入点</param>
        public static void DrawTable(List<System.Data.DataTable> tables, Point3d pos)
        {
            var table = InitTable(pos);
            //表头部分
            table.Cells[0, 0].TextString = "车位统计表";
            table.Cells[1, 0].TextString = "机型";
            table.Cells[1, 1].TextString = "序号";
            table.Cells[1, 2].TextString = "容车规格";
            table.Cells[2, 2].TextString = "车长(mm)";
            table.Cells[2, 3].TextString = "车宽(mm)";
            table.Cells[2, 4].TextString = "车高(mm)";
            table.Cells[2, 5].TextString = "载重(t)";
            table.Cells[1, 6].TextString = "车位数(组)";
            table.Cells[1, 7].TextString = "对应区域";
            table.Cells[1, 8].TextString = "区数量";
            //合并单元格
            table.MergeCells(CellRange.Create(table, 0, 0, 0, 8));
            table.MergeCells(CellRange.Create(table, 1, 0, 2, 0));
            table.MergeCells(CellRange.Create(table, 1, 1, 2, 1));
            table.MergeCells(CellRange.Create(table, 1, 2, 1, 5));
            table.MergeCells(CellRange.Create(table, 1, 6, 2, 6));
            table.MergeCells(CellRange.Create(table, 1, 7, 2, 7));
            table.MergeCells(CellRange.Create(table, 1, 8, 2, 8));
            //表格填入
            int rowIndex = 3;
            int columnIndex = 1;
            int n = 0;
            foreach (var item in tables)
            {
                table.InsertRows(rowIndex, 1500, item.Rows.Count);
                table.Cells[rowIndex, 0].TextString = Setting._dataBag._carTypeCount.Keys.ElementAt(n);
                table.Cells[rowIndex, 0].TextHeight = 800;
                table.Cells[rowIndex, 0].Alignment = CellAlignment.MiddleCenter;
                table.MergeCells(CellRange.Create(table, rowIndex, 0, rowIndex + item.Rows.Count - 1, 0));
                for (int i = 0; i < item.Rows.Count; i++)
                {
                    columnIndex = 1;
                    for (int j = 0; j < item.Columns.Count; j++)
                    {
                        table.Cells[rowIndex, columnIndex].TextString = item.Rows[i][j].ToString();
                        table.Cells[rowIndex, columnIndex].TextHeight = 800;
                        table.Cells[rowIndex, columnIndex].Alignment = CellAlignment.MiddleCenter;
                        columnIndex++;
                    }
                    rowIndex++;
                }
                n++;
            }
            table.InsertRows(rowIndex, 1500, 4);
            table.Cells[rowIndex, 0].TextString = "机械车位数(组)总计：   " + Statistics.TotalCarCount.ToString();
            table.Cells[rowIndex, 0].TextHeight = 800;
            table.Cells[rowIndex, 0].Alignment = CellAlignment.MiddleCenter;

            table.MergeCells(CellRange.Create(table, rowIndex, 0, rowIndex, 5));
            rowIndex++;
            table.Cells[rowIndex, 0].TextString = "备注说明：";
            table.Cells[rowIndex, 0].TextHeight = 800;
            table.Cells[rowIndex, 0].Alignment = CellAlignment.MiddleLeft;
            table.MergeCells(CellRange.Create(table, rowIndex, 0, rowIndex, 8));
            rowIndex++;
            table.Cells[rowIndex, 0].TextString = "图中符号     代表电源引入点、接地点。";
            //插入电源引入点模块
            var symbolId = DatabaseOp.ExistBlock("Symbol_Power");
            if (symbolId == ObjectId.Null)
            {
                symbolId = DatabaseOp.AddBlockIntoLibrary(Setting.PowerFileDir + "Power.dwg", "Symbol_Power");
            }
            var insertPt = table.Cells[rowIndex, 0].AttachmentPoint.Add(Vector3d.XAxis.MultiplyBy(1700))
                .Subtract(Vector3d.YAxis.MultiplyBy(750));
            var symbol_Power = new BlockReference(insertPt, symbolId);
            symbol_Power.ScaleFactors = symbol_Power.ScaleFactors * 2;
            symbol_Power.Layer = LayerEnum.StaTable;
            EntityOp.AddEntity(symbol_Power);
            table.Cells[rowIndex, 0].TextHeight = 800;
            table.Cells[rowIndex, 0].Alignment = CellAlignment.MiddleLeft;
            table.MergeCells(CellRange.Create(table, rowIndex, 0, rowIndex, 8));
            rowIndex++;
            table.Cells[rowIndex, 0].TextString = "设备所使用的电源为三相五线制380V、50HZ，设备电源及接地点请甲方自行迁至图示所示位置。";
            table.Cells[rowIndex, 0].TextHeight = 800;
            table.Cells[rowIndex, 0].Alignment = CellAlignment.MiddleLeft;
            table.MergeCells(CellRange.Create(table, rowIndex, 0, rowIndex, 8));
            if (LayerOp.ExistLayerLike("ParkArea"))
            {
                rowIndex++;
                table.InsertRows(rowIndex, 1500, 1);
                table.Cells[rowIndex, 0].TextString = "消防管道、通风管道、风管等设备在施工时，确保设备区域梁下净高满足结构图的高度要求。";
                table.Cells[rowIndex, 0].TextHeight = 800;
                table.Cells[rowIndex, 0].Alignment = CellAlignment.MiddleLeft;
                table.MergeCells(CellRange.Create(table, rowIndex, 0, rowIndex, 8));
            }
            EntityOp.AddEntity(table);
        }

        /// <summary>
        /// 表格的初始化
        /// </summary>
        /// <param name="pos">表格插入点</param>
        /// <param name="rowNums">行数</param>
        /// <returns></returns>
        public static Table InitTable(Point3d pos)
        {
            Table table = new Table();
            table.SetSize(3, 9);
            //设置行高和列宽
            table.SetRowHeight(1800);
            table.SetColumnWidth(5000);
            table.Columns[7].Width = 15000;
            table.Position = pos;
            LayerOp.AddLayer_safe(LayerEnum.StaTable, 0, 255, 255);
            table.Layer = LayerEnum.StaTable;
            table.SetTextHeight(800, 1);
            table.SetTextHeight(800, 2);
            table.SetTextHeight(800, 4);
            table.SetAlignment(CellAlignment.MiddleCenter, 1);
            table.SetAlignment(CellAlignment.MiddleCenter, 2);
            table.SetAlignment(CellAlignment.MiddleCenter, 4);
            return table;
        }

        #endregion
    }
}
