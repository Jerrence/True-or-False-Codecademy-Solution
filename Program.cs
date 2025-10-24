using System;

namespace TrueOrFalse
{
  class Program
  {
		static void Main(string[] args)
    {
      // Do not edit these lines
      Console.WriteLine("Welcome to 'True or False?'\nPress Enter to begin:");
      string entry = Console.ReadLine();
      Tools.SetUpInputStream(entry);

      // Type your code below
      string[] questions = {"Is Jeremy straight?", "Does 6 + 7 = 67?", "Ben likes to eat watermelon and kfc fried chicken on a daily basis", "Terrance is 6'7\"", "Will I get EQUINOX?"};

      bool[] answers = {false, true, true, true, true};

      bool[] responses = new bool[questions.Length];

      if (questions.Length != answers.Length) {
        Console.WriteLine("Warning: there are more or less questions than answers");
      }

      int askingIndex = 0;

      foreach (string question in questions) {
        Console.WriteLine(question);
        Console.WriteLine("True or False?");
        string input = Console.ReadLine().ToLower();

        bool isBool;

        if (input == "true" || input == "false") {
          isBool = true;
        } else {
          isBool = false;
        }

        while (!isBool) {
          Console.WriteLine("Please respond with \"true\" or \"false\".");
          input = Console.ReadLine();

          if (input == "true" || input == "false") {
            isBool = true;
          } else {
            isBool = false;
          }
        }

        bool inputBool = input == "true" ? true : false;

        responses[askingIndex] = inputBool;

        askingIndex++;
      }

      // I commented this step because I didn't want it to get in the way of the logs. I belive this step was just to make sure that the response array is working properly
      // foreach (bool response in responses) {
      //   Console.WriteLine(response);
      // }

      int scoringIndex = 0;
      int score = 0;
      foreach (bool answer in answers) {
        bool scoreResponse = responses[scoringIndex];

        Console.WriteLine(scoringIndex + ". Input: " + scoreResponse + " | Answer: " + answer);

        if (scoreResponse == answer) {
          score++;
        }

        scoringIndex++;
      }

      Console.WriteLine("You got " + score + " out of " + questions.Length + " correct!");
    }
  }
}
