using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace TKCS
{
    // --- 1. STRONG SYNTAX TYPING WRAPPERS ---
    public record bgcolor(string Value);
    public record textcolor(string Value);
    public record text(string Value);
    public record onclick(Action Action);

    // --- 2. LAYOUT STRUCT FOR COORDS ---
    public struct Geometry
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public Geometry(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }

    // --- 3. ROOT MAIN WINDOW ENGINE ---
    public class Tk : Form
    {
        public Tk(text title, int width = 500, int height = 500)
        {
            this.Text = title.Value;
            this.Size = new Size(width, height);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void mainloop()
        {
            Application.Run(this);
        }
    }

    // --- 4. BUTTON WIDGET COMPONENT ---
    public class button : Button
    {
        public button(bgcolor bg, textcolor tc, onclick click, text txt, Geometry? geo = null)
        {
            this.Text = txt.Value;
            
            // Set layout bounds (uses default if geo parameter is omitted)
            var bounds = geo ?? new Geometry(20, 20, 160, 40);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);

            // Parse hex code strings securely into native color rendering engines
            if (!string.IsNullOrWhiteSpace(bg.Value)) 
                this.BackColor = ColorTranslator.FromHtml(bg.Value);
            
            if (!string.IsNullOrWhiteSpace(tc.Value)) 
                this.ForeColor = ColorTranslator.FromHtml(tc.Value);

            // Bind click handler execution routine
            this.Click += (sender, e) => click.Action();

            // Auto-inject element context into the top-most active window container
            Form.ActiveForm?.Controls.Add(this);
        }
    }

    // --- 5. LABEL WIDGET COMPONENT ---
    public class label : Label
    {
        public label(text txt, Geometry? geo = null)
        {
            this.Text = txt.Value;
            this.AutoSize = geo == null;
            
            var bounds = geo ?? new Geometry(20, 80, 200, 25);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            
            Form.ActiveForm?.Controls.Add(this);
        }
    }

    // --- 6. ENTRY INPUT FIELD COMPONENT ---
    public class entry : TextBox
    {
        public entry(text defaultTxt, Geometry? geo = null)
        {
            this.Text = defaultTxt.Value;
            
            var bounds = geo ?? new Geometry(20, 110, 200, 25);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            
            Form.ActiveForm?.Controls.Add(this);
        }
    }

    // --- 7. CHECKBUTTON CONTROL COMPONENT ---
    public class checkbutton : CheckBox
    {
        public checkbutton(text txt, Geometry? geo = null)
        {
            this.Text = txt.Value;
            
            var bounds = geo ?? new Geometry(20, 150, 200, 25);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            
            Form.ActiveForm?.Controls.Add(this);
        }

        public bool is_checked() => this.Checked;
    }

    // --- 8. LISTBOX WIDGET COMPONENT ---
    public class listbox : ListBox
    {
        public listbox(Geometry? geo = null)
        {
            var bounds = geo ?? new Geometry(240, 20, 150, 100);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            
            Form.ActiveForm?.Controls.Add(this);
        }

        public void insert(string item) => this.Items.Add(item);
    }

    // --- 9. SCALE CONTROL COMPONENT (SLIDER) ---
    public class scale : TrackBar
    {
        public scale(int min, int max, Geometry? geo = null)
        {
            this.Minimum = min;
            this.Maximum = max;
            
            var bounds = geo ?? new Geometry(240, 140, 150, 45);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            
            Form.ActiveForm?.Controls.Add(this);
        }
    }

    // --- 10. TEXT DISPLAY WIDGET COMPONENT ---
    public class text_widget : TextBox
    {
        public text_widget(Geometry? geo = null)
        {
            this.Multiline = true;
            this.ScrollBars = ScrollBars.Vertical;
            
            var bounds = geo ?? new Geometry(240, 200, 150, 100);
            this.Bounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            
            Form.ActiveForm?.Controls.Add(this);
        }
    }
}
