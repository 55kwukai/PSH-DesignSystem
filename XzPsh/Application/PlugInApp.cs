using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.EditorInput;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Net.Http;
using System.Windows.Forms;
using ZwSoft.ZwCAD.DatabaseServices;
using Application = ZwSoft.ZwCAD.ApplicationServices.Application;
using Exception = ZwSoft.ZwCAD.Runtime.Exception;
using System.Data;

[assembly: ExtensionApplication(typeof(XzPsh.PlugInApplication))]   // must

namespace XzPsh
{

    class PlugInApplication : IExtensionApplication
    {
        public string CurrentDllPath
        {
            get;
            set;
        }
        public DocumentCollection DocM => Application.DocumentManager;

        public Document Doc => DocM.MdiActiveDocument;

        /// <summary>
        /// 判断**原始图纸**是否重复上传
        /// </summary>
        public static bool IsRepeatUpload { get; set; } = false;

        /// <summary>
        /// 判断文件上传是否成功
        /// </summary>
        public static bool IsUpload { get; set; } = false;

        /// <summary>
        /// 用户点击按钮次数   **仅针对单张图纸**
        /// </summary>
        public static int PressBtnTimes { get; set; } = 1;

        /// <summary>
        /// 通过权限验证后，此值为true
        /// </summary>
        public static bool AttainPermission { get; set; } = false;

        /// <summary>
        /// 登录成功的用户名
        /// </summary>
        public static string Username { get; set; }


        public void Initialize()
        {
            //用户每次保存->上传一个版本到服务器
            this.Doc.CommandEnded += Doc_CommandEnded;
            try
            {
                //加载右键菜单：菜单中存储所有窗口
                var menu = FormMenu.GetSingle();
                //默认加载所有室外机型
                LoadOutDoorEquip();
                //添加“黑体”样式
                if (Setting.BlackFont == ObjectId.Null)
                {
                    Setting.BlackFont = EntityOp.AddTextStyle("黑体", "黑体");
                }
                //设定图层“0”为当前图层
                LayerOp.SetAsCLayer("0");
                Setting._dataBag = new DataBag();

                //当前加载的dll所在路径
                CurrentDllPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                //创建新文档->
                this.DocM.DocumentCreated += (object o, DocumentCollectionEventArgs e) =>
                {

                    //定义name为文件名+时间点（x点x分x秒） 
                    var name = this.Doc.Name + DateTime.Now.ToLongTimeString();
                    //如果字典里不包含这个键
                    if (!Setting.dataDic.ContainsKey(name))
                    {
                        Setting.dataDic.Add(name, new DataBag());
                    }
                    Setting._dataBag = Setting.dataDic[name];

                    //设定图层“0”为当前图层
                    LayerOp.SetAsCLayer("0");

                    //刷新按钮点击次数
                    PressBtnTimes = 1;
                };


            }
            catch (System.Exception ex)
            {
                Editor ed = CadEnv.GetEditor();
                ed.WriteMessage(ex.Message);
            }

        }

        public void Terminate()
        {
            //throw new NotImplementedException();

            //ZwSoft.ZwCAD.ApplicationServices.Application.AddDefaultContextMenuExtension

            //UnloadCuiFil
        }


        /// <summary>
        /// 加载室内机型的CarList表 到 m_equipParams
        /// </summary>
        public static void LoadIndoorEquip()
        {
            var dt = new System.Data.DataTable();
            CsvStreamReader csr = new CsvStreamReader();
            //遍历每个csv文件路径集合
            foreach (var csvDir in Setting._dataBag.CsvFileDirs)
            {
                //获取当前机型对应的数据表
                dt.Merge(csr.OpenCSV(csvDir + "CarList.csv"));
            }

            Table2Eps(dt, Setting._dataBag.m_equipParams);
        }

        /// <summary>
        /// 加载室外PSH机型的CarList表 到 OutdoorEps
        /// </summary>
        public static void LoadOutDoorEquip()
        {
            if (Setting.OutdoorEps.Count != 0)
            {
                return;
            }
            var csr = new CsvStreamReader();
            var dt = csr.OpenCSV(Setting.OutdoorCsvDir + "CarList.csv");

            Table2Eps(dt, Setting.OutdoorEps);
        }

