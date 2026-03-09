using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace XzPsh
{
    public partial class VerifyDomain : Form
    {
        public VerifyDomain(string url)
        {
            InitializeComponent();
            IsPass = false;          //初始化默认为不通过
            _url = url;
        }

        /// <summary>
        /// 字段：域名
        /// </summary>
        private string _domain;

        /// <summary>
        /// 字段：用户名
        /// </summary>
        private string _userName;

        /// <summary>
        /// 字段：密码
        /// </summary>
        private string _password;

        /// <summary>
        /// 字段：上传地址
        /// </summary>
        private string _url;

        /// <summary>
        /// 认证是否通过
        /// </summary>
        public bool IsPass { get; set; }


        private void btn_log_Click(object sender, EventArgs e)
        {
            _userName = tb2.Text;
            _password = tb3.Text;

            var task = Task.Run(async () =>
                 {
                     await VerifyFunc(_url);
                 }
            );
            task.Wait();
            this.Close();

        }



        public async Task VerifyFunc(string url)
        {
            var username = _userName;
            var password = _password;
            string json = $"{{\"loginkey\": \"{password}\",\"wnetgetuser\": \"{username}\" }}";
            using HttpClient client = new HttpClient();
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                //请求时间为2秒，超时即连接失败
                client.Timeout = TimeSpan.FromSeconds(3);
                HttpResponseMessage response = await client.PostAsync(_url, content);

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    var verifyData = JsonConvert.DeserializeObject<VerifyData>(responseContent);
                    if (verifyData.Code == 1)
                    {
                        IsPass = true;
                        PlugInApplication.Username = _userName;
                        MessageBox.Show("登录成功！");
                    }
                    else
                    {
                        MessageBox.Show($"登录失败！\n\n服务器响应状态为： {verifyData.Code} \n" +
                                        $"内部员工： {verifyData.Status.Validemploee} \n" +
                                        $"AD状态： {verifyData.Status.ADstatus} \n" +
                                        $"sip内该用户账号数量： {verifyData.Status.Sipexistuser} \n" +
                                        $"validandpwdok: {verifyData.Status.Validandpwdok } \n" +
                                        $"sipauthok: {verifyData.Status.Sipauthok} \n" +
                                        $"nouploadafter: {verifyData.Status.Nouploadafter} \n" +
                                        $"nouploadbefore: {verifyData.Status.Nouploadbefore} \n");
                    }

                }
            }
            catch (Exception e)
            {
                MessageBox.Show("请求超时！请确认网络是否连接");
                throw;
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("确认退出？", "Confirm Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                this.Close();
            }

        }
    }





    class VerifyData
    {

        public int? Code { get; set; }
        public Sysoperator Sysoperator { get; set; }
        public string Message { get; set; }
        public ResponseStatus Status { get; set; }

    }

    class Sysoperator
    {
        public string Operatorid { get; set; }
        public string Operatorname { get; set; }
        public string EmailLcd { get; set; }
        public string Wnetgetuser { get; set; }
        public string YgCode { get; set; }
        public string CustomerA3 { get; set; }
        public string LogidA3 { get; set; }
        public string Loginkey { get; set; }
        public string Departid { get; set; }

        public int Islocked { get; set; }
        public int AuthgroupId { get; set; }
        public int IsResignShx { get; set; }


    }


    class ResponseStatus
    {
        public int Validemploee { get; set; }
        public int ADstatus { get; set; }
        public int Sipexistuser { get; set; }
        public int Validandpwdok { get; set; }
        public int Sipauthok { get; set; }
        public int Nouploadafter { get; set; }
        public int Nouploadbefore { get; set; }

    }





}
