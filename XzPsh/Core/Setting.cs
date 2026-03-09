using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.DatabaseServices;

namespace XzPsh
{


    /// <summary>
    /// 此类里所有成员只有一个 均为：静态成员
    /// </summary>
    class Setting
    {
        /// <summary>
        /// 当前dll的路径
        /// </summary>
        public static string dllPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);


        //室内模块图的地址
        public static string DwgFileDir = dllPath + "\\XzPsh\\EquipCollection\\";
        //电源引入点地址
        public static string PowerFileDir = dllPath+"\\XzPsh\\";
        //室外模块图地址
        public static string OutdoorCsvDir = dllPath + "\\XzPsh\\OutdoorModule\\";


        //定义字典存储图纸名和对应的数据包
        public static Dictionary<string, DataBag> dataDic = new Dictionary<string, DataBag>();
        //对应数据包
        public static DataBag _dataBag;
        //对应右键菜单   
        public static FormMenu ContextMenu=null;

        /// <summary>
        /// 文字样式:黑体   ***串联文字默认字体***
        /// </summary>
        public static ObjectId BlackFont = ObjectId.Null;

        /// <summary>
        /// 室外机型设备参数集合 
        /// </summary>
        public static List<EquipParam> OutdoorEps = new List<EquipParam>();


        /// <summary>
        /// 用户验证的url
        /// </summary>
        public static string VerifyUrl = "http://filetrans.xizizjj.xiziipark.com/sysoperator/login";

        /// <summary>
        /// 图纸上传的url
        /// </summary>
        public static string UploadUrl = "http://filetrans.xizizjj.xiziipark.com/oss/upload";

        /// <summary>
        /// 服务器核对是否存在当前图纸的url
        /// </summary>
        public static string CheckUrl = "http://filetrans.xizizjj.xiziipark.com/oss/checkfile";

        /// <summary>
        /// 服务器域名
        /// </summary>
        public static string DomainName = "http://filetrans.xizizjj.xiziipark.com";


        /// <summary>
        /// 服务器下载的Url
        /// </summary>
        public static string DownloadUrl = "http://filetrans.xizizjj.xiziipark.com/oss/download";


    }
}
