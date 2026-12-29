using System.Windows;
using System.Windows.Media;

namespace TrafficWatch.Services
{
    public class ThemeService
    {
        public static bool IsWindowTransparencyEnabled
        {
            get { return !SystemParameters.HighContrast && UserSystemPreferencesService.IsTransparencyEnabled; }
        }

        public static void UpdateThemeResources(ResourceDictionary dictionary)
        {
            if (!SystemParameters.HighContrast)
            {
                dictionary["WindowBackground"] = new SolidColorBrush(Color.FromArgb((byte)(IsWindowTransparencyEnabled ? 238 : 255), 20, 34, 55));
                dictionary["WindowForeground"] = new SolidColorBrush(Color.FromRgb(238, 248, 255));
                dictionary["HeaderBackground"] = new SolidColorBrush(Color.FromArgb(220, 36, 61, 82));
                dictionary["CottonSwabSliderThumb"] = new SolidColorBrush(Color.FromRgb(136, 255, 244));
                dictionary["CottonSwabSliderTrackFill"] = new SolidColorBrush(Color.FromRgb(50, 207, 194));
                dictionary["CottonSwabSliderThumbHover"] = new SolidColorBrush(Color.FromRgb(192, 230, 255));
                dictionary["CottonSwabSliderThumbPressed"] = new SolidColorBrush(Color.FromRgb(156, 169, 252));
                return;
            }
            dictionary["WindowBackground"] = new SolidColorBrush(GetWindowBackgroundColor());

            SetBrush(dictionary, "WindowForeground", "ImmersiveApplicationTextDarkTheme");
            ReplaceBrush(dictionary, "CottonSwabSliderThumb", "ImmersiveSystemAccent");
            ReplaceBrushWithOpacity(dictionary, "HeaderBackground", "ImmersiveSystemAccent", 0.4);
            ReplaceBrush(dictionary, "CottonSwabSliderTrackFill", "ImmersiveSystemAccentLight1");
            SetBrush(dictionary, "CottonSwabSliderThumbHover", "ImmersiveControlDarkSliderThumbHover");
            SetBrush(dictionary, "CottonSwabSliderThumbPressed", "ImmersiveControlDarkSliderThumbHover");
        }

        private static Color GetWindowBackgroundColor()
        {
            string resource;
            if (SystemParameters.HighContrast)
            {
                resource = "ImmersiveApplicationBackground";
            }
            else if (UserSystemPreferencesService.UseAccentColor)
            {
                resource = IsWindowTransparencyEnabled ? "ImmersiveSystemAccentDark2" : "ImmersiveSystemAccentDark1";
            }
            else
            {
                resource = "ImmersiveDarkChromeMedium";
            }

            var color = AccentColorService.GetColorByTypeName(resource);//255,31,31,31
            color.A = (byte) (IsWindowTransparencyEnabled ? 190 : 255);
            return color;
        }

        private static void SetBrushWithOpacity(ResourceDictionary dictionary, string name, string immersiveAccentName, double opacity)
        {
            var color = AccentColorService.GetColorByTypeName(immersiveAccentName);//wait
            color.A = (byte) (opacity*255);
            try
            {
                ((SolidColorBrush)dictionary[name]).Color = color;
            }
            catch { dictionary[name] = new SolidColorBrush(color); }
          
        }

        private static void SetBrush(ResourceDictionary dictionary, string name, string immersiveAccentName)
        {
            SetBrushWithOpacity(dictionary, name, immersiveAccentName, 1.0);
        }

        private static void ReplaceBrush(ResourceDictionary dictionary, string name, string immersiveAccentName)
        {
            dictionary[name] = new SolidColorBrush(AccentColorService.GetColorByTypeName(immersiveAccentName));
        }
        private static void ReplaceBrushWithOpacity(ResourceDictionary dictionary, string name, string immersiveAccentName, double opacity)
        {
            var color = AccentColorService.GetColorByTypeName(immersiveAccentName);
            color.A = (byte)(opacity * 255);
            dictionary[name] = new SolidColorBrush(color);
        }
    }
}
