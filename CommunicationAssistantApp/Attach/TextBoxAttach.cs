using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CommunicationAssistantApp
{
    public class TextBoxAttach
    {


        public static string GetUserInput(DependencyObject obj)
        {
            return (string)obj.GetValue(UserInputProperty);
        }

        public static void SetUserInput(DependencyObject obj, string value)
        {
            obj.SetValue(UserInputProperty, value);
        }

        // Using a DependencyProperty as the backing store for UserInput.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UserInputProperty =
            DependencyProperty.RegisterAttached("UserInput", typeof(string), typeof(TextBoxAttach), new PropertyMetadata(string.Empty, OnUserInputChanged));

        private static void OnUserInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            
            if(d is TextBox textBox)
            {
                textBox.TextChanged += (sender, e) =>
                {
                    SetUserInput(textBox, textBox.Text);
                };
            }   
        }


    }
}
