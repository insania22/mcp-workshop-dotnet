using MyMonkeyApp;

namespace MyMonkeyApp;

internal class Program
{
	private static void Main()
	{
		Console.OutputEncoding = System.Text.Encoding.UTF8;
		while (true)
		{
			Console.Clear();
			Console.WriteLine("==============================");
			Console.WriteLine(" Monkey Species Console App ");
			Console.WriteLine("==============================");
			Console.WriteLine("1. 모든 원숭이 목록 보기");
			Console.WriteLine("2. 이름으로 원숭이 세부 정보 조회");
			Console.WriteLine("3. 무작위 원숭이 보기");
			Console.WriteLine("0. 종료");
			Console.Write("메뉴 선택: ");
			var input = Console.ReadLine();

			switch (input)
			{
				case "1":
					ListAllMonkeys();
					break;
				case "2":
					ShowMonkeyDetailsByName();
					break;
				case "3":
					ShowRandomMonkey();
					break;
				case "0":
					Console.WriteLine("프로그램을 종료합니다.");
					return;
				default:
					Console.WriteLine("잘못된 입력입니다. 계속하려면 Enter를 누르세요.");
					Console.ReadLine();
					break;
			}
		}
	}

	private static void ListAllMonkeys()
	{
		Console.Clear();
		Console.WriteLine("--- 모든 원숭이 목록 ---");
		foreach (var monkey in MonkeyHelper.GetMonkeys())
		{
			Console.WriteLine($"- {monkey.Name} ({monkey.Location})");
		}
		Console.WriteLine("\n계속하려면 Enter를 누르세요.");
		Console.ReadLine();
	}

	private static void ShowMonkeyDetailsByName()
	{
		Console.Clear();
		Console.Write("원숭이 이름을 입력하세요: ");
		var name = Console.ReadLine();
		var monkey = MonkeyHelper.GetMonkeyByName(name ?? "");
		if (monkey == null)
		{
			Console.WriteLine("해당 이름의 원숭이가 없습니다.");
		}
		else
		{
			PrintMonkeyDetails(monkey);
		}
		Console.WriteLine("\n계속하려면 Enter를 누르세요.");
		Console.ReadLine();
	}

	private static void ShowRandomMonkey()
	{
		Console.Clear();
		var monkey = MonkeyHelper.GetRandomMonkey();
		Console.WriteLine("--- 무작위 원숭이 ---");
		PrintMonkeyDetails(monkey);
		Console.WriteLine("\n계속하려면 Enter를 누르세요.");
		Console.ReadLine();
	}

	private static void PrintMonkeyDetails(Monkey monkey)
	{
		Console.WriteLine($"이름: {monkey.Name}");
		Console.WriteLine($"서식지: {monkey.Location}");
		Console.WriteLine($"추정 개체수: {monkey.Population:N0}");
		Console.WriteLine("\n[ASCII Art]\n");
		Console.WriteLine(monkey.AsciiArt);
	}
}
