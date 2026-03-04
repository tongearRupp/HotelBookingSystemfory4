using System.Windows.Forms;

namespace HotelBookingSystem.UI.Theme
{
    public static class Placeholder
    {
        private class State
        {
            public string Placeholder;
            public bool IsPassword;
            public bool Attached;
        }

        public static void Attach(TextBox tb, string placeholder, bool isPassword = false)
        {
            var st = tb.Tag as State;
            if (st == null)
            {
                st = new State();
                tb.Tag = st;
            }

            st.Placeholder = placeholder;
            st.IsPassword = isPassword;

            if (!st.Attached)
            {
                st.Attached = true;

                tb.GotFocus += (_, __) =>
                {
                    if (IsHint(tb)) ClearHint(tb);
                };

                tb.LostFocus += (_, __) =>
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                        ShowHint(tb);
                };

                tb.MouseDown += (_, __) =>
                {
                    if (IsHint(tb)) ClearHint(tb);
                };
            }

            ShowHint(tb);
        }

        public static void Reset(TextBox tb)
        {
            ShowHint(tb);
        }

        public static string Value(TextBox tb)
        {
            if (IsHint(tb)) return "";
            return (tb.Text ?? "").Trim();
        }

        private static bool IsHint(TextBox tb)
        {
            var st = tb.Tag as State;
            if (st == null) return false;
            return tb.ForeColor == UiStyle.Muted && tb.Text == st.Placeholder;
        }

        private static void ShowHint(TextBox tb)
        {
            var st = tb.Tag as State;
            if (st == null) return;

            tb.ForeColor = UiStyle.Muted;
            tb.Text = st.Placeholder;
            tb.SelectionStart = 0;
            tb.SelectionLength = 0;
            if (st.IsPassword) tb.UseSystemPasswordChar = false;
        }

        private static void ClearHint(TextBox tb)
        {
            var st = tb.Tag as State;
            if (st == null) return;

            tb.ForeColor = UiStyle.Text;
            tb.Text = "";
            if (st.IsPassword) tb.UseSystemPasswordChar = true;
        }
    }
}