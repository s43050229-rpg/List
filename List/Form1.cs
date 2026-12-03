namespace List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int total = 0;
        int[] priceList = new int[] { 28, 44, 68, 35, 74, 100 };
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] list1 = new string[] { "沙拉油", "肥皂", "果汁", "酒精", "輕便雨衣", "茶葉蛋" };
            CboItem.Items.AddRange(list1);
            for (int i = 1; i <= 10; i++)
                CboNum.Items.Add($"{i}");
            CboNum.DropDownStyle = ComboBoxStyle.DropDownList;
            CboItem.SelectedIndex = 1;
            CboNum.SelectedIndex = 1;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            LstList.Items.Add($" {CboItem.Text} 單價{textBox1.Text} 數量 {CboNum.Text} ");
            if (CboItem.FindString(CboItem.Text) == -1)
             CboItem.Items.Add(CboItem.Text);
            if (int.TryParse(textBox1.Text, out int price) && int.TryParse(CboNum.Text, out int num))
            {
                total += price * num;
               
            }

         
        }

        private void BtnCls_Click(object sender, EventArgs e)
        {
            LstList.Items.Clear();
            total = 0; // 關鍵：一定要把 total 歸零，不然下次計算會累加到舊的錢！
            label4.Text = $"應付： {total} 元";
        }

        private void CboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CboItem.SelectedIndex >= 0 && CboItem.SelectedIndex < priceList.Length)
            {
                textBox1.Text = priceList[CboItem.SelectedIndex].ToString();
            }
        }

        private void CboNum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LstList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label4.Text = $"應付： {total} 元";
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }
    }
}