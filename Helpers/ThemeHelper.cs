namespace TP_1_PROGRAMACION_II.Helpers
{
    public static class ThemeHelper
    {
        // 🎨 PALETA DE COLORES MODERNA
        public static class Colors
        {
            // Colores primarios (más modernos)
            public static readonly Color Primary = Color.FromArgb(79, 172, 254);      // Azul moderno
            public static readonly Color Secondary = Color.FromArgb(67, 56, 202);     // Púrpura
            public static readonly Color Success = Color.FromArgb(16, 185, 129);      // Verde esmeralda
            public static readonly Color Warning = Color.FromArgb(245, 158, 11);      // Ámbar
            public static readonly Color Danger = Color.FromArgb(239, 68, 68);        // Rojo coral
            public static readonly Color Info = Color.FromArgb(59, 130, 246);         // Azul info

            // Colores de fondo
            public static readonly Color Background = Color.FromArgb(248, 250, 252);  // Gris muy claro
            public static readonly Color Surface = Color.White;
            public static readonly Color Card = Color.FromArgb(255, 255, 255);

            // Colores de texto
            public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);    // Casi negro
            public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139); // Gris medio
            public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);   // Gris claro

            // Bordes y divisores
            public static readonly Color Border = Color.FromArgb(226, 232, 240);
            public static readonly Color Divider = Color.FromArgb(241, 245, 249);

            // Estados hover/focus
            public static readonly Color PrimaryHover = Color.FromArgb(59, 130, 246);
            public static readonly Color SuccessHover = Color.FromArgb(5, 150, 105);
            public static readonly Color DangerHover = Color.FromArgb(220, 38, 38);
        }

        // 📝 FUENTES MODERNAS (CORREGIDAS)
        public static class Fonts
        {
            public static readonly Font TitleLarge = new("Segoe UI", 24F, FontStyle.Bold);
            public static readonly Font TitleMedium = new("Segoe UI", 18F, FontStyle.Bold);
            public static readonly Font TitleSmall = new("Segoe UI", 14F, FontStyle.Bold);
            public static readonly Font BodyLarge = new("Segoe UI", 12F, FontStyle.Regular);
            public static readonly Font BodyMedium = new("Segoe UI", 10F, FontStyle.Regular);
            public static readonly Font BodySmall = new("Segoe UI", 9F, FontStyle.Regular);
            public static readonly Font Caption = new("Segoe UI", 8F, FontStyle.Regular);
            // ✅ CORREGIDO: FontStyle.Medium no existe, usar Regular
            public static readonly Font ButtonText = new("Segoe UI", 11F, FontStyle.Regular);
        }

        // 📏 ESPACIADO CONSISTENTE
        public static class Spacing
        {
            public const int XSmall = 4;
            public const int Small = 8;
            public const int Medium = 16;
            public const int Large = 24;
            public const int XLarge = 32;
            public const int XXLarge = 48;
        }

        // 🔘 CONFIGURACIÓN DE BOTONES
        public static void ApplyButtonStyle(Button button, ButtonType type = ButtonType.Primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Font = Fonts.ButtonText;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;

            switch (type)
            {
                case ButtonType.Primary:
                    button.BackColor = Colors.Primary;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.MouseOverBackColor = Colors.PrimaryHover;
                    break;
                case ButtonType.Success:
                    button.BackColor = Colors.Success;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.MouseOverBackColor = Colors.SuccessHover;
                    break;
                case ButtonType.Danger:
                    button.BackColor = Colors.Danger;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.MouseOverBackColor = Colors.DangerHover;
                    break;
                case ButtonType.Secondary:
                    button.BackColor = Colors.Surface;
                    button.ForeColor = Colors.TextPrimary;
                    button.FlatAppearance.BorderSize = 1;
                    button.FlatAppearance.BorderColor = Colors.Border;
                    button.FlatAppearance.MouseOverBackColor = Colors.Background;
                    break;
            }
        }

        // 📋 CONFIGURACIÓN DE PANELES
        public static void ApplyPanelStyle(Panel panel, PanelType type = PanelType.Card)
        {
            switch (type)
            {
                case PanelType.Header:
                    panel.BackColor = Colors.Primary;
                    break;
                case PanelType.Card:
                    panel.BackColor = Colors.Card;
                    panel.Padding = new Padding(1);
                    break;
                case PanelType.Background:
                    panel.BackColor = Colors.Background;
                    break;
                case PanelType.Sidebar:
                    panel.BackColor = Colors.Surface;
                    break;
            }
        }

        // 📝 CONFIGURACIÓN DE LABELS
        public static void ApplyLabelStyle(Label label, LabelType type = LabelType.Body)
        {
            switch (type)
            {
                case LabelType.Title:
                    label.Font = Fonts.TitleLarge;
                    label.ForeColor = Colors.TextPrimary;
                    break;
                case LabelType.Subtitle:
                    label.Font = Fonts.TitleMedium;
                    label.ForeColor = Colors.TextPrimary;
                    break;
                case LabelType.Heading:
                    label.Font = Fonts.TitleSmall;
                    label.ForeColor = Colors.TextPrimary;
                    break;
                case LabelType.Body:
                    label.Font = Fonts.BodyMedium;
                    label.ForeColor = Colors.TextPrimary;
                    break;
                case LabelType.Caption:
                    label.Font = Fonts.Caption;
                    label.ForeColor = Colors.TextSecondary;
                    break;
            }
        }
    }

    // 🎭 ENUMERACIONES PARA TIPOS
    public enum ButtonType
    {
        Primary,
        Secondary,
        Success,
        Danger,
        Warning,
        Info
    }

    public enum PanelType
    {
        Header,
        Card,
        Background,
        Sidebar
    }

    public enum LabelType
    {
        Title,
        Subtitle,
        Heading,
        Body,
        Caption
    }
}