using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace _2BUJANG_Project__UAS_OOP
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }
        WindowsMediaPlayer backSound = new WindowsMediaPlayer();
        private void buttonStart_Click(object sender, EventArgs e)
        {
            backSound.controls.stop();
            FormGame formGame = new FormGame();
            formGame.Owner = this;
            this.Hide();
            formGame.Show();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            PlaySound("menu");
        }
        private void PlaySound(string status)
        {
            if (status == "menu")
            {
                backSound.URL = Application.StartupPath + "\\sound\\sound_menu.mp3";
                backSound.settings.setMode("loop", true);
            }
        }
        private void buttonExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
