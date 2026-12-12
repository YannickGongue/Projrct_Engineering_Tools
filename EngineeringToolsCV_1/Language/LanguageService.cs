using EngineeringToolsCV_1.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Windows;
using System.Linq;


namespace EngineeringToolsCV_1.Language
{
	public class LanguageService : ILanguageServices
	{
		public void SetLanguage(string cultureCode)
		{
			string file;
			switch (cultureCode)
			{
				case "de-DE":
					file = "Language.de.xaml";
					break;
				case "en-US":
					file = "Language.en.xaml";
					break;
				case "fr-FR":
					file = "Language.fr.xaml";
					break;
				default:
					throw new NotSupportedException("Unsupported language: " + cultureCode);
			}
			var dictionaries = Application.Current.Resources.MergedDictionaries;
			var current = dictionaries.FirstOrDefault(d =>
				 d.Source != null &&
				 d.Source.OriginalString.Contains("/Language/Language."));

			var replacement = new ResourceDictionary
			{
				Source = new Uri(
					  "pack://application:,,,/EngineeringToolsCV_1;component/Language/" + file,
					  UriKind.Absolute)
			};

			if (current == null)
				dictionaries.Add(replacement);
			else
				dictionaries[dictionaries.IndexOf(current)] = replacement;

			Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureCode);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);
		}
	}
}
