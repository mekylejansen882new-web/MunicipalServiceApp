using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServiceApp
{
    public partial class ReportIssuesForm : Form
    {
        List<Issue> issues = new List<Issue>();
        string attachedFilePath = "";
        public ReportIssuesForm()
        {
            InitializeComponent();
        }
        private void UpdateProgress()
        {
            int progress = 0;

            if (!string.IsNullOrWhiteSpace(txtLocation.Text)) progress += 25;
            if (cmdCategory.SelectedIndex != -1) progress += 25;
            if (!string.IsNullOrWhiteSpace(rtbDescription.Text)) progress += 25;
            if (!string.IsNullOrEmpty(attachedFilePath)) progress += 25;

            progressBar1.Value = progress;

            lblEngagement.Text = progress == 100
                ? "Ready to submit! Thank you for engaging."
                : "Please complete all fields.";
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void ReportIssuesForm_Load(object sender, EventArgs e)
        {

        }

        private void cmdCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProgress();

            cmdCategory.Items.Add("Sanitation");
            cmdCategory.Items.Add("Roads");
            cmdCategory.Items.Add("Water");
            cmdCategory.Items.Add("Electricity");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Issue issue = new Issue()
            {
                Location = txtLocation.Text,
                Category = cmdCategory.SelectedItem.ToString(),
                Description = rtbDescription.Text,
                AttachmentPath = attachedFilePath
            };

            issues.Add(issue);

            MessageBox.Show("Issue submitted successfully. Thank you for helping your community!");

            this.Close();
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "All Files|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                attachedFilePath = openFileDialog.FileName;
                MessageBox.Show("File attached successfully!");
            }
        }

        private void txtLocation_TextChanged(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void rtbDescription_TextChanged(object sender, EventArgs e)
        {
            UpdateProgress();
        }
    }
}