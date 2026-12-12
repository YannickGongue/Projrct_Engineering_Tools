using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using EngineeringToolsCV_1.Models;
using EngineeringToolsCV_1.ViewModels;

namespace EngineeringToolsCV_1.Views
{
    /// <summary>
    /// Interaktionslogik für PageLogin.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {         
          InitializeComponent();
        }

		//private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		
  //    {
		//	var culture = CultureComboBox.SelectedItem as Culture;
		//	if (culture == null)
		//		return;

		//	SetCulture(culture.Id);

		//	string languageFile = culture.Id switch
		//	{
		//		"de-DE" => "Language.de.xaml",
		//		"en-US" => "Language.en.xaml",
		//		_ => throw new NotSupportedException($"Unsupported language: {culture.Id}")
		//	};

		//	var dictionaries = Application.Current.Resources.MergedDictionaries;
		//	var currentLanguage = dictionaries.FirstOrDefault(dictionary =>
		//		 dictionary.Source?.OriginalString.Contains("/Language/Language.") == true);

		//	var newLanguage = new ResourceDictionary
		//	{
		//		Source = new Uri(
		//			  $"pack://application:,,,/EngineeringToolsCV_1;component/Language/{languageFile}",
		//			  UriKind.Absolute)
		//	};

		//	if (currentLanguage != null)
		//	{
		//		int index = dictionaries.IndexOf(currentLanguage);
		//		dictionaries[index] = newLanguage;
		//	}
		//	else
		//	{
		//		dictionaries.Add(newLanguage);
		//	}
		//}

		private void SetCulture(string cultureName)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureName);
        }
     
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
           Application.Current.Shutdown();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
            {
               this.WindowState = WindowState.Maximized;
            }
            else 
            { 
               this.WindowState = WindowState.Normal; 
            }
        }
    }
}
