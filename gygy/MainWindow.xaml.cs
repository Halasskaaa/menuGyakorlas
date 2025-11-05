using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace gygy
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private string sportok = "sport.txt";

		public MainWindow()
		{
			InitializeComponent();
		}
		private void Open_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (File.Exists(sportok))
				{
					dataListBox.Items.Clear();
					string[] lines = File.ReadAllLines(sportok);
					foreach (string line in lines)
					{
						dataListBox.Items.Add(line);
					}
					MessageBox.Show("Adatok betöltve a sport.txt fájlból.", "Megnyitás");
				}
				else
				{
					MessageBox.Show("A sport.txt fájl nem található.", "Hiba");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt a fájl beolvasásakor: " + ex.Message, "Hiba");
			}
		}
		private void Save_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				using (StreamWriter sw = new StreamWriter(sportok))
				{
					foreach (var item in dataListBox.Items)
					{
						sw.WriteLine(item.ToString());
					}
				}
				MessageBox.Show("Adatok mentve a sport.txt fájlba.", "Mentés");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt a mentés során: " + ex.Message, "Hiba");
			}
		}
		private void AddItem_Click(object sender, RoutedEventArgs e)
		{
			string newItem = newItemTextBox.Text.Trim();
			if (!string.IsNullOrEmpty(newItem))
			{
				dataListBox.Items.Add(newItem);
				newItemTextBox.Clear();
			}
			else
			{
				MessageBox.Show("Kérlek, írj be egy sportot!", "Figyelmeztetés");
			}
		}
		private void Exit_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}
		private void About_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show(
				"Sport Adatkezelő\nKészítette: Phan Thi Linh Tra 12.e\n© 2025 Gyakorló Projekt",
				"Névjegy"
			);
		}
	}
}