# MCMP113 Final Project – Personal Fitness & Calorie Tracker

- **Student:** Batuhan Keleş
- **Student No:** 26MY62003
- **Course:** MCMP113 Introduction to Basic Algorithms and Programming (2026–2027 Fall)

## About
Personal Fitness & Calorie Tracker is a menu-driven C# (.NET 10) console application that helps users perform basic daily health and workout calculations. It validates all numeric input using `TryParse` so invalid entries never crash the program, processes weekly step counts in an array, and organizes each feature into separate methods.

## Menu Tree

```text
MAIN MENU
|-- 1) BMI Calculator
|-- 2) Daily Needs Calculator ........ SUBMENU
|      |-- 1) Daily Calorie Need (BMR)
|      |-- 2) Daily Water Intake
|      |-- 3) Macro Split (Protein, Carbs, Fat)
|      `-- 0) Back to main menu
|-- 3) Weekly Step Tracker (array)
|-- 4) Workout Pace & Speed
|-- 5) Target Weight Estimator
`-- 0) Exit
```

## How to Run
```bash
git clone https://github.com/batuhankeles-26/MCMP113-Final-26MY62003.git
cd MCMP113-Final-26MY62003
dotnet run
```