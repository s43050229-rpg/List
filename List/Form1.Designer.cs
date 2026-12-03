namespace List
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            LstList = new ListBox();
            CboItem = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            CboNum = new ComboBox();
            BtnOK = new Button();
            BtnCls = new Button();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // LstList
            // 
            LstList.FormattingEnabled = true;
            resources.ApplyResources(LstList, "LstList");
            LstList.Name = "LstList";
            LstList.SelectedIndexChanged += LstList_SelectedIndexChanged;
            // 
            // CboItem
            // 
            CboItem.FormattingEnabled = true;
            resources.ApplyResources(CboItem, "CboItem");
            CboItem.Name = "CboItem";
            CboItem.SelectedIndexChanged += CboItem_SelectedIndexChanged;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // CboNum
            // 
            CboNum.FormattingEnabled = true;
            resources.ApplyResources(CboNum, "CboNum");
            CboNum.Name = "CboNum";
            CboNum.SelectedIndexChanged += CboNum_SelectedIndexChanged;
            // 
            // BtnOK
            // 
            resources.ApplyResources(BtnOK, "BtnOK");
            BtnOK.Name = "BtnOK";
            BtnOK.UseVisualStyleBackColor = true;
            BtnOK.Click += BtnOK_Click;
            // 
            // BtnCls
            // 
            resources.ApplyResources(BtnCls, "BtnCls");
            BtnCls.Name = "BtnCls";
            BtnCls.UseVisualStyleBackColor = true;
            BtnCls.Click += BtnCls_Click;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            label4.Click += button1_Click;
            // 
            // textBox1
            // 
            resources.ApplyResources(textBox1, "textBox1");
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            // 
            // button1
            // 
            resources.ApplyResources(button1, "button1");
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(BtnCls);
            Controls.Add(BtnOK);
            Controls.Add(label2);
            Controls.Add(CboNum);
            Controls.Add(label1);
            Controls.Add(CboItem);
            Controls.Add(LstList);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private ListBox LstList;
        private ComboBox CboItem;
        private Label label1;
        private Label label2;
        private ComboBox CboNum;
        private Button BtnOK;
        private Button BtnCls;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private Button button1;
    }
}