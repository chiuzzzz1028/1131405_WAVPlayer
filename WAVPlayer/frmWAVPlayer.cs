using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WAVPlayer
{
    public partial class frmWAVPlayer : Form
    {
        public frmWAVPlayer()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            // 過濾條件設定為WAV檔案
            ofdWAVFile.Filter = "WAV Files(*.wav)|*.wav";
            // 打開檔案對話方塊
            if (ofdWAVFile.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = ofdWAVFile.FileName;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            // 在實例化與播放前，先檢查路徑字串是否為空或僅包含空白字元
            if (string.IsNullOrWhiteSpace(txtPath.Text))
            {
                MessageBox.Show("請先選擇要播放的音效檔案！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 也可進一步確認檔案是否存在
            if (!File.Exists(txtPath.Text))
            {
                MessageBox.Show("找不到指定的音效檔案，請確認路徑是否正確！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                SoundPlayer player1 = new SoundPlayer();  // 建立播放器物件
                player1.SoundLocation = txtPath.Text;
                // 指定音效所在路徑檔名
                player1.Load();
                player1.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("無法播放音效! 請確認路徑是否正確!"+ex.Message, "錯誤",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.btnLoop.Enabled = true;
            this.btnStop.Enabled = true;
            this.btnEnd.Enabled = true;
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {

            // 使用完整檔名建立物件
            SoundPlayer player2 = new SoundPlayer(txtPath.Text);
            player2.PlayLooping();

            
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            FileStream fsWAV = new FileStream(txtPath.Text, FileMode.Open);
            // 使用檔案串流建立物件
            SoundPlayer player3 = new SoundPlayer(fsWAV);
            player3.Stop();
            fsWAV.Close();
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmWAVPlayer_Load(object sender, EventArgs e)
        {

        }

        private void frmWAVPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("確定要關閉應用程式嗎？", "關閉確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true; // 取消關閉
            }
        }
    }
}
