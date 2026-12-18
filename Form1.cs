using System;
using System.Drawing;
using System.Windows.Forms;

namespace Durs
{
    public partial class Form1 : Form
    {
        Graphics g;
        Pen p;

        private void Form1_Load(object sender, EventArgs e)
        {
            g = this.panel1.CreateGraphics();
            p = new Pen(Color.Black, 1);
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            g.Clear(Color.White);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            g.DrawRectangle(p, new Rectangle(20, 20, panel1.Width - 40, panel1.Height - 40));
        }
        private void button3_Click(object sender, EventArgs e)
        {
            g.DrawEllipse(p, new Rectangle(20, 20, panel1.Width - 40, panel1.Height - 40));
        }
        private void button4_Click(object sender, EventArgs e)
        {
            g.DrawLine(p, new Point(20, 20), new Point(panel1.Width - 20, panel1.Height - 20));
        }
        private void button5_Click(object sender, EventArgs e)
        {
            g.DrawPie(p, new Rectangle(20, 20, panel1.Width - 40, panel1.Height - 40), 0, 60);
            g.DrawPie(p, new Rectangle(20, 20, panel1.Width - 40, panel1.Height - 40), 90, 120);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Point[] pts = {new Point(20,60),
                   new Point(320,60),
                   new Point(320,30),
                   new Point(380,80),
                   new Point(320,130),
                   new Point(320,100),
                   new Point(20,100)
    };
            g.DrawPolygon(p, pts);
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Point[] pts = {new Point(20,60),
                   new Point(320,60),
                   new Point(320,30),
                   new Point(380,80),
                   new Point(320,130),
                   new Point(320,100),
                   new Point(20,100)
                          };
            g.DrawCurve(p, pts);
        }
    }
}