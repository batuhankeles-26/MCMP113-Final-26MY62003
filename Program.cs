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
            case 1: DailyCalorieOption(); break;
            case 2: DailyWaterOption(); break;
            case 3: MacroSplitOption(); break;
            case 0: Console.WriteLine("Returning to main menu..."); break;
        }
    } while (subChoice != 0);
}

static void DailyCalorieOption()
{
    Console.WriteLine();
    Console.WriteLine("--- Daily Calorie Need (Mifflin-St Jeor) ---");
    int gender = ReadInt("Sex (1 = Male, 2 = Female): ", 1, 2);
    double weightKg = ReadDoubleInRange("Weight (kg, 20-300): ", 20, 300);
    double heightCm = ReadDoubleInRange("Height (cm, 50-250): ", 50, 250);
    int age = ReadInt("Age (years, 10-120): ", 10, 120);

    Console.WriteLine("Activity level:");
    Console.WriteLine("1) Sedentary (little or no exercise)");
    Console.WriteLine("2) Lightly active (1-3 days/week)");
    Console.WriteLine("3) Moderately active (3-5 days/week)");
    Console.WriteLine("4) Very active (6-7 days/week)");
    int activity = ReadInt("Your choice: ", 1, 4);

    double dailyCalories = CalculateDailyCalories(gender, weightKg, heightCm, age, activity);
    Console.WriteLine($"Estimated daily calorie need: {dailyCalories:F0} kcal/day");
}

static double CalculateDailyCalories(int gender, double weightKg, double heightCm, int age, int activity)
{
    double bmr = 10 * weightKg + 6.25 * heightCm - 5 * age + (gender == 1 ? 5 : -161);
    double multiplier;

    switch (activity)
    {
        case 1: multiplier = 1.2; break;
        case 2: multiplier = 1.375; break;
        case 3: multiplier = 1.55; break;
        default: multiplier = 1.725; break;
    }

    return bmr * multiplier;
}

static void DailyWaterOption()
{
    Console.WriteLine();
    Console.WriteLine("--- Daily Water Intake ---");
    double weightKg = ReadDoubleInRange("Weight (kg, 20-300): ", 20, 300);
    double exerciseMin = ReadDoubleInRange("Daily exercise (minutes, 0-600): ", 0, 600);

    // Base 35 mL/kg + 350 mL per 30 minutes of exercise
    double liters = weightKg * 0.035 + (exerciseMin / 30.0) * 0.35;
    Console.WriteLine($"Recommended water intake: {liters:F2} L/day");
}

