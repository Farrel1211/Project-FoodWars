using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace _2BUJANG_Project__UAS_OOP
{
    public partial class FormGame : Form
    {
      
        public FormGame() => InitializeComponent();
        Player player;
        int remainingCustomer;
        Customer currentCustomer;
        List<Customer> listCustomers = new List<Customer>();
        List<Items> listItems = new List<Items>();
        private Time initialTime;
        private Time currentTime;
        private System.Windows.Forms.Timer gameTime;
        Random randomPick = new Random();
        int indexOrderItem;
        Items currentOrder;
        bool isGameOver;
        string defaultFile = "2BUJANGGZZ.dat";
        int sessionIncome;
        WindowsMediaPlayer backSound = new WindowsMediaPlayer();
        WindowsMediaPlayer otherSound;

        private void buttonVisibleDisabled()
        {
            buttonMenu.Visible = false;
            buttonExit.Visible = false;
            buttonRestart.Visible = false;
        }
        private void buttonVisibleEnabled()
        {
            buttonMenu.Visible = true;
            buttonExit.Visible = true;
            buttonRestart.Visible = true;
        }
        private void FormGame_Load(object sender, EventArgs e)
        {
            SetupGame();
            ReadDataGame(defaultFile);
            buttonVisibleDisabled();
        }
        private void SetupGame()
        {
            PlaySound("play");
            isGameOver = false;
            remainingCustomer = 3;

            listCustomers.Clear();
            listItems.Clear();

            currentCustomer = null;
            currentOrder = null;
            indexOrderItem = -1;

            sessionIncome = 0;
            labelMoney.Text = "Rp. 0";
            labelRemainingCust.Text = "Remaining \nCustomers : " + remainingCustomer;

            SetTimer(0, 1, 0);

            CreatePlayer();
            CreateItems();
            BindItemsToPanels();
            CreateCustomers();
            NextCustomer();
        }
        private void CreatePlayer()
        {
            player = new Player("2Bujang", Properties.Resources.player, 0);
            ReadDataGame(defaultFile);
            if (player.Time == null)
            {
                player.SetTime(currentTime);
            }
            labelPlayerData.Text = player.Display();
        }
        private void CreateItems()
        {
            // Index 0, 1, 2
            listItems.Add(new Food("Burger", Properties.Resources.burger, 50000, 0.10));
            listItems.Add(new Food("Pizza", Properties.Resources.pizza, 100000, 0.15));
            listItems.Add(new Food("Spaghetti", Properties.Resources.spaghetti, 70000, 0.20));

            // Index 3 (PENTING: Di kode kamu sebelumnya, Hot Coffee adalah index 3, tapi di klik kamu tulis 4)
            listItems.Add(new Beverages("Hot Coffee", Properties.Resources.coffee_hot, 10000, "hot"));
            listItems.Add(new Beverages("Ice Coffee", Properties.Resources.coffee_ice, 15000, "ice"));
            listItems.Add(new Beverages("Hot Tea", Properties.Resources.tea_hot, 5000, "hot"));
            listItems.Add(new Beverages("Ice Tea", Properties.Resources.tea_ice, 10000, "ice"));

            // Index 7, 8, 9, 10
            listItems.Add(new Merchandise("Tumbler Small", Properties.Resources.tumbler_small, 100000, "small"));
            listItems.Add(new Merchandise("Tumbler Large", Properties.Resources.tumbler_large, 200000, "large"));
            listItems.Add(new Merchandise("Squishy Small", Properties.Resources.squishy_small, 50000, "small"));
            listItems.Add(new Merchandise("Squishy Large", Properties.Resources.squishy_large, 150000, "large"));
        }

        private void CreateCustomers()
        {
            listCustomers.Add(new Customer("Anna", Properties.Resources.anna));
            listCustomers.Add(new Customer("Bryan", Properties.Resources.bryan));
            listCustomers.Add(new Customer("David", Properties.Resources.david));
        }

        private void NextCustomer()
        {
            if (isGameOver)
            {
                return;
            }
            currentCustomer = listCustomers[randomPick.Next(listCustomers.Count)];

            indexOrderItem = randomPick.Next(listItems.Count);
            currentOrder = listItems[indexOrderItem];

            currentCustomer.SetOrderItems(currentOrder);

            RandomCustomer();
            RandomOrders();
        }

        private void RandomCustomer()
        {
            panelCustomers.Controls.Clear();

            PictureBox pb = new PictureBox();
            pb.Image = currentCustomer.Picture;
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.Size = new Size(155, 155);

            Label lbl = new Label();
            lbl.Text = currentCustomer.Name;

            panelCustomers.Controls.Add(pb);
            panelCustomers.Controls.Add(lbl);
        }
        private void RandomOrders()
        {
            panelOrder.Controls.Clear();

            PictureBox pb = new PictureBox();
            pb.Size = new Size(60, 60);
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.Image = currentOrder.Picture;
            pb.Location = new Point(14, 5);

            Label lblName = new Label();
            lblName.Text = currentOrder.Name;
            lblName.Location = new Point(10, 120);
            lblName.AutoSize = true;

            Label lblInfo = new Label();
            lblInfo.Location = new Point(10, 140);
            lblInfo.AutoSize = true;
            lblInfo.Text = GetOrderInfo(currentOrder);

            panelOrder.Controls.Add(pb);
            panelOrder.Controls.Add(lblName);
            panelOrder.Controls.Add(lblInfo);
        }

        private string GetOrderInfo(Items item)
        {
            if (item is Food food)
            {
                return "Discount : " + (food.Discount * 100) + "%";
            }

            else if (item is Beverages beverage)
            {
                return "Type : " + beverage.Type;
            }

            else if (item is Merchandise merchandise)
            {
                return "Size : " + merchandise.Size;
            }
            else
            {
                return "";
            }
        }

        private void CheckOrder(int indexItemChoosen)
        {
            if (isGameOver) return;

            // Pastikan index yang diklik tidak melebihi jumlah item yang ada di listItems
            if (indexItemChoosen >= 0 && indexItemChoosen < listItems.Count)
            {
                if (indexItemChoosen == indexOrderItem)
                {
                    panelServeOrder.BackgroundImage = listItems[indexItemChoosen].Picture;
                    PlaySound("correct");
                    ServeCustomer(listItems[indexItemChoosen]);
                }
                else
                {
                    panelServeOrder.BackgroundImage = Properties.Resources.wrong;
                    PlaySound("wrong");
                    currentTime.TambahDetik(-5);

                    if (currentTime.ConvertToSecond() <= 0)
                    {
                        currentTime = new Time(0, 0, 0);
                        TimeUp();
                    }
                    UpdateTimeLabel();
                }
            }
        }

        private void ServeCustomer(Items selectedItem)
        {
            if (selectedItem != currentOrder)
            {
                panelOrder.BackColor = Color.Transparent;
                return;
            }

            panelOrder.BackColor = Color.Transparent;

            int income = selectedItem.Price;
            if (selectedItem is Food food)
            {
                income = (int)(food.Price - food.Price * food.Discount);
            }

            sessionIncome += income;
            labelMoney.Text = "Rp. " + sessionIncome.ToString("N0");
            player.Income += income;
            labelPlayerData.Text = player.Display();


            remainingCustomer--;
            if (remainingCustomer >= 0)
            {
                labelRemainingCust.Text = "Remaining \nCustomers : " + remainingCustomer;
                if (remainingCustomer == 0)
                {
                    GameOver("Win");
                    gameTime.Stop();
                    isGameOver = true;
                }
            }
            else
            {
                return;
            }

            if (!isGameOver)
            {
                NextCustomer();
            }
        }

        private void GameOver(string status)
        {
            if (gameTime != null)
            {
                gameTime.Stop();
            }
            isGameOver = true;
            if (status == "Win" || status == "win")
            {
                PlaySound("win");
                MessageBox.Show("Congratulation! You win.");
            }
            else if (status == "Lose" || status == "lose")
            {
                PlaySound("lose");
                MessageBox.Show("Sorry! You lose.");
            }
            else
            {

            }
            player.SetTime(currentTime);
            SaveDataGame(defaultFile);
            buttonVisibleEnabled();
        }
        private void SetTimer(int hour, int minute, int second)
        {
            initialTime = new Time(hour, minute, second);
            currentTime = new Time(hour, minute, second);

            gameTime = new System.Windows.Forms.Timer();
            gameTime.Interval = 1000; // 1 detik
            gameTime.Tick += GameTimer_Tick;
            gameTime.Start();

            UpdateTimeLabel();
        }

        private void UpdateTimeLabel()
        {
            labelTime.Text = currentTime.TampilData();
        }

        private void TimeUp()
        {
            isGameOver = true;
            labelTime.Text = "Times Up!";
            GameOver("Lose");

            buttonVisibleEnabled();
        }
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (isGameOver)
            {
                return;
            }
            int totalSecond = currentTime.ConvertToSecond();

            if (totalSecond > 0)
            {
                totalSecond--;

                currentTime = new Time(
                    totalSecond / 3600,
                    (totalSecond % 3600) / 60,
                    totalSecond % 60
                );

                UpdateTimeLabel();
            }
            else
            {
                gameTime.Stop();
                TimeUp();
            }
        }
        private void BindItemsToPanels()
        {
            panelBurger.Tag = listItems.First(i => i.Name == "Burger");
            panelPizza.Tag = listItems.First(i => i.Name == "Pizza");
            panelSpaghetti.Tag = listItems.First(i => i.Name == "Spaghetti");
           

            panelHotCoffee.Tag = listItems.First(i => i.Name == "Hot Coffee");
            panelIceCoffee.Tag = listItems.First(i => i.Name == "Ice Coffee");
            panelHotTea.Tag = listItems.First(i => i.Name == "Hot Tea");
            panelIceTea.Tag = listItems.First(i => i.Name == "Ice Tea");

            panelSmallTumbler.Tag = listItems.First(i => i.Name == "Tumbler Small");
            panelLargeTumbler.Tag = listItems.First(i => i.Name == "Tumbler Large");
            panelSmallSquishy.Tag = listItems.First(i => i.Name == "Squishy Small");
            panelLargeSquishy.Tag = listItems.First(i => i.Name == "Squishy Large");
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonMenu_Click(object sender, EventArgs e)
        {
            FormMenu formMenu = new FormMenu();
            formMenu.Owner = this;
            this.Hide();
            formMenu.Show();
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            gameTime.Stop();
            SetupGame();
            labelPlayerData.Text = player.Display();
            UpdateTimeLabel();
            gameTime.Start();
            buttonVisibleDisabled();
        }

        private void SaveDataGame(string fileName)
        {
            FileStream file = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(file, player);

            file.Close();
        }
        private void ReadDataGame(string fileName)
        {
            try
            {
                if (File.Exists(fileName))
                {
                    using (FileStream file = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                    {
                       
                        if (file.Length > 0)
                        {
                            BinaryFormatter formatter = new BinaryFormatter();
                            player = (Player)formatter.Deserialize(file);
                        }
                     
                    }
                }
            }
            catch (Exception)
            {
              
            }
        }
        private void PlaySound(string status)
        {
            if (status == "play")
            {
                backSound.URL = Application.StartupPath + "\\sound\\sound_play.mp3";
                backSound.settings.setMode("loop", true);
            }
            else if (status == "correct")
            {
                otherSound = new WindowsMediaPlayer();
                otherSound.URL = Application.StartupPath + "\\sound\\sound_correct.mp3";
                otherSound.controls.play();
            }
            else if (status == "wrong")
            {
                otherSound = new WindowsMediaPlayer();
                otherSound.URL = Application.StartupPath + "\\sound\\sound_wrong.mp3";
                otherSound.controls.play();
            }
            else if (status == "win")
            {
                backSound.URL = Application.StartupPath + "\\sound\\sound_win.mp3";
                backSound.controls.play();
            }
            else if (status == "lose")
            {
                backSound.URL = Application.StartupPath + "\\sound\\sound_lose.mp3";
                backSound.controls.play();
            }
        }
        private void panelBurger_Click(object sender, EventArgs e)
        {
            CheckOrder(0);
        }

        private void panelPizza_Click(object sender, EventArgs e)
        {
            CheckOrder(1);
        }

        private void panelSpaghetti_Click(object sender, EventArgs e)
        {
            CheckOrder(2);
        }

        private void panelFrenchFries_Click(object sender, EventArgs e)
        {
            
        }

        private void panelHotCoffee_Click(object sender, EventArgs e)
        {
            CheckOrder(3);
        }

        private void panelIceCoffee_Click(object sender, EventArgs e)
        {
            CheckOrder(4);
        }

        private void panelHotTea_Click(object sender, EventArgs e)
        {
            CheckOrder(5);
        }

        private void panelIceTea_Click(object sender, EventArgs e)
        {
            CheckOrder(6);
        }

        private void panelHotChocolate_Click(object sender, EventArgs e)
        {
            
        }

        private void panelSmallTumbler_Click(object sender, EventArgs e)
        {
            CheckOrder(7);
        }

        private void panelLargeTumbler_Click(object sender, EventArgs e)
        {
            CheckOrder(8);
        }

        private void panelSmallSquishy_Click(object sender, EventArgs e)
        {
            CheckOrder(9);
        }

        private void panelLargeSquishy_Click(object sender, EventArgs e)
        {
            CheckOrder(10);
        }

        private void panelSmallClothes_Click(object sender, EventArgs e)
        {
            CheckOrder(14);
        }

        private void panelLargeClothes_Click(object sender, EventArgs e)
        {
            CheckOrder(15);
        }

        private void panelCustomers_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelFoodStall_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelPizza_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSpaghetti_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonRestart_Click_1(object sender, EventArgs e)
        {
            gameTime.Stop();
            SetupGame();
            labelPlayerData.Text = player.Display();
            UpdateTimeLabel();
            gameTime.Start();
            buttonVisibleDisabled();
        }

        private void buttonMenu_Click_1(object sender, EventArgs e)
        {
            FormMenu formMenu = new FormMenu();
            formMenu.Owner = this;
            this.Hide();
            formMenu.Show();
        }

        private void buttonExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
