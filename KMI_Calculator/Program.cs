namespace KMI_Calculator
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//KMI Skaičiuotuvas: Sukurkite KMI(Kūno Masės Indekso) skaičiuotuvą pagal vartotojo įvestį.

			Console.WriteLine("Enter your weight in kilograms:");
			float weight = GetFloat();
			Console.WriteLine("Enter your height in meters:");
			float height = GetFloat();
			float bmi = weight / (height * height);
			Console.WriteLine($"Your BMI is: {bmi}");
			GetResult(bmi);
		}

		public static void GetResult(float bmi)
		{
			switch (bmi)
			{
				case < 18.5f:
					Console.WriteLine("Underweight");
					break;
				case >= 18.5f and < 25f:
					Console.WriteLine("Normal weight");
					break;
				case >= 25f and < 30f:
					Console.WriteLine("Overweight");
					break;
				default:
					Console.WriteLine("Obesity");
					break;
			}
		}

		public static float GetFloat()
		{
			var value = Console.ReadLine();

			if (!float.TryParse(value, out float number))
				Console.WriteLine("Invalid value, must be a float number");
			return number;
		}
	}
}