static void MacroSplitOption()
{
    Console.WriteLine();
    Console.WriteLine("--- Macro Split (Protein, Carbs, Fat) ---");
    double calories = ReadDoubleInRange("Daily calories (500-8000): ", 500, 8000);

    Console.WriteLine("Goal:");
    Console.WriteLine("1) Fat loss (35% P / 35% C / 30% F)");
    Console.WriteLine("2) Maintenance (25% P / 50% C / 25% F)");
    Console.WriteLine("3) Muscle gain (30% P / 50% C / 20% F)");
    int goal = ReadInt("Your choice: ", 1, 3);

    double pPct, cPct, fPct;
    switch (goal)
    {
        case 1: pPct = 0.35; cPct = 0.35; fPct = 0.30; break;
        case 2: pPct = 0.25; cPct = 0.50; fPct = 0.25; break;
        default: pPct = 0.30; cPct = 0.50; fPct = 0.20; break;
    }

    // Protein & carbs: 4 kcal/g; fat: 9 kcal/g
    double proteinG = (calories * pPct) / 4.0;
    double carbsG = (calories * cPct) / 4.0;
    double fatG = (calories * fPct) / 9.0;

    Console.WriteLine($"Protein: {proteinG:F1} g/day");
    Console.WriteLine($"Carbs  : {carbsG:F1} g/day");
    Console.WriteLine($"Fat    : {fatG:F1} g/day");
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

static void WeeklyStepTracker()
{
    Console.WriteLine();
    Console.WriteLine("--- Weekly Step Tracker ---");

    string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
    int[] steps = new int[7];

    for (int i = 0; i < steps.Length; i++)
    {
        steps[i] = ReadInt($"Steps for {days[i]} (0-100000): ", 0, 100000);
    }

    int goal = ReadInt("Daily step goal (1000-100000): ", 1000, 100000);

    int total = CalculateTotalSteps(steps);
    double average = CalculateAverageSteps(steps);
    int maxIndex = FindMaxStepDay(steps);
    int minIndex = FindMinStepDay(steps);
    int goalDays = CountGoalDays(steps, goal);

    Console.WriteLine();
    Console.WriteLine($"Total steps  : {total}");
    Console.WriteLine($"Average/day  : {average:F1}");
    Console.WriteLine($"Highest day  : {days[maxIndex]} ({steps[maxIndex]} steps)");
    Console.WriteLine($"Lowest day   : {days[minIndex]} ({steps[minIndex]} steps)");
    Console.WriteLine($"Goal reached : {goalDays} / {steps.Length} days");
}

static int CalculateTotalSteps(int[] steps)
{
    int sum = 0;
    for (int i = 0; i < steps.Length; i++)
        sum += steps[i];
    return sum;
}

static double CalculateAverageSteps(int[] steps)
{
    return (double)CalculateTotalSteps(steps) / steps.Length;
}

static int FindMaxStepDay(int[] steps)
{
    int bestIndex = 0;
    for (int i = 1; i < steps.Length; i++)
    {
        if (steps[i] > steps[bestIndex])
            bestIndex = i;
    }
    return bestIndex;
}

static int FindMinStepDay(int[] steps)
{
    int lowestIndex = 0;
    for (int i = 1; i < steps.Length; i++)
    {
        if (steps[i] < steps[lowestIndex])
            lowestIndex = i;
    }
    return lowestIndex;
}

static int CountGoalDays(int[] steps, int goal)
{
    int count = 0;
    for (int i = 0; i < steps.Length; i++)
    {
        if (steps[i] >= goal)
            count++;
    }
    return count;
}

static void WorkoutPaceCalculator()
{
    Console.WriteLine();
    Console.WriteLine("--- Workout Pace & Speed ---");
    double distanceKm = ReadDoubleInRange("Distance (km, 0.1-200): ", 0.1, 200);
    double minutes = ReadDoubleInRange("Duration (minutes, 1-1440): ", 1, 1440);

    double speedKmh = CalculateSpeedKmh(distanceKm, minutes);
    int totalPaceSeconds = (int)Math.Round((minutes * 60.0) / distanceKm);
    int paceMin = totalPaceSeconds / 60;
    int paceSec = totalPaceSeconds % 60;

    Console.WriteLine($"Average speed: {speedKmh:F2} km/h");
    Console.WriteLine($"Average pace : {paceMin}:{paceSec:D2} min/km");
}

static double CalculateSpeedKmh(double distanceKm, double minutes)
{
    double hours = minutes / 60.0;
    return distanceKm / hours;
}

static void TargetWeightEstimator()
{
    Console.WriteLine();
    Console.WriteLine("--- Target Weight Estimator ---");
    double currentWeight = ReadDoubleInRange("Current weight (kg, 20-300): ", 20, 300);
    double targetWeight = ReadDoubleInRange("Target weight (kg, 20-300): ", 20, 300);

    if (Math.Abs(targetWeight - currentWeight) < 0.01)
    {
        Console.WriteLine("You are already at your target weight!");
        return;
    }

    double weeklyRate = ReadDoubleInRange("Weekly change rate (kg/week, 0.1-2.0): ", 0.1, 2.0);
    double weeks = EstimateWeeksToGoal(currentWeight, targetWeight, weeklyRate);
    double diff = Math.Abs(targetWeight - currentWeight);
    string direction = targetWeight < currentWeight ? "lose" : "gain";

    Console.WriteLine($"Goal      : {direction} {diff:F1} kg");
    Console.WriteLine($"Estimated : {weeks:F1} weeks (about {weeks / 4.33:F1} months)");
}

static double EstimateWeeksToGoal(double currentWeight, double targetWeight, double weeklyRate)
{
    return Math.Abs(targetWeight - currentWeight) / weeklyRate;
}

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