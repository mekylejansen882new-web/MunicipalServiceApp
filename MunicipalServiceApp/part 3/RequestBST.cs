using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    class RequestBST
    {
        public BSTNode Root;

        public void Insert(ServiceRequest request)
        {
            Root = InsertRec(Root, request);
        }

        private BSTNode InsertRec(BSTNode root, ServiceRequest request)
        {
            if (root == null)
                return new BSTNode(request);

            if (request.RequestId < root.Data.RequestId)
                root.Left = InsertRec(root.Left, request);
            else
                root.Right = InsertRec(root.Right, request);

            return root;
        }

        public ServiceRequest Search(int id)
        {
            return SearchRec(Root, id);
        }

        private ServiceRequest SearchRec(BSTNode root, int id)
        {
            if (root == null) return null;
            if (root.Data.RequestId == id) return root.Data;
            return id < root.Data.RequestId
                ? SearchRec(root.Left, id)
                : SearchRec(root.Right, id);
        }
    }

    class BSTNode
    {
        public ServiceRequest Data;
        public BSTNode Left, Right;

        public BSTNode(ServiceRequest data)
        {
            Data = data;
        }
        class RequestBST
        {
            public BSTNode Root;

            public void Insert(ServiceRequest request)
            {
                Root = InsertRec(Root, request);
            }

            private BSTNode InsertRec(BSTNode root, ServiceRequest request)
            {
                if (root == null)
                    return new BSTNode(request);

                if (request.RequestId < root.Data.RequestId)
                    root.Left = InsertRec(root.Left, request);
                else
                    root.Right = InsertRec(root.Right, request);

                return root;
            }

            public ServiceRequest Search(int id)
            {
                return SearchRec(Root, id);
            }

            private ServiceRequest SearchRec(BSTNode root, int id)
            {
                if (root == null) return null;
                if (root.Data.RequestId == id) return root.Data;
                return id < root.Data.RequestId
                    ? SearchRec(root.Left, id)
                    : SearchRec(root.Right, id);
            }

            Dictionary<string, List<string>> statusGraph =
    new Dictionary<string, List<string>>();
            private object lblStatus;

            void BuildGraph()
            {
                statusGraph["Reported"] = new List<string> { "Assigned" };
                statusGraph["Assigned"] = new List<string> { "In Progress" };
                statusGraph["In Progress"] = new List<string> { "Completed" };
            }
            void TraverseStatus(string start)
            {
                Queue<string> queue = new Queue<string>();
                queue.Enqueue(start);

                while (queue.Count > 0)
                {
                    string current = queue.Dequeue();
                    lblStatus += current + " → ";

                    foreach (var next in statusGraph[current])
                        queue.Enqueue(next);
                }
            }



        }
    }

}


