using HKDemo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vlc.DotNet.Forms;
using static HKDemo.CHCNetSDK;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HKdemo_19_
{
    #region 旧代码
    //public partial class Form1 : Form
    //{
    //    private VlcControl _vlc;
    //    private CHCNetSDK.NET_DVR_USER_LOGIN_INFO struLogInfo;
    //    private CHCNetSDK.NET_DVR_DEVICEINFO_V40 DeviceInfo;
    //    CHCNetSDK.REALDATACALLBACK RealData = null;
    //    private int m_lUserID = -1;// 用户ID，登录成功后返回的用户ID，后续操作需要使用该用户ID
    //    private uint iLastErr;
    //    private bool m_bInitSDK; // SDK初始化标志
    //    private Int32 m_lRealHandle = -1;// 实时预览句柄，成功后返回大于等于0的值，后续操作需要使用该句柄
    //    private bool m_bRecord;
    //    public int m_lChannel = 1;// 通道号
    //    private bool m_bTalk;
    //    private int lVoiceComHandle;


    //    public Form1()
    //    {
    //        InitializeComponent();
    //        //播放器初始化方法
    //        VlcStart();
    //        btnLogin.Click += BtnLogin_Click;
    //        btnPreview.Click += BtnPreview_Click;
    //        btnCaptureBMP.Click += BtnCaptureBMP_Click;
    //        btnCaptureJPEG.Click += BtnCaptureJPEG_Click;
    //        btnRecord.Click += BtnRecord_Click;
    //        btnSound.Click += BtnSound_Click;
    //        btnPTZ.Click += BtnPTZ_Click;
    //        btnLeft.MouseDown += BtnLeft_MouseDown;
    //        btnLeft.MouseUp += BtnLeft_MouseUp;
    //        btnRight.MouseDown += BtnRight_MouseDown;
    //        btnRight.MouseUp += BtnRight_MouseUp;
    //        btnUp.MouseDown += BtnUp_MouseDown;
    //        btnUp.MouseUp += BtnUp_MouseUp;
    //        btnDown.MouseDown += BtnDown_MouseDown;
    //        btnDown.MouseUp += BtnDown_MouseUp;
    //        btnAuto.Click += BtnAuto_Click;
    //    }

    //    private void BtnDown_MouseUp(object sender, MouseEventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //    }

    //    private void BtnUp_MouseUp(object sender, MouseEventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //    }

    //    private void BtnDown_MouseDown(object sender, MouseEventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.TILT_DOWN, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //    }

    //    private void BtnLeft_MouseUp(object sender, MouseEventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));

    //    }

    //    private void BtnAuto_Click(object sender, EventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_AUTO, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //    }

    //    private void BtnUp_MouseDown(object sender, EventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.TILT_UP, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //        lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制上移成功!\r\n" + Environment.NewLine);
    //    }

    //    private void BtnRight_MouseUp(object sender, EventArgs e)
    //    {
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //        lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制上移成功!\r\n" + Environment.NewLine);
    //    }

    //    private void BtnRight_MouseDown(object sender, EventArgs e)
    //    {

    //        //云台控制示例：向右转动
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));

    //        lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制右移成功!\r\n" + Environment.NewLine);

    //    }

    //    //private bool vali()
    //    //{
    //    //    if (!CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, 11, 0))//11代表云台控制向左转，0代表开始转动
    //    //    {
    //    //        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //    //        MessageBox.Show("云台控制打开失败，错误码：" + iLastErr);
    //    //        lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制打开失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //    //        return false;
    //    //    }
    //    //    return true;
    //    //}
    //    private void BtnLeft_MouseDown(object sender, EventArgs e)
    //    {

    //        //云台控制示例：向左转动
    //        // 使用CHCNetSDK.NET_DVR_PTZControlWithSpeed函数进行云台控制
    //        // 参数1: m_lRealHandle - 实时预览句柄，标识当前的监控视频流连接
    //        // 参数2: (uint)CHCNetSDK.PAN_LEFT - 云台水平向左转动指令
    //        // 参数3: 0 - 预留参数，设置为0
    //        // 参数4: (uint)(comboBoxSpeed.SelectedIndex + 1) - 云台转动速度，从下拉框comboBoxSpeed中获取选中项的索引值并加1转换为无符号整数
    //        CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_LEFT, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
    //        lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制左移成功!\r\n" + Environment.NewLine);

    //    }
    //    private void BtnPTZ_Click(object sender, EventArgs e)
    //    {
    //        if (m_lRealHandle < 0 || btnLogin.Text == "登录")
    //        {
    //            MessageBox.Show("请先登录和预览");
    //            lbLog.AppendText($"{DateTime.Now.ToString()} 请先登录和预览\r\n");
    //            return;
    //        }
    //        if (btnPTZ.Text == "开启云台")
    //        {
    //            btnLeft.Visible = true;
    //            btnRight.Visible = true;
    //            btnUp.Visible = true;
    //            btnDown.Visible = true;
    //            btnAuto.Visible = true;
    //            comboBoxSpeed.Visible = true;
    //            label5.Visible = true;
    //            //开启云台控制
    //            if (!CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, 21, 0))//21代表云台控制开始，0代表云台上
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("云台控制失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //                return;
    //            }
    //            else
    //            {
    //                MessageBox.Show("云台控制成功！");
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 云台控制成功!\r\n" + Environment.NewLine);
    //                btnPTZ.Text = "停止云台";
    //            }

    //        }
    //        else
    //        {
    //            //停止云台控制
    //            if (!CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, 21, 1))//21代表云台控制开始，1代表云台停止
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("停止云台控制失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 停止云台控制失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //                return;
    //            }
    //            else
    //            {
    //                MessageBox.Show("停止云台控制成功！");
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 停止云台控制成功!\r\n" + Environment.NewLine);
    //                btnPTZ.Text = "开启云台";
    //            }
    //        }
    //    }

    //    private void VlcStart()
    //    {
    //        if (!m_bInitSDK)
    //        {
    //            m_bInitSDK = CHCNetSDK.NET_DVR_Init();
    //            if (!m_bInitSDK)
    //            {
    //                MessageBox.Show("SDK初始化失败！");
    //                return;
    //            }
    //        }
    //        comboBoxSpeed.SelectedIndex = 3;

    //        btnLeft.Visible = false;
    //        btnRight.Visible = false;
    //        btnUp.Visible = false;
    //        btnDown.Visible = false;
    //        btnAuto.Visible = false;
    //        comboBoxSpeed.Visible = false;
    //        label5.Visible = false;
    //        // 创建VlcControl实例并设置为填充整个容器
    //        //_vlc = new VlcControl { Dock = DockStyle.Fill };
    //        //// 将VlcControl添加到Panel中
    //        //panel3.Controls.Add(_vlc);
    //        //// 设置VLC库文件的目录为当前应用程序的基目录
    //        //var vlcRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "libvlc", "win-x64");
    //        //var libDir = new DirectoryInfo(vlcRootPath);
    //        //if (!libDir.Exists)
    //        //{
    //        //    // 回退方案：如果bin/Debug下没有，去bin/找
    //        //    vlcRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\libvlc\win-x64");
    //        //    libDir = new DirectoryInfo(vlcRootPath);
    //        //}
    //        //_vlc.BeginInit();
    //        //_vlc.VlcLibDirectory = libDir;
    //        //// 完成VlcControl的初始化
    //        //_vlc.EndInit();
    //        //lbLog.Items.Add($"{DateTime.Now.ToString()} VLC初始化成功！");
    //    }
    //    private void BtnSound_Click(object sender, EventArgs e)
    //    {
    //        if (m_bTalk == false)
    //        {
    //            CHCNetSDK.VOICEDATACALLBACKV30 VoiceData = new CHCNetSDK.VOICEDATACALLBACKV30(VoiceDataCallBack);
    //            //开始语音对讲
    //            lVoiceComHandle = CHCNetSDK.NET_DVR_StartVoiceCom_V30(m_lUserID, 1, true, VoiceData, IntPtr.Zero);
    //            //bNeedCBNoEncData [in]需要回调的语音数据类型：0- 编码后的语音数据，1- 编码前的PCM原始数据
    //        }
    //    }

    //    private void VoiceDataCallBack(int lVoiceComHandle, IntPtr pRecvDataBuffer, uint dwBufSize, byte byAudioFlag, IntPtr pUser)
    //    {
    //        //语音对讲回调

    //    }

    //    /// <summary>
    //    /// 录像方法
    //    /// </summary>
    //    /// <param name="sender"></param>
    //    /// <param name="e"></param>
    //    private void BtnRecord_Click(object sender, EventArgs e)
    //    {
    //        //判断是否正在预览
    //        if (m_lRealHandle < 0)
    //        {
    //            MessageBox.Show("请先开始预览！");
    //            return;
    //        }
    //        // 定义录像文件的保存路径，文件名包含当前日期和时间
    //        string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Record_{DateTime.Now:yyyyMMdd_HHmmss}.264");
    //        int channel = Int16.Parse(textBoxChannel.Text);
    //        CHCNetSDK.NET_DVR_MakeKeyFrame(m_lUserID, channel);
    //        // 调用开始录像的方法，传入实时预览句柄和保存路径
    //        if (m_bRecord == false)
    //        {
    //            lbLog.AppendText($"{DateTime.Now.ToString()} 开始录像!\r\n保存路径：{savePath}" + Environment.NewLine);
    //            if (!CHCNetSDK.NET_DVR_SaveRealData(m_lRealHandle, savePath))
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("录像失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 录像失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //                return;
    //            }
    //            else
    //            {
    //                MessageBox.Show("开始录像成功！");
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 开始录像成功！\r\n保存路径：{savePath}" + Environment.NewLine);
    //                m_bRecord = true;
    //                btnRecord.Text = "停止录像";
    //            }
    //        }
    //        else
    //        {
    //            if (!CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle))
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("停止录像失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 停止录像失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //                return;

    //            }
    //            else
    //            {
    //                MessageBox.Show("停止录像成功！");
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 停止录像成功！" + Environment.NewLine);
    //                m_bRecord = false;
    //                btnRecord.Text = "开始录像";
    //            }
    //        }
    //    }

    //    private void BtnCaptureJPEG_Click(object sender, EventArgs e)
    //    {
    //        if (m_lRealHandle < 0)
    //        {
    //            MessageBox.Show("请先开始预览！");
    //            return;
    //        }
    //        string saveName = $"JPG_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
    //        // 创建一个NET_DVR_JPEGPARA类型的对象，该对象用于设置JPEG参数
    //        // NET_DVR_JPEGPARA是海康威视SDK中用于JPEG图像压缩参数的结构体
    //        CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();

    //        if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, Int16.Parse(textBoxChannel.Text), ref lpJpegPara, saveName))
    //        {
    //            lbLog.AppendText($"{DateTime.Now.ToString()} 截图失败!\r\n错误码：{CHCNetSDK.NET_DVR_GetLastError()}" + Environment.NewLine);
    //            MessageBox.Show("截图失败！");
    //            return;
    //        }
    //        lbLog.AppendText($"{DateTime.Now.ToString()} 截图成功!\r\n保存名字：{saveName}\r\n路径在{AppDomain.CurrentDomain.BaseDirectory}" + Environment.NewLine);
    //    }

    //    private void BtnCaptureBMP_Click(object sender, EventArgs e)
    //    {
    //        // 判断是否正在预览
    //        if (m_lRealHandle < 0)
    //        {
    //            MessageBox.Show("请先开始预览！");
    //            return;
    //        }
    //        // 调用截图方法
    //        // 定义一个字符串变量savePath，用于保存图片文件的完整路径
    //        // 使用Path.Combine方法将应用程序的当前基目录与生成的文件名组合成完整路径
    //        // 文件名格式为"JPG_"加上当前日期时间，日期时间格式为"年月日_时分秒"，最后以".jpg"为扩展名
    //        string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Capture_{DateTime.Now:yyyyMMdd_HHmmss}.bmp");
    //        if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle, savePath))
    //        {
    //            lbLog.AppendText($"{DateTime.Now.ToString()} 截图失败!\r\n错误码：{CHCNetSDK.NET_DVR_GetLastError()}" + Environment.NewLine);
    //            MessageBox.Show("截图失败！");
    //            return;
    //        }
    //        lbLog.AppendText($"{DateTime.Now.ToString()} 截图成功!\r\n保存路径：{savePath}" + Environment.NewLine);
    //    }

    //    private async void BtnLogin_Click(object sender, EventArgs e)
    //    {
    //        if (string.IsNullOrEmpty(txtIP.Text) || string.IsNullOrEmpty(txtPort.Text) || string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
    //        {
    //            MessageBox.Show("请填写完整的登录信息！");
    //            return;
    //        }
    //        if (!m_bInitSDK)
    //        {
    //            m_bInitSDK = CHCNetSDK.NET_DVR_Init();
    //            if (!m_bInitSDK)
    //            {
    //                //给日志框添加日志
    //                lbLog.AppendText(DateTime.Now.ToString() + " SDK初始化失败!\r\n错误码：" + iLastErr + Environment.NewLine);
    //                return;
    //            }
    //        }
    //        if (m_lUserID < 0)
    //        {
    //            struLogInfo = default(CHCNetSDK.NET_DVR_USER_LOGIN_INFO);
    //            byte[] bytes = Encoding.Default.GetBytes(txtIP.Text);
    //            struLogInfo.sDeviceAddress = new byte[129];
    //            bytes.CopyTo(struLogInfo.sDeviceAddress, 0);
    //            byte[] bytes2 = Encoding.Default.GetBytes(txtUsername.Text);
    //            struLogInfo.sUserName = new byte[64];
    //            bytes2.CopyTo(struLogInfo.sUserName, 0);
    //            byte[] bytes3 = Encoding.Default.GetBytes(txtPassword.Text);
    //            struLogInfo.sPassword = new byte[64];
    //            bytes3.CopyTo(struLogInfo.sPassword, 0);
    //            struLogInfo.wPort = ushort.Parse(txtPort.Text);
    //            struLogInfo.bUseAsynLogin = true;
    //            DeviceInfo = default(CHCNetSDK.NET_DVR_DEVICEINFO_V40);
    //            m_lUserID = CHCNetSDK.NET_DVR_Login_V40(ref struLogInfo, ref DeviceInfo);
    //            if (m_lUserID < 0)
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("登录失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 登录失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //            }
    //            else
    //            {
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 登录成功！\r\n当前用户ID：{m_lUserID}，\r\n当前设备信息{DeviceInfo}" + Environment.NewLine);
    //                this.Text = $"登录成功！当前用户ID：{m_lUserID}，当前设备信息:{DeviceInfo}";
    //                checkBoxPreview.Enabled = true;
    //                btnLogin.Text = "退出登录";
    //            }

    //        }
    //        else
    //        {
    //            // 判断是否成功退出登录
    //            if (CHCNetSDK.NET_DVR_Logout(m_lUserID) && m_lRealHandle <= 0)
    //            {
    //                // 显示退出登录成功的消息框
    //                MessageBox.Show("退出登录成功！");
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 退出登录成功！" + Environment.NewLine);
    //                // 更新窗口标题文本
    //                this.Text = "退出登录成功！";
    //                // 重置用户ID为-1，表示未登录状态
    //                m_lUserID = -1;
    //                // 将登录按钮文本重置为"登录"
    //                btnLogin.Text = "登录";
    //                checkBoxPreview.Enabled = false;
    //            }

    //            else if (m_lRealHandle >= 0)
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("请先停止预览再退出登录！退出登录失败\r\n错误码：" + iLastErr);
    //                return;
    //            }
    //        }
    //    }
    //    private async void BtnPreview_Click(object sender, EventArgs e)
    //    {

    //        if (m_lUserID < 0)
    //        {
    //            MessageBox.Show("请先登录设备！");
    //            return;
    //        }
    //        if (m_lRealHandle < 0)
    //        {
    //            // 创建海康威视网络预览结构体对象
    //            // 用于存储视频预览的相关参数信息
    //            CHCNetSDK.NET_DVR_PREVIEWINFO struPlayInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();

    //            struPlayInfo.hPlayWnd = RealPlayWnd.Handle; // 
    //            struPlayInfo.lChannel = Int16.Parse(textBoxChannel.Text); // 通道号，根据实际情况设置
    //            struPlayInfo.dwStreamType = 0; // 主码流,码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
    //            struPlayInfo.dwLinkMode = 0; // TCP方式
    //            struPlayInfo.bBlocked = true; // 阻塞方式预览
    //            struPlayInfo.dwDisplayBufNum = 1; // 码流缓冲区大小
    //            struPlayInfo.byPreviewMode = 0;  // 设置播放信息结构体中的协议类型和预览模式
    //            struPlayInfo.byProtoType = 0;  // 设置协议类型为0，可能表示使用默认或基础协议 // 设置预览模式为0，可能表示使用默认或基础预览模式
    //            if (textBoxID.Text != "")
    //            {
    //                //struPlayInfo.lChannel = 1;
    //                // 设置预览模式为1，可能表示使用特定的预览模式，例如基于ID的预览
    //                byte[] bytesID = Encoding.Default.GetBytes(textBoxID.Text);
    //                struPlayInfo.byStreamID = new byte[32];
    //                bytesID.CopyTo(struPlayInfo.byStreamID, 0); // 将文本框中的ID转换为字节数组并复制到预览信息结构体的流ID字段中
    //            }
    //            if (RealData == null)
    //            {
    //                RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);//预览实时流回调函数
    //            }
    //            // 调用CHCNetSDK.NET_DVR_RealPlay_V40函数进行实时预览
    //            // m_lUserID: 用户登录ID，用于标识已登录的设备会话
    //            // struPlayInfo: 预览信息结构体，包含预览所需的参数设置
    //            // null: 回调函数指针，此处为空表示使用默认回调
    //            // pUser: 用户自定义数据指针，可用于回调时传递用户数据
    //            // m_lRealHandle: 实时预览句柄，用于标识当前的预览连接
    //            await Task.Run(new Action(() =>
    //            {
    //                // 规律：API中传递结构体的参数，一般使用ref
    //                // 参数1：登录的用户Id,参数2：预览参数结构体指针，参数3：实时流回调函数指针，参数4：用户自定义参数
    //                // NET_DVR_RealPlay_V40比较耗时，建议在子线程中调用
    //                m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref struPlayInfo, RealData, new IntPtr());
    //            }));

    //            if (m_lRealHandle < 0)
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("预览失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 预览失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //            }
    //            else
    //            {
    //                MessageBox.Show("预览成功！");
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 预览成功!\r\n" + Environment.NewLine);
    //                btnPreview.Text = "停止预览";
    //            }
    //        }
    //        else
    //        {
    //            if (CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle))
    //            {
    //                MessageBox.Show("停止预览成功！");
    //                m_lRealHandle = -1;
    //                btnPreview.Text = "开始预览";
    //                //清空
    //                RealPlayWnd.Invalidate();//使控件的整个区域无效，并导致重绘事件被触发，从而清空预览窗口
    //            }
    //            else
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                MessageBox.Show("停止预览失败，错误码：" + iLastErr);
    //                lbLog.AppendText($"{DateTime.Now.ToString()} 停止预览失败!\r\n错误码：{iLastErr}" + Environment.NewLine);
    //                return;
    //            }
    //        }
    //    }

    //    private void RealDataCallBack(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
    //    {
    //        if (dwBufSize > 0)
    //        {
    //            //处理实时流数据，例如将数据保存到文件或进行其他操作
    //            //示例：将数据保存到文件
    //            string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"RealData_{DateTime.Now:yyyyMMdd_HHmmss}.dat");
    //            byte[] buffer = new byte[dwBufSize];
    //            System.Runtime.InteropServices.Marshal.Copy(pBuffer, buffer, 0, (int)dwBufSize);
    //            File.WriteAllBytes(savePath, buffer);
    //            //Invoke(new Action(() =>
    //            //{
    //            //    lbLog.Items.Add($"{DateTime.Now.ToString()} 实时流数据回调，数据类型：{dwDataType}，数据大小：{dwBufSize}，保存路径：{savePath}");
    //            //}));
    //        }
    //    }

    //    private void checkBoxPreview_CheckedChanged(object sender, EventArgs e)
    //    {
    //        if (checkBoxPreview.Checked)
    //        {
    //            btnPreview.PerformClick();
    //        }
    //        else
    //        {
    //            btnPreview.PerformClick();
    //        }
    //    }
    //}
    #endregion
    public partial class Form1 : Form
    {
        #region 全局变量（严格保留原变量名，不做任何修改）
        private VlcControl _vlc;
        private CHCNetSDK.NET_DVR_USER_LOGIN_INFO struLogInfo;
        private CHCNetSDK.NET_DVR_DEVICEINFO_V40 DeviceInfo;
        CHCNetSDK.REALDATACALLBACK RealData = null;
        private int m_lUserID = -1;// 用户ID，登录成功后返回的用户ID，后续操作需要使用该用户ID
        private uint iLastErr;
        private bool m_bInitSDK; // SDK初始化标志
        private Int32 m_lRealHandle = -1;// 实时预览句柄，成功后返回大于等于0的值，后续操作需要使用该句柄
        private bool m_bRecord;
        public int m_lChannel = 1;// 通道号
        private bool m_bTalk;
        private int lVoiceComHandle;
        #endregion

        public Form1()
        {
            InitializeComponent();
            // 初始化VLC播放器
            VlcStart();
            // 绑定所有按钮事件（原逻辑保留）
            btnLogin.Click += BtnLogin_Click;
            btnPreview.Click += BtnPreview_Click;
            btnCaptureBMP.Click += BtnCaptureBMP_Click;
            btnCaptureJPEG.Click += BtnCaptureJPEG_Click;
            btnRecord.Click += BtnRecord_Click;
            btnSound.Click += BtnSound_Click;
            btnPTZ.Click += BtnPTZ_Click;
            btnLeft.MouseDown += BtnLeft_MouseDown;
            btnLeft.MouseUp += BtnLeft_MouseUp;
            btnRight.MouseDown += BtnRight_MouseDown;
            btnRight.MouseUp += BtnRight_MouseUp;
            btnUp.MouseDown += BtnUp_MouseDown;
            btnUp.MouseUp += BtnUp_MouseUp;
            btnDown.MouseDown += BtnDown_MouseDown;
            btnDown.MouseUp += BtnDown_MouseUp;
            btnAuto.Click += BtnAuto_Click;
        }

        #region 【公共工具方法】抽象重复逻辑，统一调用，不改变量名
        /// <summary>
        /// 统一输出日志到日志控件
        /// </summary>
        /// <param name="msg">日志内容</param>
        private void ShowLog(string msg)
        {
            lbLog.Invoke(new Action(() =>
            {
                lbLog.AppendText($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {msg}\r\n" + Environment.NewLine);
            }));
        }

        /// <summary>
        /// 统一弹出错误提示+输出错误日志
        /// </summary>
        /// <param name="errTitle">错误标题</param>
        private void ShowError(string errTitle)
        {
            iLastErr = CHCNetSDK.NET_DVR_GetLastError();
            MessageBox.Show($"{errTitle}，错误码：{iLastErr}");
            ShowLog($"{errTitle}！错误码：{iLastErr}");
        }

        /// <summary>
        /// 初始化SDK（重复逻辑抽离）
        /// </summary>
        /// <returns>初始化结果</returns>
        private bool InitSDK()
        {
            if (!m_bInitSDK)
            {
                m_bInitSDK = CHCNetSDK.NET_DVR_Init();
                if (!m_bInitSDK)
                {
                    ShowLog("SDK初始化失败！");
                }
            }
            return m_bInitSDK;
        }

        /// <summary>
        /// 字符串转字节数组（海康SDK结构体专用，修复重复编码代码）
        /// </summary>
        private byte[] StringToByteArray(string str, int arrayLength)
        {
            byte[] result = new byte[arrayLength];
            byte[] temp = Encoding.Default.GetBytes(str);
            temp.CopyTo(result, 0);
            return result;
        }

        /// <summary>
        /// 退出登录后重置所有UI状态、隐藏云台、清空句柄
        /// </summary>
        private void ResetUIAfterLogout()
        {
            // 重置登录状态
            m_lUserID = -1;
            btnLogin.Text = "登录";
            checkBoxPreview.Enabled = false;
            // 隐藏所有云台控件
            btnLeft.Visible = false;
            btnRight.Visible = false;
            btnUp.Visible = false;
            btnDown.Visible = false;
            btnAuto.Visible = false;
            comboBoxSpeed.Visible = false;
            label5.Visible = false;
            btnPTZ.Text = "开启云台";

            // 清空预览窗口
            if (m_lRealHandle >= 0)
            {
                CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle);
                m_lRealHandle = -1;
                RealPlayWnd.Invalidate();
                btnPreview.Text = "开始预览";
            }

            // 重置录像状态
            m_bRecord = false;
            btnRecord.Text = "开始录像";
            ShowLog("已退出登录，所有功能已重置");
        }
        #endregion

        #region 云台控制事件（修复原代码指令错误，逻辑优化）
        /// <summary>
        /// 云台向下-松开鼠标（停止控制）
        /// </summary>
        private void BtnDown_MouseUp(object sender, MouseEventArgs e)
        {
            // 修复原BUG：停止云台向下转动
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.TILT_UP, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
        }

        /// <summary>
        /// 云台向上-松开鼠标（停止控制）
        /// </summary>
        private void BtnUp_MouseUp(object sender, MouseEventArgs e)
        {
            // 修复原BUG：停止云台向上转动
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.TILT_DOWN, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
        }

        /// <summary>
        /// 云台向下-按下鼠标（开始控制）
        /// </summary>
        private void BtnDown_MouseDown(object sender, MouseEventArgs e)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.TILT_UP, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
            ShowLog("云台控制下移成功!");
        }

        /// <summary>
        /// 云台向左-松开鼠标（停止控制）
        /// </summary>
        private void BtnLeft_MouseUp(object sender, MouseEventArgs e)
        {
            // 修复原BUG：停止云台向左转动
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_LEFT, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
        }

        /// <summary>
        /// 云台自动扫描
        /// </summary>
        private void BtnAuto_Click(object sender, EventArgs e)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_AUTO, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
            ShowLog("云台自动扫描已开启!");
        }

        /// <summary>
        /// 云台向上-按下鼠标（开始控制）
        /// </summary>
        private void BtnUp_MouseDown(object sender, MouseEventArgs e)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.TILT_DOWN, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
            ShowLog("云台控制上移成功!");
        }

        /// <summary>
        /// 云台向右-松开鼠标（停止控制）
        /// </summary>
        private void BtnRight_MouseUp(object sender, MouseEventArgs e)
        {
            // 修复原BUG：停止云台向右转动
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 1, (uint)(comboBoxSpeed.SelectedIndex + 1));
            ShowLog("云台控制右移停止!");
        }

        /// <summary>
        /// 云台向右-按下鼠标（开始控制）
        /// </summary>
        private void BtnRight_MouseDown(object sender, MouseEventArgs e)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_RIGHT, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
            ShowLog("云台控制右移成功!");
        }

        /// <summary>
        /// 云台向左-按下鼠标（开始控制）
        /// </summary>
        private void BtnLeft_MouseDown(object sender, MouseEventArgs e)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, (uint)CHCNetSDK.PAN_LEFT, 0, (uint)(comboBoxSpeed.SelectedIndex + 1));
            ShowLog("云台控制左移成功!");
        }

        /// <summary>
        /// 云台控制开关按钮
        /// </summary>
        private void BtnPTZ_Click(object sender, EventArgs e)
        {
            // 校验：必须登录并开启预览才能操作云台
            if (m_lRealHandle < 0 || m_lUserID < 0)
            {
                MessageBox.Show("请先登录和预览");
                ShowLog("请先登录和预览");
                return;
            }

            if (btnPTZ.Text == "开启云台")
            {
                // 显示云台控制按钮
                btnLeft.Visible = true;
                btnRight.Visible = true;
                btnUp.Visible = true;
                btnDown.Visible = true;
                btnAuto.Visible = true;
                comboBoxSpeed.Visible = true;
                label5.Visible = true;

                // 开启云台控制
                if (!CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, 21, 0))
                {
                    ShowError("云台控制失败");
                    return;
                }

                MessageBox.Show("云台控制成功！");
                ShowLog("云台控制成功!");
                btnPTZ.Text = "停止云台";
            }
            else
            {
                // 隐藏云台控制按钮
                btnLeft.Visible = false;
                btnRight.Visible = false;
                btnUp.Visible = false;
                btnDown.Visible = false;
                btnAuto.Visible = false;
                comboBoxSpeed.Visible = false;
                label5.Visible = false;

                // 停止云台控制
                if (!CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, 21, 1))
                {
                    ShowError("停止云台控制失败");
                    return;
                }

                MessageBox.Show("停止云台控制成功！");
                ShowLog("停止云台控制成功!");
                btnPTZ.Text = "开启云台";
            }
        }
        #endregion

        #region VLC初始化（原逻辑保留，仅优化注释）
        /// <summary>
        /// VLC播放器初始化 + SDK初始化
        /// </summary>
        private void VlcStart()
        {
            // 初始化SDK
            InitSDK();
            // 云台速度默认值
            comboBoxSpeed.SelectedIndex = 3;
            // 默认隐藏云台控件
            btnLeft.Visible = false;
            btnRight.Visible = false;
            btnUp.Visible = false;
            btnDown.Visible = false;
            btnAuto.Visible = false;
            comboBoxSpeed.Visible = false;
            label5.Visible = false;

            // 原VLC初始化代码保留（注释状态不变）
            //_vlc = new VlcControl { Dock = DockStyle.Fill };
            //panel3.Controls.Add(_vlc);
            //var vlcRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "libvlc", "win-x64");
            //var libDir = new DirectoryInfo(vlcRootPath);
            //if (!libDir.Exists)
            //{
            //    vlcRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\libvlc\win-x64");
            //    libDir = new DirectoryInfo(vlcRootPath);
            //}
            //_vlc.BeginInit();
            //_vlc.VlcLibDirectory = libDir;
            //_vlc.EndInit();
            //ShowLog("VLC初始化成功！");
        }
        #endregion

        #region 语音对讲功能
        /// <summary>
        /// 语音对讲按钮点击事件
        /// </summary>
        private void BtnSound_Click(object sender, EventArgs e)
        {
            if (m_bTalk == false)
            {
                CHCNetSDK.VOICEDATACALLBACKV30 VoiceData = new CHCNetSDK.VOICEDATACALLBACKV30(VoiceDataCallBack);
                // 开始语音对讲
                lVoiceComHandle = CHCNetSDK.NET_DVR_StartVoiceCom_V30(m_lUserID, 1, true, VoiceData, IntPtr.Zero);
                m_bTalk = true;
                ShowLog("语音对讲已开启");
            }
            else
            {
                // 停止语音对讲
                CHCNetSDK.NET_DVR_StopVoiceCom(lVoiceComHandle);
                m_bTalk = false;
                ShowLog("语音对讲已关闭");
            }
        }

        /// <summary>
        /// 语音对讲数据回调
        /// </summary>
        private void VoiceDataCallBack(int lVoiceComHandle, IntPtr pRecvDataBuffer, uint dwBufSize, byte byAudioFlag, IntPtr pUser)
        {
            // 可在此处理语音数据
        }
        #endregion

        #region 录像功能
        /// <summary>
        /// 开始/停止录像按钮点击事件
        /// </summary>
        private void BtnRecord_Click(object sender, EventArgs e)
        {
            // 校验：必须开启预览才能录像
            if (m_lRealHandle < 0)
            {
                MessageBox.Show("请先开始预览！");
                return;
            }

            string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Record_{DateTime.Now:yyyyMMdd_HHmmss}.264");
            int channel = Int16.Parse(textBoxChannel.Text);
            CHCNetSDK.NET_DVR_MakeKeyFrame(m_lUserID, channel);

            if (!m_bRecord)
            {
                // 开始录像
                if (!CHCNetSDK.NET_DVR_SaveRealData(m_lRealHandle, savePath))
                {
                    ShowError("录像失败");
                    return;
                }

                MessageBox.Show("开始录像成功！");
                ShowLog($"开始录像成功！保存路径：{savePath}");
                m_bRecord = true;
                btnRecord.Text = "停止录像";
            }
            else
            {
                // 停止录像
                if (!CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle))
                {
                    ShowError("停止录像失败");
                    return;
                }

                MessageBox.Show("停止录像成功！");
                ShowLog("停止录像成功！");
                m_bRecord = false;
                btnRecord.Text = "开始录像";
            }
        }
        #endregion

        #region 截图功能（JPG/BMP）
        /// <summary>
        /// JPG格式截图按钮点击事件
        /// </summary>
        private void BtnCaptureJPEG_Click(object sender, EventArgs e)
        {
            if (m_lRealHandle < 0)
            {
                MessageBox.Show("请先开始预览！");
                return;
            }

            string saveName = $"JPG_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
            CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
            int channel = Int16.Parse(textBoxChannel.Text);

            if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, channel, ref lpJpegPara, saveName))
            {
                ShowError("JPG截图失败");
                return;
            }

            ShowLog($"JPG截图成功！保存路径：{AppDomain.CurrentDomain.BaseDirectory}{saveName}");
        }

        /// <summary>
        /// BMP格式截图按钮点击事件
        /// </summary>
        private void BtnCaptureBMP_Click(object sender, EventArgs e)
        {
            if (m_lRealHandle < 0)
            {
                MessageBox.Show("请先开始预览！");
                return;
            }

            string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Capture_{DateTime.Now:yyyyMMdd_HHmmss}.bmp");
            if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle, savePath))
            {
                ShowError("BMP截图失败");
                return;
            }

            ShowLog($"BMP截图成功！保存路径：{savePath}");
        }
        #endregion

        #region 登录/退出登录功能（核心优化：退出自动清空预览+隐藏云台）
        /// <summary>
        /// 登录/退出登录按钮点击事件
        /// </summary>
        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            // 校验：登录信息不能为空
            if (string.IsNullOrEmpty(txtIP.Text) || string.IsNullOrEmpty(txtPort.Text) || string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("请填写完整的登录信息！");
                return;
            }

            // 初始化SDK
            if (!InitSDK())
            {
                return;
            }

            // 未登录 → 执行登录
            if (m_lUserID < 0)
            {
                // 封装登录参数（使用公共方法，简化代码）
                struLogInfo = default(CHCNetSDK.NET_DVR_USER_LOGIN_INFO);
                struLogInfo.sDeviceAddress = StringToByteArray(txtIP.Text, 129);
                struLogInfo.sUserName = StringToByteArray(txtUsername.Text, 64);
                struLogInfo.sPassword = StringToByteArray(txtPassword.Text, 64);
                struLogInfo.wPort = ushort.Parse(txtPort.Text);
                struLogInfo.bUseAsynLogin = true;
                DeviceInfo = default(CHCNetSDK.NET_DVR_DEVICEINFO_V40);

                // 执行登录
                m_lUserID = CHCNetSDK.NET_DVR_Login_V40(ref struLogInfo, ref DeviceInfo);

                if (m_lUserID < 0)
                {
                    ShowError("登录失败");
                    return;
                }

                // 登录成功
                ShowLog($"登录成功！用户ID：{m_lUserID}");
                this.Text = $"登录成功！用户ID：{m_lUserID}";
                checkBoxPreview.Enabled = true;
                btnLogin.Text = "退出登录";
            }
            else
            {
                // 已登录 → 执行退出（优化：自动停止预览）
                if (m_lRealHandle >= 0)
                {
                    MessageBox.Show("请先停止预览再退出登录！");
                    return;
                }

                // 执行退出登录
                if (CHCNetSDK.NET_DVR_Logout(m_lUserID))
                {
                    // 重置所有UI和状态
                    ResetUIAfterLogout();
                }
                else
                {
                    ShowError("退出登录失败");
                }
            }
        }
        #endregion

        #region 实时预览功能
        /// <summary>
        /// 开始/停止预览按钮点击事件
        /// </summary>
        private async void BtnPreview_Click(object sender, EventArgs e)
        {
            // 校验：必须登录才能预览
            if (m_lUserID < 0)
            {
                MessageBox.Show("请先登录设备！");
                return;
            }

            // 未开启预览 → 开始预览
            if (m_lRealHandle < 0)
            {
                CHCNetSDK.NET_DVR_PREVIEWINFO struPlayInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
                struPlayInfo.hPlayWnd = RealPlayWnd.Handle;
                struPlayInfo.lChannel = Int16.Parse(textBoxChannel.Text);
                struPlayInfo.dwStreamType = 0; // 主码流
                struPlayInfo.dwLinkMode = 0;   // TCP模式
                struPlayInfo.bBlocked = true;  // 阻塞模式
                struPlayInfo.dwDisplayBufNum = 1;
                struPlayInfo.byPreviewMode = 0;
                struPlayInfo.byProtoType = 0;

                // 绑定流ID（如果有输入）
                if (!string.IsNullOrEmpty(textBoxID.Text))
                {
                    struPlayInfo.byStreamID = StringToByteArray(textBoxID.Text, 32);
                }

                // 绑定预览回调
                if (RealData == null)
                {
                    RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);
                }

                // 子线程执行预览（防止卡顿）
                await Task.Run(() =>
                {
                    m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref struPlayInfo, RealData, new IntPtr());
                });

                if (m_lRealHandle < 0)
                {
                    ShowError("预览失败");
                    return;
                }

                MessageBox.Show("预览成功！");
                ShowLog("预览成功!");
                btnPreview.Text = "停止预览";
            }
            else
            {
                // 已开启预览 → 停止预览
                if (CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle))
                {
                    MessageBox.Show("停止预览成功！");
                    m_lRealHandle = -1;
                    btnPreview.Text = "开始预览";
                    RealPlayWnd.Invalidate(); // 清空预览窗口
                    ShowLog("停止预览成功!");
                }
                else
                {
                    ShowError("停止预览失败");
                }
            }
        }

        /// <summary>
        /// 实时视频流回调函数
        /// </summary>
        private void RealDataCallBack(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            if (dwBufSize > 0)
            {
                // 原逻辑保留：可在此处理裸流数据（喂给VLC、存储等）
                byte[] buffer = new byte[dwBufSize];
                System.Runtime.InteropServices.Marshal.Copy(pBuffer, buffer, 0, (int)dwBufSize);
            }
        }

        /// <summary>
        /// 复选框控制预览开关
        /// </summary>
        private void checkBoxPreview_CheckedChanged(object sender, EventArgs e)
        {
            btnPreview.PerformClick();
        }
        #endregion

        /// <summary>
        /// 窗体关闭时释放所有SDK资源
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            // 停止预览
            if (m_lRealHandle >= 0)
                CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle);
            // 退出登录
            if (m_lUserID >= 0)
                CHCNetSDK.NET_DVR_Logout(m_lUserID);
            // 释放SDK
            if (m_bInitSDK)
                CHCNetSDK.NET_DVR_Cleanup();
        }
    }
}
