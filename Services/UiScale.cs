using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace Brainrot.Services
{

    public static class UiScale
    {
        private sealed class ScaleState
        {
            public Size DesignSize = Size.Empty;
            public bool Applied;
            public double Factor = 1.0;
        }

        private static readonly ConditionalWeakTable<Form, ScaleState> _states =
            new ConditionalWeakTable<Form, ScaleState>();

        public static void CaptureDesignSize(Form form)
        {
            if (form == null) return;
            ScaleState st = _states.GetOrCreateValue(form);
            if (st.DesignSize == Size.Empty) st.DesignSize = form.ClientSize;
        }

        public static void ApplyOnce(Form form)
        {
            if (form == null) return;
            ScaleState st = _states.GetOrCreateValue(form);
            if (st.Applied) return;
            st.Applied = true;

            if (st.DesignSize == Size.Empty) st.DesignSize = form.ClientSize;
            if (st.DesignSize.Width <= 0 || st.DesignSize.Height <= 0) return;

            double factor = ComputeTargetFactor(form, st);

            if (Math.Abs(factor - 1.0) <= 0.03) { st.Factor = 1.0; return; }
            st.Factor = factor;

            InputWrap.SuspendSync = true;
            try
            {
                form.AutoScaleMode = AutoScaleMode.Font;
                Font old = form.Font ?? Control.DefaultFont;
                form.Font = new Font(old.FontFamily, (float)(old.Size * factor), old.Style);
                form.PerformAutoScale();
                ScaleGridRows(form.Controls, factor);
            }
            finally { InputWrap.SuspendSync = false; }
            form.PerformLayout();
        }

        private static double ComputeTargetFactor(Form form, ScaleState st)
        {
            Size design = st.DesignSize;
            Size actual = form.ClientSize;
            if (form.Dock != DockStyle.Fill && form.Parent != null)
                actual = form.Parent.ClientSize;
            if (actual.Width <= 0 || actual.Height <= 0) return st.Factor;
            double factor = Math.Min(
                (double)actual.Width / design.Width,
                (double)actual.Height / design.Height);
            return Math.Max(0.6, Math.Min(1.8, factor));
        }

        public static void ApplyDynamic(Form form)
        {
            if (form == null) return;
            ScaleState st = _states.GetOrCreateValue(form);
            if (!st.Applied) { ApplyOnce(form); return; }
            if (st.DesignSize.Width <= 0 || st.DesignSize.Height <= 0) return;

            double target = ComputeTargetFactor(form, st);
            if (Math.Abs(target - st.Factor) < 0.03) return;
            double ratio = target / st.Factor;
            st.Factor = target;

            InputWrap.SuspendSync = true;
            try
            {
                form.Scale(new SizeF((float)ratio, (float)ratio));
                ScaleGridRowsRatio(form.Controls, ratio);
            }
            finally { InputWrap.SuspendSync = false; }
            form.PerformLayout();
        }

        private static void ScaleGridRowsRatio(Control.ControlCollection controls, double ratio)
        {
            foreach (Control c in controls)
            {
                if (c is DataGridView grid)
                {
                    grid.RowTemplate.Height = Math.Max(16,
                        (int)Math.Round(grid.RowTemplate.Height * ratio));
                    grid.ColumnHeadersHeight = Math.Max(18,
                        (int)Math.Round(grid.ColumnHeadersHeight * ratio));
                }
                if (c.HasChildren) ScaleGridRowsRatio(c.Controls, ratio);
            }
        }

        public static float FactorOf(Form form)
        {
            if (form == null) return 1.0f;
            ScaleState st;
            return _states.TryGetValue(form, out st) ? (float)st.Factor : 1.0f;
        }

        private static void ScaleGridRows(Control.ControlCollection controls, double factor)
        {
            foreach (Control c in controls)
            {
                if (c is DataGridView grid)
                {
                    grid.RowTemplate.Height = Math.Max(22,
                        (int)Math.Round(grid.RowTemplate.Height * factor));
                    grid.ColumnHeadersHeight = Math.Max(24,
                        (int)Math.Round(grid.ColumnHeadersHeight * factor));
                }
                if (c.HasChildren) ScaleGridRows(c.Controls, factor);
            }
        }
    }
}