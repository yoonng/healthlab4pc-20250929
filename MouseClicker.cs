using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TheHealthLab4PC
{
    public static class MouseClicker
    {
        // --- 마우스 관련 Win32 API ---
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        private const uint MOUSEEVENTF_MOVE = 0x0001;
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;

        // --- 키보드 관련 Win32 API ---
        [DllImport("user32.dll", SetLastError = true)]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const uint KEYEVENTF_KEYUP = 0x0002;

        private static readonly Dictionary<string, byte> SpecialKeys = new Dictionary<string, byte>(StringComparer.OrdinalIgnoreCase)
        {
            { "{LEFT}",  0x25 },
            { "{UP}",    0x26 },
            { "{RIGHT}", 0x27 },
            { "{DOWN}",  0x28 },
            { "{HOME}",  0x24 },
            { "{END}",   0x23 },
            { "{PGUP}",  0x21 },
            { "{PGDN}",  0x22 },
            { "{TAB}",   0x09 },
            { "{ENTER}", 0x0D },
            { "{ESC}",   0x1B },
            { "{DEL}",   0x2E },
            { "{BACK}",  0x08 },
        };

        /// <summary>
        /// 특정 좌표에서 왼쪽 마우스 클릭
        /// </summary>
        public static void LeftClickAt(int x, int y)
        {
            SetCursorPos(x, y);
            mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)x, (uint)y, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTUP, (uint)x, (uint)y, 0, UIntPtr.Zero);
        }

        public static void LeftClickAt(Point st, Point pt)
        {
            LeftClickAt(st.X + pt.X, st.Y + pt.Y);
        }

        /// <summary>
        /// 특정 좌표에서 오른쪽 마우스 클릭
        /// </summary>
        public static void RightClickAt(int x, int y)
        {
            SetCursorPos(x, y);
            mouse_event(MOUSEEVENTF_RIGHTDOWN, (uint)x, (uint)y, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_RIGHTUP, (uint)x, (uint)y, 0, UIntPtr.Zero);
        }

        /// <summary>
        /// 문자열을 키보드로 입력
        /// </summary>
        public static void SendKeys(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            int i = 0;
            while (i < text.Length)
            {
                if (text[i] == '{')
                {
                    // 특수 키 패턴 확인
                    int end = text.IndexOf('}', i);
                    if (end > i)
                    {
                        string token = text.Substring(i, end - i + 1);

                        if (SpecialKeys.TryGetValue(token, out byte vk))
                        {
                            PressKey(vk);
                            i = end + 1;
                            continue;
                        }
                    }
                }

                // 일반 문자 처리
                char c = text[i];
                short vkCode = VkKeyScan(c);
                byte vk2 = (byte)(vkCode & 0xFF);
                byte shift = (byte)((vkCode >> 8) & 0xFF);

                if ((shift & 1) != 0) PressKey(0x10, false);  // Shift down
                PressKey(vk2);
                if ((shift & 1) != 0) ReleaseKey(0x10);       // Shift up

                i++;
            }
        }

        private static void PressKey(byte vk, bool releaseAfter = true)
        {
            keybd_event(vk, 0, 0, UIntPtr.Zero); // Key down
            if (releaseAfter)
            {
                Thread.Sleep(10);
                keybd_event(vk, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // Key up
            }
        }

        private static void ReleaseKey(byte vk)
        {
            keybd_event(vk, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }

        // --- VkKeyScan Win32 API (문자 → 가상 키코드 변환) ---
        [DllImport("user32.dll")]
        private static extern short VkKeyScan(char ch);
    }
}
