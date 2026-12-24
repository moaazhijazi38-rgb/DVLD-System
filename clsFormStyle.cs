using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class clsFormStyle
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_CAPTION_COLOR = 35;
    private const int DWMWA_TEXT_COLOR = 36;

    public static void SetTitleBarColor(Form form, Color backColor, Color textColor)
    {
        int darkMode = 1;
        int captionColor = ColorTranslator.ToWin32(backColor);
        int titleTextColor = ColorTranslator.ToWin32(textColor);

        DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));
        DwmSetWindowAttribute(form.Handle, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));
        DwmSetWindowAttribute(form.Handle, DWMWA_TEXT_COLOR, ref titleTextColor, sizeof(int));
    }
}
