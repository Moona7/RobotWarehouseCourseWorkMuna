namespace SoftwareDevCourseWorkMuna
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.nearestRobotBtn = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNearestLoc = new System.Windows.Forms.TextBox();
            this.calcDistBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRobB = new System.Windows.Forms.TextBox();
            this.txtRobA = new System.Windows.Forms.TextBox();
            this.robotStatusBtn = new System.Windows.Forms.Button();
            this.ShowIncompJobsBtn = new System.Windows.Forms.Button();
            this.startJobBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtJobID = new System.Windows.Forms.TextBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.btnStoreXml = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEndPos = new System.Windows.Forms.TextBox();
            this.txtStartpos = new System.Windows.Forms.TextBox();
            this.FurthestRob = new System.Windows.Forms.Button();
            this.MostAssignedRob = new System.Windows.Forms.Button();
            this.RobGoalPos = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // nearestRobotBtn
            // 
            this.nearestRobotBtn.Location = new System.Drawing.Point(966, 408);
            this.nearestRobotBtn.Name = "nearestRobotBtn";
            this.nearestRobotBtn.Size = new System.Drawing.Size(153, 58);
            this.nearestRobotBtn.TabIndex = 91;
            this.nearestRobotBtn.Text = "Nearest Robot";
            this.nearestRobotBtn.UseVisualStyleBackColor = true;
            this.nearestRobotBtn.Click += new System.EventHandler(this.nearestRobotBtn_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(798, 427);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 20);
            this.label7.TabIndex = 90;
            this.label7.Text = "Location (X,Y)";
            // 
            // txtNearestLoc
            // 
            this.txtNearestLoc.Location = new System.Drawing.Point(725, 427);
            this.txtNearestLoc.Name = "txtNearestLoc";
            this.txtNearestLoc.Size = new System.Drawing.Size(68, 26);
            this.txtNearestLoc.TabIndex = 89;
            // 
            // calcDistBtn
            // 
            this.calcDistBtn.Location = new System.Drawing.Point(725, 340);
            this.calcDistBtn.Name = "calcDistBtn";
            this.calcDistBtn.Size = new System.Drawing.Size(153, 58);
            this.calcDistBtn.TabIndex = 88;
            this.calcDistBtn.Text = "Calculate Distance Between Robots";
            this.calcDistBtn.UseVisualStyleBackColor = true;
            this.calcDistBtn.Click += new System.EventHandler(this.calcDistBtn_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1038, 300);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 20);
            this.label5.TabIndex = 87;
            this.label5.Text = "Robot B (Name)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(798, 300);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(138, 20);
            this.label6.TabIndex = 86;
            this.label6.Text = "Robot A (Name)";
            // 
            // txtRobB
            // 
            this.txtRobB.Location = new System.Drawing.Point(966, 300);
            this.txtRobB.Name = "txtRobB";
            this.txtRobB.Size = new System.Drawing.Size(67, 26);
            this.txtRobB.TabIndex = 85;
            // 
            // txtRobA
            // 
            this.txtRobA.Location = new System.Drawing.Point(725, 300);
            this.txtRobA.Name = "txtRobA";
            this.txtRobA.Size = new System.Drawing.Size(68, 26);
            this.txtRobA.TabIndex = 84;
            // 
            // robotStatusBtn
            // 
            this.robotStatusBtn.Location = new System.Drawing.Point(966, 220);
            this.robotStatusBtn.Name = "robotStatusBtn";
            this.robotStatusBtn.Size = new System.Drawing.Size(153, 58);
            this.robotStatusBtn.TabIndex = 83;
            this.robotStatusBtn.Text = "Robot Status";
            this.robotStatusBtn.UseVisualStyleBackColor = true;
            this.robotStatusBtn.Click += new System.EventHandler(this.robotStatusBtn_Click_1);
            // 
            // ShowIncompJobsBtn
            // 
            this.ShowIncompJobsBtn.Location = new System.Drawing.Point(966, 97);
            this.ShowIncompJobsBtn.Name = "ShowIncompJobsBtn";
            this.ShowIncompJobsBtn.Size = new System.Drawing.Size(153, 58);
            this.ShowIncompJobsBtn.TabIndex = 82;
            this.ShowIncompJobsBtn.Text = "Show Incomplete Job Data";
            this.ShowIncompJobsBtn.UseVisualStyleBackColor = true;
            this.ShowIncompJobsBtn.Click += new System.EventHandler(this.ShowIncompJobsBtn_Click);
            // 
            // startJobBtn
            // 
            this.startJobBtn.Location = new System.Drawing.Point(725, 220);
            this.startJobBtn.Name = "startJobBtn";
            this.startJobBtn.Size = new System.Drawing.Size(153, 58);
            this.startJobBtn.TabIndex = 81;
            this.startJobBtn.Text = "Assign Job";
            this.startJobBtn.UseVisualStyleBackColor = true;
            this.startJobBtn.Click += new System.EventHandler(this.startJobBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(800, 180);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 20);
            this.label3.TabIndex = 80;
            this.label3.Text = "Job ID";
            // 
            // txtJobID
            // 
            this.txtJobID.Location = new System.Drawing.Point(725, 180);
            this.txtJobID.Name = "txtJobID";
            this.txtJobID.Size = new System.Drawing.Size(68, 26);
            this.txtJobID.TabIndex = 79;
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(278, 413);
            this.btnQuery.Margin = new System.Windows.Forms.Padding(2);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(181, 34);
            this.btnQuery.TabIndex = 77;
            this.btnQuery.Text = "Query";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(104, 380);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(520, 26);
            this.textBox2.TabIndex = 76;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(26, 12);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(688, 350);
            this.txtResult.TabIndex = 75;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(800, 52);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 20);
            this.label4.TabIndex = 74;
            this.label4.Text = "Weight (KG)";
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(725, 52);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(68, 26);
            this.txtWeight.TabIndex = 73;
            // 
            // btnStoreXml
            // 
            this.btnStoreXml.Location = new System.Drawing.Point(725, 97);
            this.btnStoreXml.Name = "btnStoreXml";
            this.btnStoreXml.Size = new System.Drawing.Size(153, 58);
            this.btnStoreXml.TabIndex = 72;
            this.btnStoreXml.Text = "Store Data";
            this.btnStoreXml.UseVisualStyleBackColor = true;
            this.btnStoreXml.Click += new System.EventHandler(this.btnStoreXml_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1058, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 20);
            this.label2.TabIndex = 71;
            this.label2.Text = "End Position (X,Y)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(798, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 20);
            this.label1.TabIndex = 70;
            this.label1.Text = "Start Position (X,Y)";
            // 
            // txtEndPos
            // 
            this.txtEndPos.Location = new System.Drawing.Point(978, 12);
            this.txtEndPos.Name = "txtEndPos";
            this.txtEndPos.Size = new System.Drawing.Size(67, 26);
            this.txtEndPos.TabIndex = 69;
            // 
            // txtStartpos
            // 
            this.txtStartpos.Location = new System.Drawing.Point(725, 10);
            this.txtStartpos.Name = "txtStartpos";
            this.txtStartpos.Size = new System.Drawing.Size(68, 26);
            this.txtStartpos.TabIndex = 68;
            // 
            // FurthestRob
            // 
            this.FurthestRob.Location = new System.Drawing.Point(32, 465);
            this.FurthestRob.Name = "FurthestRob";
            this.FurthestRob.Size = new System.Drawing.Size(147, 56);
            this.FurthestRob.TabIndex = 92;
            this.FurthestRob.Text = "Furthest Travelled Robot";
            this.FurthestRob.UseVisualStyleBackColor = true;
            this.FurthestRob.Click += new System.EventHandler(this.FurthestRob_Click);
            // 
            // MostAssignedRob
            // 
            this.MostAssignedRob.Location = new System.Drawing.Point(293, 465);
            this.MostAssignedRob.Name = "MostAssignedRob";
            this.MostAssignedRob.Size = new System.Drawing.Size(147, 56);
            this.MostAssignedRob.TabIndex = 93;
            this.MostAssignedRob.Text = "Most Assigned Robot";
            this.MostAssignedRob.UseVisualStyleBackColor = true;
            this.MostAssignedRob.Click += new System.EventHandler(this.MostAssignedRob_Click);
            // 
            // RobGoalPos
            // 
            this.RobGoalPos.Location = new System.Drawing.Point(541, 465);
            this.RobGoalPos.Name = "RobGoalPos";
            this.RobGoalPos.Size = new System.Drawing.Size(147, 56);
            this.RobGoalPos.TabIndex = 94;
            this.RobGoalPos.Text = "Robot Goal Positions";
            this.RobGoalPos.UseVisualStyleBackColor = true;
            this.RobGoalPos.Click += new System.EventHandler(this.RobGoalPos_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 584);
            this.Controls.Add(this.RobGoalPos);
            this.Controls.Add(this.MostAssignedRob);
            this.Controls.Add(this.FurthestRob);
            this.Controls.Add(this.nearestRobotBtn);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtNearestLoc);
            this.Controls.Add(this.calcDistBtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtRobB);
            this.Controls.Add(this.txtRobA);
            this.Controls.Add(this.robotStatusBtn);
            this.Controls.Add(this.ShowIncompJobsBtn);
            this.Controls.Add(this.startJobBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtJobID);
            this.Controls.Add(this.btnQuery);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.btnStoreXml);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEndPos);
            this.Controls.Add(this.txtStartpos);
            this.Name = "Form1";
            this.Text = "Robot Warehouse";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button nearestRobotBtn;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNearestLoc;
        private System.Windows.Forms.Button calcDistBtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRobB;
        private System.Windows.Forms.TextBox txtRobA;
        private System.Windows.Forms.Button robotStatusBtn;
        private System.Windows.Forms.Button ShowIncompJobsBtn;
        private System.Windows.Forms.Button startJobBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtJobID;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Button btnStoreXml;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEndPos;
        private System.Windows.Forms.TextBox txtStartpos;
        private System.Windows.Forms.Button FurthestRob;
        private System.Windows.Forms.Button MostAssignedRob;
        private System.Windows.Forms.Button RobGoalPos;
    }
}

