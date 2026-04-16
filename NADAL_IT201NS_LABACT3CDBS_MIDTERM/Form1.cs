using System;
using System.Globalization;
using System.Windows.Forms;

namespace NADAL_IT201NS_LABACT3CDBS_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeCustomState();
        }

        private void InitializeCustomState()
        {
            
            comboUrgency.Items.AddRange(new[] { "Low", "Medium", "High" });
            comboRisk.Items.AddRange(new[] { "Low", "Medium", "High" });
            numericImportance.Minimum = 1;
            numericImportance.Maximum = 10;
            numericImportance.Value = 5;
            comboUrgency.SelectedIndex = 0;
            comboRisk.SelectedIndex = 0;
        }

        
        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double tmp;
            return double.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out tmp);
        }

        
        private string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost)
                return "Affordable";

            double ratio = budget / cost;
            if (ratio >= 0.7)
                return "Not Affordable";

            return "Critical";
        }

        
        private int UrgencyWeight(string urgency)
        {
            switch (urgency)
            {
                case "Low":
                    return 1;
                case "Medium":
                    return 2;
                case "High":
                    return 3;
                default:
                    return 1;
            }
        }

        
        private int ComputePriority(int importance, string urgency)
        {
            int weight = UrgencyWeight(urgency);
            return importance * weight;
        }

        
        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low":
                    return "Safe";
                case "Medium":
                    return "Moderate";
                case "High":
                    return "High Risk";
                default:
                    return "Moderate";
            }
        }

        
        private string GenerateDecision(string affordability, int priorityScore, string riskEvaluation)
        {
            
            if (affordability == "Critical")
                return "Not Recommended";

            
            if (affordability == "Affordable" && priorityScore >= 20 && riskEvaluation == "Safe")
                return "Proceed Immediately";

            
            if (affordability == "Affordable" && priorityScore >= 15)
            {
                if (riskEvaluation == "High Risk")
                    return "Proceed with Caution";
                return "Proceed Immediately";
            }

            
            if (affordability == "Not Affordable" && priorityScore >= 20 && riskEvaluation == "Safe")
                return "Proceed with Caution";

            
            if (affordability == "Not Affordable")
                return "Delay Decision";

            
            return "Delay Decision";
        }

        
        private string GenerateExplanation(string affordability, int priorityScore, string riskEvaluation, string decision)
        {
            string explanation = $"Affordability indicates: {affordability}. Priority score is {priorityScore}. Risk evaluation: {riskEvaluation}. ";

            switch (decision)
            {
                case "Proceed Immediately":
                    explanation += "Conditions are favorable: you can move forward now.";
                    break;
                case "Proceed with Caution":
                    explanation += "Consider mitigation steps for identified risks or refine budget before proceeding.";
                    break;
                case "Delay Decision":
                    explanation += "Consider improving affordability or reducing urgency; gather more information.";
                    break;
                case "Not Recommended":
                    explanation += "Current finances or risk level make this decision inadvisable now.";
                    break;
                default:
                    explanation += "Re-evaluate inputs and priorities before deciding.";
                    break;
            }

            return explanation;
        }

        
        private void DisplayResult(string affordability, int priorityScore, string riskEvaluation, string decision, string explanation)
        {
            lblAffordabilityResult.Text = affordability;
            lblPriorityScore.Text = priorityScore.ToString();
            lblRiskLevel.Text = riskEvaluation;
            lblDecision.Text = decision;
            txtExplanation.Text = explanation;
        }

        
        private void ResetForm()
        {
            txtBudget.Text = "";
            txtCost.Text = "";
            comboUrgency.SelectedIndex = 0;
            comboRisk.SelectedIndex = 0;
            numericImportance.Value = 5;
            lblAffordabilityResult.Text = "-";
            lblPriorityScore.Text = "-";
            lblRiskLevel.Text = "-";
            lblDecision.Text = "-";
            txtExplanation.Text = "";
        }

        
        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text))
            {
                MessageBox.Show("Please enter both Budget and Estimated Cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Budget and Estimated Cost must be numeric values.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double budget = double.Parse(txtBudget.Text, CultureInfo.InvariantCulture);
            double cost = double.Parse(txtCost.Text, CultureInfo.InvariantCulture);
            string urgency = comboUrgency.SelectedItem?.ToString() ?? "Low";
            string risk = comboRisk.SelectedItem?.ToString() ?? "Low";
            int importance = (int)numericImportance.Value;

            
            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string riskEval = EvaluateRisk(risk);

            string decision = GenerateDecision(affordability, priorityScore, riskEval);
            string explanation = GenerateExplanation(affordability, priorityScore, riskEval, decision);

            DisplayResult(affordability, priorityScore, riskEval, decision, explanation);
        }

        
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
