// MCMP113 Final Project - Personal Fitness & Calorie Tracker
// Student: Batuhan Keleş (26MY62003)

int mainChoice;

do
{
    ShowMainMenu();
    mainChoice = ReadInt("Your choice: ", 0, 5); // 0 = Exit

    switch (mainChoice)
    {
        case 1: CalculateBmiSection(); break;
        case 2: DailyNeedsMenu(); break;       // opens submenu
        case 3: WeeklyStepTracker(); break;
        case 4: WorkoutPaceCalculator(); break;
        case 5: TargetWeightEstimator(); break;
        case 0: Console.WriteLine("Goodbye! Stay healthy."); break;
    }
} while (mainChoice != 0);

// ---------- Menus ----------
static void ShowMainMenu()
{
    Console.WriteLine();
    Console.WriteLine("===== PERSONAL FITNESS & CALORIE TRACKER =====");
    Console.WriteLine("1) BMI Calculator");
    Console.WriteLine("2) Daily Needs Calculator (submenu)");
    Console.WriteLine("3) Weekly Step Tracker");
    Console.WriteLine("4) Workout Pace & Speed");
    Console.WriteLine("5) Target Weight Estimator");
    Console.WriteLine("0) Exit");
}

static void DailyNeedsMenu()
{
    int subChoice;
    do
    {
        Console.WriteLine();
        Console.WriteLine("--- Daily Needs Calculator ---");
        Console.WriteLine("1) Daily Calorie Need (BMR)");
        Console.WriteLine("2) Daily Water Intake");
        Console.WriteLine("3) Macro Split (Protein, Carbs, Fat)");
        Console.WriteLine("0) Back to main menu");
        subChoice = ReadInt("Your choice: ", 0, 3);

        switch (subChoice)
        {
            case 1: Console.WriteLine("TODO: Daily Calorie Need (BMR)"); break;
            case 2: Console.WriteLine("TODO: Daily Water Intake"); break;
            case 3: Console.WriteLine("TODO: Macro Split"); break;
            case 0: Console.WriteLine("Returning to main menu..."); break;
        }
    } while (subChoice != 0);
}

// ---------- Main Menu Sections (TODO) ----------
static void CalculateBmiSection()
{
    Console.WriteLine();
    Console.WriteLine("--- BMI Calculator ---");
    double weightKg = ReadDoubleInRange("Weight (kg, 20-300): ", 20, 300);
    double heightCm = ReadDoubleInRange("Height (cm, 50-250): ", 50, 250);

    double bmi = CalculateBmi(weightKg, heightCm);
    string category = GetBmiCategory(bmi);

    Console.WriteLine($"Your BMI is: {bmi:F2} ({category})");
}

static double CalculateBmi(double weightKg, double heightCm)
{
    double heightM = heightCm / 100.0;
    return weightKg / (heightM * heightM);
}

static string GetBmiCategory(double bmi)
{
    if (bmi < 18.5) return "Underweight";
    else if (bmi < 25.0) return "Normal weight";
    else if (bmi < 30.0) return "Overweight";
    else return "Obese";
}

static void WeeklyStepTracker()     { Console.WriteLine("TODO: Weekly Step Tracker"); }
static void WorkoutPaceCalculator() { Console.WriteLine("TODO: Workout Pace & Speed"); }
static void TargetWeightEstimator() { Console.WriteLine("TODO: Target Weight Estimator"); }

// ---------- Input Helper ----------
// Repeats until the user enters a whole number between min and max.
static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();

        if (int.TryParse(text, out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Please enter a whole number from {min} to {max}.");
    }
}

// Repeats until the user enters a decimal number between min and max.
static double ReadDoubleInRange(string prompt, double min, double max)
{
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();

        if (double.TryParse(text, out double value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Please enter a number from {min} to {max}.");
    }
}