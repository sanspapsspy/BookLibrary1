
using System.Drawing;

namespace BookLibrary1
{
    public static class ThemeManager
    {
        public static bool IsDark => true;

        public static Color Background =>
            Color.FromArgb(18, 28, 43);

        public static Color PanelBackground =>
            Color.FromArgb(29, 43, 62);

        public static Color SidebarBackground =>
            Color.FromArgb(12, 21, 35);

        public static Color TextColor =>
            Color.FromArgb(235, 240, 248);

        public static Color SecondaryText =>
            Color.FromArgb(155, 173, 195);

        public static Color ButtonColor =>
            Color.FromArgb(43, 91, 145);

        public static Color BorderColor =>
            Color.FromArgb(55, 75, 100);
    }
}
