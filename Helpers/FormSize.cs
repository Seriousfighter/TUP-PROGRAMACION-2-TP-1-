using System.Drawing;
using System.Windows.Forms;

namespace TP_1_PROGRAMACION_II.Helpers
{
    public static class FormSizeHelper
    {
        public static void ConfigurarFormularioResponsive(Form form,
            double widthPercent = 0.4, double heightPercent = 0.5,
            Size? minSize = null, Size? maxSize = null)
        {
            var screen = Screen.FromControl(form);
            var screenWidth = screen.WorkingArea.Width;
            var screenHeight = screen.WorkingArea.Height;

            // Calcular tamaño basado en porcentaje de pantalla
            int targetWidth = (int)(screenWidth * widthPercent);
            int targetHeight = (int)(screenHeight * heightPercent);

            // Aplicar tamaños mínimo y máximo
            var minimum = minSize ?? new Size(400, 300);
            var maximum = maxSize ?? new Size(1200, 900);

            targetWidth = Math.Max(minimum.Width, Math.Min(maximum.Width, targetWidth));
            targetHeight = Math.Max(minimum.Height, Math.Min(maximum.Height, targetHeight));

            // Configurar formulario
            form.Size = new Size(targetWidth, targetHeight);
            form.MinimumSize = minimum;
            form.MaximumSize = maximum;
            form.StartPosition = FormStartPosition.CenterParent;
            form.AutoScaleMode = AutoScaleMode.Dpi;
        }

        public static void ConfigurarFormularioDetalle(Form form)
        {
            ConfigurarFormularioResponsive(form, 0.35, 0.45,
                new Size(500, 375), new Size(700, 525));
        }

        public static void ConfigurarFormularioListado(Form form)
        {
            ConfigurarFormularioResponsive(form, 0.8, 0.7,
                new Size(1000, 600), new Size(1600, 1000));
        }

        public static void ConfigurarFormularioFactura(Form form)
        {
            ConfigurarFormularioResponsive(form, 0.7, 0.8,
                new Size(900, 700), new Size(1400, 1000));
        }
    }
}