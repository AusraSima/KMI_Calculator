namespace KMI_Calculator
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//KMI Skaičiuotuvas: Sukurkite KMI(Kūno Masės Indekso) skaičiuotuvą pagal vartotojo įvestį.

			Console.WriteLine("Enter your weight in kilograms:");
			double weight = GetDouble();
			Console.WriteLine("Enter your height in meters:");
			double height = GetDouble();
			double bmi = weight / (height * height);
			Console.WriteLine($"Your BMI is: {bmi}");
			GetResult(bmi);
		}

		public static void GetResult(double bmi)
		{
			switch (bmi)
			{
				case < 18.5:
					Console.WriteLine("Underweight");
					break;
				case >= 18.5 and < 25:
					Console.WriteLine("Normal weight");
					break;
				case >= 25 and < 30:
					Console.WriteLine("Overweight");
					break;
				default:
					Console.WriteLine("Obesity");
					break;
			}
		}

		public static double GetDouble()
		{
			var value = Console.ReadLine();

			if (!double.TryParse(value, out double number))
				Console.WriteLine("Invalid value, must be a double number");
			return number;
		}
	}
}
