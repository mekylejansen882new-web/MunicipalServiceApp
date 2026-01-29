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
    public partial class ServiceStatusForm : Form
    {
        
        private RequestBST bst = new RequestBST();

        
        private Dictionary<string, List<string>> statusGraph =
            new Dictionary<string, List<string>>();
        private object txtRequestId;

        public ServiceStatusForm()
        {
            InitializeComponent();
        }

        private void ServiceStatusForm_Load(object sender, EventArgs e)
        {
            BuildStatusGraph();
            LoadSampleRequests();
        }

        
        private void LoadSampleRequests()
        {
            bst.Insert(new ServiceRequest
            {
                RequestId = 1001,
                Location = "Main Road",
                Category = "Water",
                Status = "Reported",
                Priority = 1
            });

            bst.Insert(new ServiceRequest
            {
                RequestId = 1002,
                Location = "Park Street",
                Category = "Electricity",
                Status = "In Progress",
                Priority = 0
            });

            bst.Insert(new ServiceRequest
            {
                RequestId = 1003,
                Location = "Market Square",
                Category = "Sanitation",
                Status = "Assigned",
                Priority = 2
            });
        }

        // BUILD STATUS GRAPH
        private void BuildStatusGraph()
        {
            statusGraph["Reported"] = new List<string> { "Assigned" };
            statusGraph["Assigned"] = new List<string> { "In Progress" };
            statusGraph["In Progress"] = new List<string> { "Completed" };
            statusGraph["Completed"] = new List<string>();
        }

        // BUTTON CLICK
        private void btnTrack_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtRequestID.Text, out id))
            {
                MessageBox.Show("Please enter a valid numeric Request ID.");
                return;
            }
            {
                MessageBox.Show("Please enter a valid numeric Request ID");
                return;
            }

            ServiceRequest req = bst.Search(id);

            if (req != null)
            {
                lblStatus.Text = $"Current Status: {req.Status}";
                TraverseStatus(req.Status);
            }
            else
            {
                MessageBox.Show("Request not found");
            }
        }

        // GRAPH TRAVERSAL (BFS)
        private void TraverseStatus(string startStatus)
        {
            Queue<string> queue = new Queue<string>();
            queue.Enqueue(startStatus);

            lblStatus.Text += "\nProgress Path: ";

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                lblStatus.Text += current;

                foreach (var next in statusGraph[current])
                {
                    lblStatus.Text += " → ";
                    queue.Enqueue(next);
                }
            }
        }
    }
}