        /// <summary>
        /// 将数据表中数据添加到设备参数集合中
        /// </summary>
        /// <param name="dt">读取csv得到的数据表</param>
        /// <param name="eps">存储设备参数的集合</param>
        public static void Table2Eps(System.Data.DataTable dt, List<EquipParam> eps)
        {
            //遍历dt 生成EquipParam
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string s0 = dt.Rows[i][0].ToString();
                string s1 = dt.Rows[i][1].ToString();
                string s2 = dt.Rows[i][2].ToString();
                string s3 = dt.Rows[i][3].ToString();
                string s4 = dt.Rows[i][4].ToString();
                string s5 = dt.Rows[i][5].ToString();
                string s6 = dt.Rows[i][6].ToString();
                string s7 = dt.Rows[i][7].ToString();
                string s8 = dt.Rows[i][8].ToString();
                string s9 = dt.Rows[i][9].ToString();
                double d1, d2, d3, d4, d6, d7;
                double.TryParse(s1, out d1);
                double.TryParse(s2, out d2);
                double.TryParse(s3, out d3);
                double.TryParse(s4, out d4);
                double.TryParse(s6, out d6);
                double.TryParse(s7, out d7);
                //定义室内外
                bool isIndoor;
                isIndoor = s9 == "0";
                EquipParam ep = new EquipParam()
                {
                    m_width = d1,
                    m_deep = d2,
                    m_columnCount = (int)d3,
                    m_tierCount = (int)d4,
                    m_name = s0,
                    m_number = s5,
                    m_carLength = d6,
                    m_carWidth = d7,
                    m_type = s8,
                    m_isIndoor = isIndoor
                };
                eps.Add(ep);
            }
        }

        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task UploadFile(string filePath, string url, bool isOrigin, string username)
        {
            var fileName = Path.GetFileName(filePath);
            string clientName = null;
            if (isOrigin)
            {
                clientName = fileName;
            }
            else
            {
                clientName = Guid.NewGuid().ToString() + ".dwg";
            }
            using var httpClient = new HttpClient();
            using var form = new MultipartFormDataContent();

            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var streamContent = new StreamContent(fileStream);

            using var memoryStream = new MemoryStream();
            await streamContent.CopyToAsync(memoryStream);
            form.Add(new ByteArrayContent(memoryStream.ToArray()), "file", fileName);
            //生成UUID+文件后缀:请自行生成
            form.Add(new StringContent(clientName), "clinetneedname");
            //路径
            form.Add(new StringContent("AutoPlanPark/" + fileName), "clientneedpath");
            //保存真正的文件名到remark，方便查询
            form.Add(new StringContent(filePath), "remark");
            form.Add(new StringContent(username), "wnetgetuser");

            try
            {
                httpClient.Timeout = TimeSpan.FromSeconds(2);
                var response = await httpClient.PostAsync(url, form);
                string responseContent = await response.Content.ReadAsStringAsync();
                var uploadData = JsonConvert.DeserializeObject<UploadData>(responseContent.ToString());

                if (response.IsSuccessStatusCode)
                {
                    if (uploadData.Code == 1)
                    {
                        if (isOrigin)
                        {
                            IsUpload = true;
                        }
                        else
                        {
                            MessageBox.Show("保存文件上传成功！");
                        }
                    }

                    if (uploadData.Code == 0)
                    {
                        if (isOrigin)
                        {
                            IsUpload = false;
                        }
                        else
                        {
                            MessageBox.Show("保存文件上传失败！");
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                IsUpload = false;
                MessageBox.Show("请求超时！请确认网络是否连接");
                throw;
            }

        }


        /// <summary>
        /// 检查文件是否存在
        /// </summary>
        /// <param name="clientPath">服务器保存路径</param>
        /// <param name="clientName">服务器名字</param>
        /// <param name="baseUrl">Check链接</param>
        /// <returns></returns>
        public static async Task CheckFile(string clientPath, string clientName, string baseUrl)
        {
            using var httpClient = new HttpClient();
            string data = $"name={clientName}&clientneedpath={clientPath}";
            string url = $"{baseUrl}?{data}";

            try
            {
                httpClient.Timeout = TimeSpan.FromSeconds(2);
                var response = await httpClient.GetAsync(url);
                string responseContent = await response.Content.ReadAsStringAsync();
                var getData = JsonConvert.DeserializeObject<GetData>(responseContent.ToString());

                if (response.IsSuccessStatusCode)
                {
                    if (getData.Code == 1)
                    {
                        IsRepeatUpload = true;
                    }

                    if (getData.Code == 0)
                    {
                        IsRepeatUpload = false;
                    }
                }

            }
            catch (System.Exception e)
            {
                IsRepeatUpload = false;
                MessageBox.Show(e.Message);
                throw;
            }




        }

        /// <summary>
        /// 验证使用权限
        /// </summary>
        public static bool VerifyPermission()
        {
            if (PlugInApplication.PressBtnTimes > 1) return true;

            //检查用户使用权限

            if (!PlugInApplication.AttainPermission)
            {
                VerifyDomain vdForm = new VerifyDomain(Setting.VerifyUrl);
                vdForm.ShowDialog();
                PlugInApplication.AttainPermission = vdForm.IsPass;
            }

            if (PlugInApplication.AttainPermission)
            {
                //图纸上传

                var doc = CadEnv.GetDoc();
                var fileName = Path.GetFileName(doc.Name);
                var clientPath = $"AutoPlanPark/{fileName}";
                var checkT = PlugInApplication.CheckFile(clientPath, fileName, Setting.CheckUrl);
                if (!PlugInApplication.IsRepeatUpload)
                {
                    var uploadT = PlugInApplication.UploadFile(doc.Name, Setting.UploadUrl, true, Username);
                }
            }

            if (PlugInApplication.AttainPermission && (PlugInApplication.IsRepeatUpload || PlugInApplication.IsUpload))
            {
                //获得许可+重复上传/上传成功    
                PlugInApplication.PressBtnTimes += 1;
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 更新XzPsh的配置文件      保持与服务器同步
        /// </summary>
        /// <returns></returns>
        public static async Task UpdateConfig()
        {
            List<string> folderNames = new List<string>()
            {
                "PJS2","PSH2","PSH2-D1","PSH3","PSH3-D1","PSH4-D2","PSH5"
            };      //文件夹名字
            var csr = new CsvStreamReader();

            for (int i = 0; i < folderNames.Count; i++)
            {
                var clientPath = $"XzPsh/EquipCollection/{folderNames[i]}";
                var filePath = $"{Setting.dllPath}\\XzPsh\\EquipCollection\\{folderNames[i]}";
                var newFilePath = filePath + "\\CarList_counterpart.csv";
                var oldFilePath = filePath + "\\CarList.csv";
                await DownloadFileFromServer("CarList.csv", clientPath, newFilePath);
                var localDt = csr.OpenCSV(oldFilePath);
                var serverDt = csr.OpenCSV(newFilePath);

                await CheckDiffData(localDt, serverDt, clientPath, filePath, false);

            }


            //室外
            var outdoorClientPath = $"XzPsh/OutdoorModule";
            var oldOutdoorFilePath = $"{Setting.dllPath}\\XzPsh\\OutdoorModule\\CarList.csv";
            var newOutdoorFilePath = $"{Setting.dllPath}\\XzPsh\\OutdoorModule\\CarList_counterpart.csv";
            await DownloadFileFromServer("CarList.csv", outdoorClientPath, newOutdoorFilePath);
            var outdoorLocalDt = csr.OpenCSV(oldOutdoorFilePath);
            var outdoorServerDt = csr.OpenCSV(newOutdoorFilePath);

            await CheckDiffData(outdoorLocalDt, outdoorServerDt, outdoorClientPath, Path.GetDirectoryName(oldOutdoorFilePath), true);
        }


        /// <summary>
        /// 从服务器下载指定路径的指定文件
        /// </summary>
        /// <param name="clientName">指定文件名</param>
        /// <param name="clientPath">指定服务器路径</param>
        /// <param name="localFilePath">指定本地下载地址</param>
        /// <returns></returns>
        public static async Task DownloadFileFromServer(string clientName, string clientPath, string localFilePath)
        {
            var baseUrl = Setting.DownloadUrl;
            clientPath = clientPath.Replace("/", "%2F");
            string data = $"name={clientName}&clientneedpath={clientPath}";
            string url = $"{baseUrl}?{data}";
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(2);
                    HttpResponseMessage response = await httpClient.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        using (Stream stream = await response.Content.ReadAsStreamAsync())
                        {
                            // 将文件流保存为本地文件
                            using (FileStream fs = new FileStream(localFilePath, FileMode.Create))
                            {
                                await stream.CopyToAsync(fs);
                                fs.Close();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("下载失败！错误代码是：" + response.StatusCode.ToString());
                    }
                }
                catch (System.Exception e)
                {
                    MessageBox.Show(e.Message);
                    throw;
                }
            }

        }


        public static async Task CheckDiffData(System.Data.DataTable dt1, System.Data.DataTable dt2, string clientPath, string filePath, bool isOutdoor)
        {
            var serialNumbers = new List<string>();
            foreach (DataRow row in dt1.Rows)
            {
                serialNumbers.Add(row[0].ToString());
            }
            foreach (DataRow row in dt2.Rows)
            {
                var isExist = serialNumbers.Remove(row[0].ToString());
                if (!isExist)
                {
                    //将本地不存在的文件，下载到本地
                    var name = $"{row[0]}.dwg";
                    if (isOutdoor)
                    {
                        await DownloadFileFromServer(name, $"{clientPath}/{row[8]}/Column{row[3]}", $"{filePath}\\{row[8]}\\Column{row[3]}\\{name}");
                    }
                    else
                    {
                        await DownloadFileFromServer(name, clientPath, $"{filePath}\\{name}");
                    }

                }
            }

            //删掉本地多余文件
            foreach (var item in serialNumbers)
            {
                if (isOutdoor)
                {
                    File.Delete($"{filePath}\\PSH{item[1]}\\Column{item[3]}\\{item}.dwg");
                }
                else
                {
                    File.Delete($"{filePath}\\{item}.dwg");
                }
            }
        }



        #region 加载CUI菜单栏文件

        private void LoadCuiFile()
        {

            Application.SetSystemVariable("CMDECHO", 0);

            Application.SetSystemVariable("FILEDIA", 0);

            var cuiFile = @"C:\Users\55kwu\Desktop\APP+.CUIX";
            if (File.Exists(cuiFile))
            {
                this.Doc.SendStringToExecute("_.cuiload " + cuiFile + " ", false, false, false);
            }

            this.Doc.SendStringToExecute("_.filedia " + "1 ", false, false, false);
            this.Doc.SendStringToExecute("_.cmdecho " + "1 ", false, false, false);
        }

        /// <summary>
        /// 卸载自定义菜单栏
        /// </summary>
        public static void UnloadCuiFile()
        {

            Application.SetSystemVariable("CMDECHO", 0);

            Application.SetSystemVariable("FILEDIA", 0);

            Application.DocumentManager.MdiActiveDocument.SendStringToExecute("_.cuiunload " + "APP+" + " ", false, false, false);

            Application.DocumentManager.MdiActiveDocument.SendStringToExecute("_.filedia " + "1 ", false, false, false);

            Application.DocumentManager.MdiActiveDocument.SendStringToExecute("_.cmdecho " + "1 ", false, false, false);

        }

        #endregion


        private void Doc_CommandEnded(object sender, CommandEventArgs e)
        {
            //响应用户执行“保存”操作
            if (e.GlobalCommandName.Equals("qsave", StringComparison.OrdinalIgnoreCase))
            {
                if (PressBtnTimes > 1)
                {
                    var task = PlugInApplication.UploadFile(this.Doc.Name, Setting.UploadUrl, false, Username);
                }
            }
        }


        #region 服务器备用函数
        /// <summary>
        /// 用于上传配置文件
        /// </summary>
        /// <param name="folderPath">本地文件夹路径</param>
        /// <param name="initialClientPath">初始服务器路径</param>
        /// <returns></returns>
        public static async Task UploadXzPsh(string folderPath, string initialClientPath)
        {
            string serverUrl = Setting.UploadUrl;
            if (Directory.Exists(folderPath))
            {
                string[] files = Directory.GetFiles(folderPath);
                string[] subDirs = Directory.GetDirectories(folderPath);
                string clientPath = string.Empty;
                if (initialClientPath != string.Empty)
                {
                    clientPath = initialClientPath + "/" + Path.GetFileNameWithoutExtension(folderPath);
                }
                else
                {
                    clientPath = Path.GetFileNameWithoutExtension(folderPath);
                }
                using (HttpClient httpClient = new HttpClient())
                {
                    foreach (string file in files)
                    {
                        using (var form = new MultipartFormDataContent())
                        {
                            using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                            {
                                var fileName = Path.GetFileName(file);
                                form.Add(new StreamContent(fs), "file", fileName);
                                form.Add(new StringContent(fileName), "clinetneedname");
                                //路径
                                form.Add(new StringContent(clientPath), "clientneedpath");
                                HttpResponseMessage response = await httpClient.PostAsync(serverUrl, form);
                                string responseContent = await response.Content.ReadAsStringAsync();
                                var uploadData = JsonConvert.DeserializeObject<UploadData>(responseContent.ToString());
                                if (response.IsSuccessStatusCode)
                                {
                                    //if (uploadData.Code==1)
                                    //{
                                    //    MessageBox.Show($"can upload {file}");
                                    //}
                                    //if (uploadData.Code==0)
                                    //{
                                    //    MessageBox.Show($"duplicate upload {file}");
                                    //}
                                }
                                else
                                {
                                    MessageBox.Show($"Failed to upload {file}");
                                }
                            }
                        }
                    }

                    foreach (string subDir in subDirs)
                    {
                        await UploadXzPsh(subDir, clientPath);
                    }
                }
            }
            else
            {
                Console.WriteLine("The folder path is not valid.");
            }
        }

        /// <summary>
        /// 用于查询已上传到服务器中的数据
        /// </summary>
        /// <param name="clientPath">指定服务器路径</param>
        /// <returns></returns>
        public static async Task QueryRecord(string clientPath)
        {
            var baseUrl = Setting.DomainName + "/common/page";
            string data = $"isoss=1&page=1&pageSize=10&serverPath={clientPath}";
            string url = $"{baseUrl}?{data}";

            using (HttpClient httpClient = new HttpClient())
            {
                var response = await httpClient.GetStringAsync(url);
                var queryData = JsonConvert.DeserializeObject<QueryData>(response);
                MessageBox.Show(queryData.data.total.ToString());
            }
        }
        #endregion

        class UploadData
        {
            public int Code { get; set; }

            public string? Msg { get; set; }

            public string? Data { get; set; }

            //public Array Map { get; set; }
        }


        class GetData
        {
            public int Code { get; set; }

            public string? Msg { get; set; }

            public Dictionary<string, string> Data { get; set; }

            //public Array Map { get; set; }


        }




        public class Record
        {
            public string id { get; set; }
            public string clientPath { get; set; }
            public string clientFileName { get; set; }
            public string serverPath { get; set; }
            public string serverFileName { get; set; }
            public string fileSize { get; set; }
            public int downloadTimes { get; set; }
            public object is_oss { get; set; }
            public string createTime { get; set; }
            public string updateTime { get; set; }
            public string createUser { get; set; }
            public string updateUser { get; set; }
            public int isDeleted { get; set; }
            public string remark { get; set; }
            public object wnetgetuser { get; set; }
        }

        public class Data
        {
            public List<Record> records { get; set; }
            public int total { get; set; }
            public int size { get; set; }
            public int current { get; set; }
            public List<object> orders { get; set; }
            public bool optimizeCountSql { get; set; }
            public bool hitCount { get; set; }
            public object countId { get; set; }
            public object maxLimit { get; set; }
            public bool searchCount { get; set; }
            public int pages { get; set; }
        }

        public class QueryData
        {
            public int code { get; set; }
            public object msg { get; set; }
            public Data data { get; set; }
            public Dictionary<string, object> map { get; set; }
        }

    }
}
