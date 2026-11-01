namespace ViewWinForms
{
    public partial class Form3 : Form
    {
        Dictionary<string, int> data;

        public Form3(Dictionary<string, int> histogram)
        {
            InitializeComponent();
            data = histogram;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (data.Count == 0)
            {
                g.DrawString("Нет данных", Font, Brushes.Gray, 20, 20);
                return;
            }

            int left = 40;
            int bottom = panel1.Height - 60;
            int top = 20;
            int plotHeight = bottom - top;
            int slot = (panel1.Width - left - 20) / data.Count;
            int barWidth = (int)(slot * 0.6);
            int max = data.Values.Max();

            g.DrawLine(Pens.Gray, left, top, left, bottom);
            g.DrawLine(Pens.Gray, left, bottom, panel1.Width - 20, bottom);

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(102, 143, 209)))
            using (Font f = new Font("Segoe UI", 8))
            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;

                int i = 0;
                foreach (var pair in data)
                {
                    int barHeight = (int)((double)pair.Value / max * (plotHeight - 10));
                    int x = left + i * slot + (slot - barWidth) / 2;
                    int y = bottom - barHeight;

                    g.FillRectangle(brush, x, y, barWidth, barHeight);
                    g.DrawString(pair.Value.ToString(), f, Brushes.Black, new RectangleF(left + i * slot, y - 16, slot, 14), center);
                    g.DrawString(pair.Key, f, Brushes.Black, new RectangleF(left + i * slot, bottom + 4, slot, 40), center);
                    i++;
                }
            }
        }
    }
}
