using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    internal static class ButtonSelectionHighlighter
    {
        private sealed class HighlightState
        {
            public bool IsInitialized;
            public Control SelectedControl;
            public readonly Dictionary<Control, ButtonAppearance> OriginalAppearance = new Dictionary<Control, ButtonAppearance>();
        }

        private readonly struct ButtonAppearance
        {
            public ButtonAppearance(Color backColor, bool useBackColor, bool useVisualStyleBackColor)
            {
                BackColor = backColor;
                UseBackColor = useBackColor;
                UseVisualStyleBackColor = useVisualStyleBackColor;
            }

            public Color BackColor { get; }
            public bool UseBackColor { get; }
            public bool UseVisualStyleBackColor { get; }
        }

        private static readonly ConditionalWeakTable<Control, HighlightState> States = new ConditionalWeakTable<Control, HighlightState>();

        public static void Apply(Control root)
        {
            if (root == null || root.IsDisposed)
                return;

            HighlightState state = States.GetOrCreateValue(root);
            if (state.IsInitialized)
                return;

            state.IsInitialized = true;
            WireControlsRecursive(root, state);
        }

        private static void WireControlsRecursive(Control parent, HighlightState state)
        {
            if (parent == null)
                return;

            foreach (Control control in parent.Controls)
            {
                if (control is SimpleButton simpleButton)
                {
                    state.OriginalAppearance[simpleButton] = new ButtonAppearance(
                        simpleButton.Appearance.BackColor,
                        simpleButton.Appearance.Options.UseBackColor,
                        useVisualStyleBackColor: false);

                    simpleButton.Click += (_, __) => SelectButton(simpleButton, state);
                    simpleButton.Enter += (_, __) => SelectButton(simpleButton, state);
                }
                else if (control is Button button)
                {
                    state.OriginalAppearance[button] = new ButtonAppearance(
                        button.BackColor,
                        useBackColor: false,
                        button.UseVisualStyleBackColor);

                    button.Click += (_, __) => SelectButton(button, state);
                    button.Enter += (_, __) => SelectButton(button, state);
                }

                if (control.HasChildren)
                    WireControlsRecursive(control, state);
            }
        }

        private static void SelectButton(Control selectedButton, HighlightState state)
        {
            if (selectedButton == null || selectedButton.IsDisposed)
                return;

            if (state.SelectedControl != null
                && !state.SelectedControl.IsDisposed
                && !ReferenceEquals(state.SelectedControl, selectedButton))
            {
                RestoreButtonAppearance(state.SelectedControl, state);
            }

            state.SelectedControl = selectedButton;

            if (selectedButton is SimpleButton simpleButton)
            {
                simpleButton.Appearance.BackColor = Color.LightBlue;
                simpleButton.Appearance.Options.UseBackColor = true;
                simpleButton.Refresh();
            }
            else if (selectedButton is Button button)
            {
                button.UseVisualStyleBackColor = false;
                button.BackColor = Color.LightBlue;
                button.Refresh();
            }
        }

        private static void RestoreButtonAppearance(Control control, HighlightState state)
        {
            if (!state.OriginalAppearance.TryGetValue(control, out ButtonAppearance appearance))
                return;

            if (control is SimpleButton simpleButton)
            {
                simpleButton.Appearance.BackColor = appearance.BackColor;
                simpleButton.Appearance.Options.UseBackColor = appearance.UseBackColor;
                simpleButton.Refresh();
            }
            else if (control is Button button)
            {
                button.UseVisualStyleBackColor = appearance.UseVisualStyleBackColor;
                button.BackColor = appearance.BackColor;
                button.Refresh();
            }
        }
    }
}
