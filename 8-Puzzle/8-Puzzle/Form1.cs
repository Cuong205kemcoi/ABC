using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _8_Puzzle
{
    public partial class Form1 : Form
    {
        int[,] state = new int[3, 3];
        Point emptyPos;
        Button[,] btn = new Button[3, 3];
        Random rd = new Random();
        int limit = 100000000;
        public Form1()
        {
            InitializeComponent();

            btn[0, 0] = button1;
            btn[0, 1] = button5;
            btn[0, 2] = button2;

            btn[1, 0] = button3;
            btn[1, 1] = button6;
            btn[1, 2] = button8;

            btn[2, 0] = button4;
            btn[2, 1] = button7;
            btn[2, 2] = button9;

            InitState();
            UpdateUI();
        }

        // ================= INIT =================
        void InitState()
        {
            int k = 1;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (k <= 8)
                        state[i, j] = k++;
                    else
                    {
                        state[i, j] = 0;
                        emptyPos = new Point(i, j);
                    }
                }
            }
        }

        // ================= UI =================
        void UpdateUI()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    btn[i, j].Text = state[i, j] == 0 ? "" : state[i, j].ToString();
                }
            }
        }

        // ================= MOVE =================
        void Move(int x, int y)
        {
            int ex = emptyPos.X;
            int ey = emptyPos.Y;

            if (Math.Abs(ex - x) + Math.Abs(ey - y) == 1)
            {
                state[ex, ey] = state[x, y];
                state[x, y] = 0;

                emptyPos = new Point(x, y);
                UpdateUI();
            }
        }

        // ================= HEURISTIC =================
        int Heuristic(int[,] s)
        {
            int sum = 0;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int val = s[i, j];
                    if (val == 0) continue;

                    int tx = (val - 1) / 3;
                    int ty = (val - 1) % 3;

                    sum += Math.Abs(i - tx) + Math.Abs(j - ty);
                }
            }

            return sum;
        }

        // ================= KEY =================
        string ToKey(int[,] s)
        {
            string k = "";
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    k += s[i, j] + ",";
            return k;
        }
        void SyncEmptyPos()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (state[i, j] == 0)
                    {
                        emptyPos = new Point(i, j);
                        return;
                    }
                }
            }
        }
        // ================= NEXT STATES =================
        List<int[,]> GetNext(int[,] s)
        {
            List<int[,]> list = new List<int[,]>();

            int x = 0, y = 0;

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (s[i, j] == 0) { x = i; y = j; }

            int[,] d = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

            for (int i = 0; i < 4; i++)
            {
                int nx = x + d[i, 0];
                int ny = y + d[i, 1];

                if (nx >= 0 && nx < 3 && ny >= 0 && ny < 3)
                {
                    int[,] temp = (int[,])s.Clone();
                    temp[x, y] = temp[nx, ny];
                    temp[nx, ny] = 0;
                    list.Add(temp);
                }
            }

            return list;
        }

        // ================= TRACE =================
        List<int[,]> Trace(Node node)
        {
            List<int[,]> path = new List<int[,]>();

            while (node != null)
            {
                path.Add(node.state);
                node = node.parent;
            }

            path.Reverse();
            return path;
        }

        // ================= A* =================
        List<int[,]> AStar(int[,] start)
        {
            PriorityQueue<Node, int> pq = new PriorityQueue<Node, int>();
            HashSet<string> visited = new HashSet<string>();

            Node root = new Node(start);
            root.g = 0;
            root.h = Heuristic(start);

            pq.Enqueue(root, root.g + root.h);

            while (pq.Count > 0)
            {
                Node cur = pq.Dequeue();

                string key = ToKey(cur.state);
                if (visited.Contains(key)) continue;
                visited.Add(key);

                if (Heuristic(cur.state) == 0)
                    return Trace(cur);

                foreach (var next in GetNext(cur.state))
                {
                    string nk = ToKey(next);
                    if (visited.Contains(nk)) continue;
                    visited.Add(key);
                    Node child = new Node(next);
                    child.parent = cur;
                    child.g = cur.g + 1;
                    child.h = Heuristic(next);

                    pq.Enqueue(child, child.g + child.h);
                }
            }

            return null;
        }
        bool IsGoal(int[,] s)
        {
            int k = 1;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (i == 2 && j == 2) return s[i, j] == 0;

                    if (s[i, j] != k++) return false;
                }
            }
            return true;
        }
        List<int[,]> BFS(int[,] start)
        {
            Queue<Node> q = new Queue<Node>();
            HashSet<string> visited = new HashSet<string>();
            if (visited.Count > limit) return null;
            Node root = new Node(start);
            q.Enqueue(root);
            visited.Add(ToKey(start));

            while (q.Count > 0)
            {
                Node cur = q.Dequeue();

                if (IsGoal(cur.state))
                    return Trace(cur);

                foreach (var next in GetNext(cur.state))
                {
                    string key = ToKey(next);
                    if (visited.Contains(key)) continue;
                    visited.Add(key);
                    Node child = new Node(next);
                    child.parent = cur;
                    q.Enqueue(child);
                }
            }

            return null;
        }
        List<int[,]> DFS(int[,] start)
        {
            Stack<Node> st = new Stack<Node>();
            HashSet<string> visited = new HashSet<string>();

            Node root = new Node(start);
            st.Push(root);

            while (st.Count > 0)
            {
                if (visited.Count > limit) return null;
                Node cur = st.Pop();

                string key = ToKey(cur.state);
                if (visited.Contains(key)) continue;
                visited.Add(key);

                if (IsGoal(cur.state))
                    return Trace(cur);

                foreach (var next in GetNext(cur.state))
                {
                    string nk = ToKey(next);
                    if (visited.Contains(nk)) continue;
                    Node child = new Node(next);
                    child.parent = cur;

                    st.Push(child);
                }
            }

            return null;
        }
        List<int[,]> Greedy(int[,] start)
        {
            PriorityQueue<Node, int> pq = new PriorityQueue<Node, int>();
            HashSet<string> visited = new HashSet<string>();

            Node root = new Node(start);
            root.h = Heuristic(start);

            pq.Enqueue(root, root.h);

            while (pq.Count > 0)
            {
                if (visited.Count > limit) return null;
                Node cur = pq.Dequeue();

                string key = ToKey(cur.state);
                if (visited.Contains(key)) continue;
                visited.Add(key);

                if (IsGoal(cur.state))
                    return Trace(cur);

                foreach (var next in GetNext(cur.state))
                {
                    string nk = ToKey(next);
                    if (visited.Contains(nk)) continue;

                    Node child = new Node(next);
                    child.parent = cur;
                    child.h = Heuristic(next);

                    pq.Enqueue(child, child.h);
                }
            }

            return null;
        }

        // ================= SHUFFLE =================
        private void button10_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 100; i++)
            {
                int x = emptyPos.X;
                int y = emptyPos.Y;

                List<Point> moves = new List<Point>();

                if (x > 0) moves.Add(new Point(x - 1, y));
                if (x < 2) moves.Add(new Point(x + 1, y));
                if (y > 0) moves.Add(new Point(x, y - 1));
                if (y < 2) moves.Add(new Point(x, y + 1));

                Point next = moves[rd.Next(moves.Count)];
                Move(next.X, next.Y);
            }
        }

        // ================= BUTTON MOVE =================
        private void button1_Click(object sender, EventArgs e) => Move(0, 0);
        private void button5_Click(object sender, EventArgs e) => Move(0, 1);
        private void button2_Click(object sender, EventArgs e) => Move(0, 2);

        private void button3_Click(object sender, EventArgs e) => Move(1, 0);
        private void button6_Click(object sender, EventArgs e) => Move(1, 1);
        private void button8_Click(object sender, EventArgs e) => Move(1, 2);

        private void button4_Click(object sender, EventArgs e) => Move(2, 0);
        private void button7_Click(object sender, EventArgs e) => Move(2, 1);
        private void button9_Click(object sender, EventArgs e) => Move(2, 2);

        // ================= A* BUTTON =================


        private async void button14_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            Status.Text = "Status: Đang tính toán..."; // Báo máy đang nghĩ
            Steps.Text = "Steps: 0";
            var path = Greedy(state);
            if (path == null)
            {
                Status.Text = "Status: Không tìm thấy đường!";
                return;
            }
            Status.Text = "Status: Đang tự giải...";
            int count = 0;
            foreach (var s in path)
            {
                state = s;
                count++;
                Steps.Text = $"Steps: {count - 1}";
                UpdateUI();
                await Task.Delay(200);
            }
            Status.Text = "Status: Đã hoàn thành!";
            SyncEmptyPos();
            this.Enabled = true;
        }

        private async void button11_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            Status.Text = "Status: Đang tính toán..."; // Báo máy đang nghĩ
            Steps.Text = "Steps: 0";
            var path = BFS(state);
            if (path == null)
            {
                Status.Text = "Status: Không tìm thấy đường!";
                return;
            }
            Status.Text = "Status: Đang tự giải...";
            int count = 0;
            foreach (var s in path)
            {
                state = s;
                count++;
                Steps.Text = $"Steps: {count - 1}";
                UpdateUI();
                await Task.Delay(200);
            }
            Status.Text = "Status: Đã hoàn thành!";
            SyncEmptyPos();
            this.Enabled = true;
        }

        private async void button12_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            Status.Text = "Status: Đang tính toán..."; // Báo máy đang nghĩ
            Steps.Text = "Steps: 0";
            var path = DFS(state);
            if (path == null)
            {
                Status.Text = "Status: Không tìm thấy đường!";
                return;
            }
            Status.Text = "Status: Đang tự giải...";
            int count = 0;

            foreach (var s in path)
            {
                state = s;
                count++;
                Steps.Text = $"Steps: {count - 1}";
                UpdateUI();
                await Task.Delay(200);
            }
            Status.Text = "Status: Đã hoàn thành!";
            SyncEmptyPos();
            this.Enabled = true;
        }

        private async void button13_Click_1(object sender, EventArgs e)
        {
            this.Enabled = false;
            Status.Text = "Status: Đang tính toán..."; // Báo máy đang nghĩ
            Steps.Text = "Steps: 0";
            var path = AStar(state);
            if (path == null)
            {
                Status.Text = "Status: Không tìm thấy đường!";
                return;
            }
            Status.Text = "Status: Đang tự giải...";
            int count = 0;

            foreach (var s in path)
            {
                state = s;
                count++;
                Steps.Text = $"Steps: {count - 1}";
                UpdateUI();
                await Task.Delay(200);
            }
            Status.Text = "Status: Đã hoàn thành!";
            SyncEmptyPos();
            this.Enabled = true;
        }

        private void Steps_Click(object sender, EventArgs e)
        {

        }
    }

    // ================= NODE =================
    class Node
    {
        public int[,] state;
        public Node parent;
        public int g, h;

        public Node(int[,] s)
        {
            state = (int[,])s.Clone();
        }
    }
}