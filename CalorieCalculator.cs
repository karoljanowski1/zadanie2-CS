using System;
using System.Collections.Generic;
using System.Linq;

public class FoodItem
{
    public string Name { get; }
    public double Calories { get; }
    public double Protein { get; }
    public double Carbohydrates { get; }
    public double Fat { get; }

    public FoodItem(string name, double calories, double protein, double carbohydrates, double fat)
    {
        Name = name;
        Calories = calories;
        Protein = protein;
        Carbohydrates = carbohydrates;
        Fat = fat;
    }

    public override string ToString()
    {
        return $"{Name} - {Calories} kcal, {Protein} g protein, {Carbohydrates} g carbohydrates, {Fat} g fat";
    }
}

public class Meal
{
    public string Name { get; }
    public List<FoodItem> FoodItems { get; }

    public Meal(string name)
    {
        Name = name;
        FoodItems = new List<FoodItem>();
    }

    public void AddFoodItem(FoodItem foodItem)
    {
        FoodItems.Add(foodItem);
    }

    public void RemoveFoodItem(FoodItem foodItem)
    {
        FoodItems.Remove(foodItem);
    }

    public double CountTotalCalories()
    {
        return FoodItems.Sum(foodItem => foodItem.Calories);
    }

    public double CountTotalProtein()
    {
        return FoodItems.Sum(foodItem => foodItem.Protein);
    }

    public double CountTotalCarbohydrates()
    {
        return FoodItems.Sum(foodItem => foodItem.Carbohydrates);
    }

    public double CountTotalFat()
    {
        return FoodItems.Sum(foodItem => foodItem.Fat);
    }

    public override string ToString()
    {
        return $"{Name} - {CountTotalCalories()} kcal, {CountTotalProtein()} g protein, {CountTotalCarbohydrates()} g carbohydrates, {CountTotalFat()} g fat\n" + "--------------------------------\n" + string.Join("\n", FoodItems.Select(foodItem => foodItem.ToString())) + "\n" + "--------------------------------\n";
    }
}

public class DailyIntake
{
    public List<Meal> Meals { get; }

    public DailyIntake()
    {
        Meals = new List<Meal>();
    }

    public void AddMeal(Meal meal)
    {
        Meals.Add(meal);
    }

    public void RemoveMeal(Meal meal)
    {
        Meals.Remove(meal);
    }

    public double CountTotalCalories()
    {
        return Meals.Sum(meal => meal.CountTotalCalories());
    }

    public double CountTotalProtein()
    {
        return Meals.Sum(meal => meal.CountTotalProtein());
    }

    public double CountTotalCarbohydrates()
    {
        return Meals.Sum(meal => meal.CountTotalCarbohydrates());
    }

    public double CountTotalFat()
    {
        return Meals.Sum(meal => meal.CountTotalFat());
    }

    public override string ToString()
    {
        return $"Total calories: {CountTotalCalories()} kcal, Total protein: {CountTotalProtein()} g, Total carbohydrates: {CountTotalCarbohydrates()} g, Total fat: {CountTotalFat()} g\n" + "--------------------------------\n" + string.Join("\n", Meals.Select(meal => meal.ToString()));
    }
}

class Program
{
    static void Main()
    {
        DailyIntake today = new DailyIntake();

        FoodItem ham = new FoodItem("ham", 100, 20, 0, 1);
        FoodItem cheese = new FoodItem("cheese", 100, 20, 0, 1);
        FoodItem bread = new FoodItem("bread", 100, 20, 0, 1);

        Meal breakfast = new Meal("breakfast");
        breakfast.AddFoodItem(ham);
        breakfast.AddFoodItem(cheese);
        breakfast.AddFoodItem(bread);

        FoodItem rice = new FoodItem("rice", 100, 2, 20, 0.1);
        FoodItem chicken = new FoodItem("chicken", 100, 20, 0, 1);
        Meal lunch = new Meal("lunch");
        lunch.AddFoodItem(rice);
        lunch.AddFoodItem(chicken);

        today.AddMeal(breakfast);
        today.AddMeal(lunch);

        Console.WriteLine(today);
    }
}