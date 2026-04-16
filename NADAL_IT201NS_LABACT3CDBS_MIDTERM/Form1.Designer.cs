using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NADAL_IT201NS_LABACT3CDBS_MIDTERM
{
    partial class Form1
    {
        private IContainer components = null;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBudget;
        private TextBox txtCost;
        private ComboBox comboUrgency;
        private ComboBox comboRisk;
        private NumericUpDown numericImportance;
        private Button btnEvaluate;
        private Button btnReset;
        private Label labelAfford;
        private Label labelPriority;
        private Label labelRisk;
        private Label labelDecision;
        private Label lblAffordabilityResult;
        private Label lblPriorityScore;
        private Label lblRiskLevel;
        private Label lblDecision;
        private TextBox txtExplanation;
        private Label labelExplanation;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new Container();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txtBudget = new TextBox();
            this.txtCost = new TextBox();
            this.comboUrgency = new ComboBox();
            this.comboRisk = new ComboBox();
            this.numericImportance = new NumericUpDown();
            this.btnEvaluate = new Button();
            this.btnReset = new Button();
            this.labelAfford = new Label();
            this.labelPriority = new Label();
            this.labelRisk = new Label();
            this.labelDecision = new Label();
            this.lblAffordabilityResult = new Label();
            this.lblPriorityScore = new Label();
            this.lblRiskLevel = new Label();
            this.lblDecision = new Label();
            this.txtExplanation = new TextBox();
            this.labelExplanation = new Label();
            ((ISupportInitialize)(this.numericImportance)).BeginInit();
            this.SuspendLayout();
            
            this.ClientSize = new Size(720, 420);
            this.Text = "Life Decision Support System";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            
            this.label1.AutoSize = true;
            this.label1.Location = new Point(24, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(42, 15);
            this.label1.Text = "Budget:";
            
            this.txtBudget.Location = new Point(140, 16);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new Size(200, 23);
            
            this.label2.AutoSize = true;
            this.label2.Location = new Point(24, 56);
            this.label2.Name = "label2";
            this.label2.Size = new Size(84, 15);
            this.label2.Text = "Estimated Cost:";
            
            this.txtCost.Location = new Point(140, 52);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new Size(200, 23);
            
            this.label3.AutoSize = true;
            this.label3.Location = new Point(24, 94);
            this.label3.Name = "label3";
            this.label3.Size = new Size(49, 15);
            this.label3.Text = "Urgency:";
            
            this.comboUrgency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboUrgency.Location = new Point(140, 90);
            this.comboUrgency.Name = "comboUrgency";
            this.comboUrgency.Size = new Size(200, 23);
            
            this.label4.AutoSize = true;
            this.label4.Location = new Point(24, 132);
            this.label4.Name = "label4";
            this.label4.Size = new Size(64, 15);
            this.label4.Text = "Importance:";
           
            this.numericImportance.Location = new Point(140, 128);
            this.numericImportance.Name = "numericImportance";
            this.numericImportance.Size = new Size(120, 23);
            
            this.label5.AutoSize = true;
            this.label5.Location = new Point(24, 170);
            this.label5.Name = "label5";
            this.label5.Size = new Size(31, 15);
            this.label5.Text = "Risk:";
             
            this.comboRisk.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboRisk.Location = new Point(140, 166);
            this.comboRisk.Name = "comboRisk";
            this.comboRisk.Size = new Size(200, 23);
           
            this.btnEvaluate.Location = new Point(140, 208);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new Size(95, 30);
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            
            this.btnReset.Location = new Point(245, 208);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(95, 30);
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            
            this.labelAfford.AutoSize = true;
            this.labelAfford.Location = new Point(400, 20);
            this.labelAfford.Name = "labelAfford";
            this.labelAfford.Size = new Size(76, 15);
            this.labelAfford.Text = "Affordability:";
            
            this.lblAffordabilityResult.AutoSize = true;
            this.lblAffordabilityResult.Location = new Point(520, 20);
            this.lblAffordabilityResult.Name = "lblAffordabilityResult";
            this.lblAffordabilityResult.Size = new Size(12, 15);
            this.lblAffordabilityResult.Text = "-";
            
            this.labelPriority.AutoSize = true;
            this.labelPriority.Location = new Point(400, 56);
            this.labelPriority.Name = "labelPriority";
            this.labelPriority.Size = new Size(78, 15);
            this.labelPriority.Text = "Priority Score:";
            
            this.lblPriorityScore.AutoSize = true;
            this.lblPriorityScore.Location = new Point(520, 56);
            this.lblPriorityScore.Name = "lblPriorityScore";
            this.lblPriorityScore.Size = new Size(12, 15);
            this.lblPriorityScore.Text = "-";
            
            this.labelRisk.AutoSize = true;
            this.labelRisk.Location = new Point(400, 92);
            this.labelRisk.Name = "labelRisk";
            this.labelRisk.Size = new Size(67, 15);
            this.labelRisk.Text = "Risk Level:";
            
            this.lblRiskLevel.AutoSize = true;
            this.lblRiskLevel.Location = new Point(520, 92);
            this.lblRiskLevel.Name = "lblRiskLevel";
            this.lblRiskLevel.Size = new Size(12, 15);
            this.lblRiskLevel.Text = "-";
            
            this.labelDecision.AutoSize = true;
            this.labelDecision.Location = new Point(400, 128);
            this.labelDecision.Name = "labelDecision";
            this.labelDecision.Size = new Size(85, 15);
            this.labelDecision.Text = "Final Decision:";
            
            this.lblDecision.AutoSize = true;
            this.lblDecision.Location = new Point(520, 128);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new Size(12, 15);
            this.lblDecision.Text = "-";
            
            this.labelExplanation.AutoSize = true;
            this.labelExplanation.Location = new Point(24, 260);
            this.labelExplanation.Name = "labelExplanation";
            this.labelExplanation.Size = new Size(71, 15);
            this.labelExplanation.Text = "Explanation:";
          
            this.txtExplanation.Location = new Point(24, 285);
            this.txtExplanation.Multiline = true;
            this.txtExplanation.Name = "txtExplanation";
            this.txtExplanation.ReadOnly = true;
            this.txtExplanation.Size = new Size(676, 120);
            this.txtExplanation.ScrollBars = ScrollBars.Vertical;
            
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboUrgency);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numericImportance);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboRisk);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.labelAfford);
            this.Controls.Add(this.lblAffordabilityResult);
            this.Controls.Add(this.labelPriority);
            this.Controls.Add(this.lblPriorityScore);
            this.Controls.Add(this.labelRisk);
            this.Controls.Add(this.lblRiskLevel);
            this.Controls.Add(this.labelDecision);
            this.Controls.Add(this.lblDecision);
            this.Controls.Add(this.labelExplanation);
            this.Controls.Add(this.txtExplanation);

            ((ISupportInitialize)(this.numericImportance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

