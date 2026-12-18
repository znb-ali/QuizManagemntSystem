using System;
using System.IO;

class QuizOperations
{
    // ===================== VARIABLES =====================

    string[] questions = new string[100];
    string[,] options = new string[100, 4];   
    string[] correctAns = new string[100];    
    string[] studentAnswers = new string[100];

    int questionCount = 50;   
    int totalAsked = 0;      
    int score = 0;
    int percentage = 0;
    string grade = "";

    // STUDENT
    string studentName = "";
    string rollNo = "";

    // RESULTS 
    string[] resultLines = new string[200];
    int resultCount = 0;


    // ===================== QUESTION METHODS =====================

    
    public void LoadQuestions()
    {
        if (File.Exists("questions.txt") == false)
        {
            Console.WriteLine("questions.txt not found!");
            return;
        }

        string[] lines = File.ReadAllLines("questions.txt");

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');   // cut the line at every |

            if (parts.Length == 6)                  // a correct line has 6 parts
            {
                questions[questionCount] = parts[0];
                options[questionCount, 0] = parts[1];
                options[questionCount, 1] = parts[2];
                options[questionCount, 2] = parts[3];
                options[questionCount, 3] = parts[4];
                correctAns[questionCount] = parts[5];
                questionCount++;
            }
        }

        Console.WriteLine(questionCount + " questions loaded.");
    }

    // Asks the user to type a new question, then saves it to the file.
    public void AddQuestion()
    {
        if (questionCount == 100)
        {
            Console.WriteLine("No space for more questions.");
            return;
        }

        Console.WriteLine("\n--- ADD NEW QUESTION ---");
        questions[questionCount] = ReadText("Question : ");
        options[questionCount, 0] = ReadText("Option A : ");
        options[questionCount, 1] = ReadText("Option B : ");
        options[questionCount, 2] = ReadText("Option C : ");
        options[questionCount, 3] = ReadText("Option D : ");
        correctAns[questionCount] = ReadOption("Correct option (A/B/C/D): ");
        questionCount++;

        SaveQuestions();
        Console.WriteLine("Question saved! Total questions: " + questionCount);
    }

    // Writes all the questions from the arrays back into questions.txt.
    public void SaveQuestions()
    {
        string[] lines = new string[questionCount];

        for (int i = 0; i < questionCount; i++)
        {
            lines[i] = questions[i] + "|" + options[i, 0] + "|" + options[i, 1] + "|"
                     + options[i, 2] + "|" + options[i, 3] + "|" + correctAns[i];
        }

        File.WriteAllLines("questions.txt", lines);
    }


    // ===================== QUIZ METHODS =====================

    public void ConductQuiz()
    {
        if (questionCount == 0)
        {
            Console.WriteLine("There are no questions.");
            return;
        }

        // Step 1: student details
        Console.WriteLine("\n--- STUDENT DETAILS ---");
        rollNo = ReadText("Roll No : ");
        studentName = ReadText("Name    : ");
        totalAsked = ReadNumber("How many questions (1-" + questionCount + "): ", 1, questionCount);

        // Step 2: ask the questions one by one
        Console.WriteLine("\n--- QUIZ STARTED ---");
        for (int i = 0; i < totalAsked; i++)
        {
            Console.WriteLine("\nQ" + (i + 1) + ". " + questions[i]);
            Console.WriteLine("   A) " + options[i, 0]);
            Console.WriteLine("   B) " + options[i, 1]);
            Console.WriteLine("   C) " + options[i, 2]);
            Console.WriteLine("   D) " + options[i, 3]);

            studentAnswers[i] = ReadOption("Your answer: ");
        }

        // Step 3: check answers and show the result
        CalculateScore();
        CalculatePercentage();
        CalculateGrade();

        Console.WriteLine("\n===== RESULT =====");
        Console.WriteLine("Name       : " + studentName);
        Console.WriteLine("Roll No    : " + rollNo);
        Console.WriteLine("Score      : " + score + " out of " + totalAsked);
        Console.WriteLine("Percentage : " + percentage + "%");
        Console.WriteLine("Grade      : " + grade);

        // Step 4: show correct answers and save the result
        ShowAnswers();
        SaveResult();
    }

    // Adds 1 to score for every answer that matches the correct answer.
    public void CalculateScore()
    {
        score = 0;
        for (int i = 0; i < totalAsked; i++)
        {
            if (studentAnswers[i] == correctAns[i])
            {
                score++;
            }
        }
    }

    // Example: 7 correct out of 10  ->  7 * 100 / 10 = 70%
    public void CalculatePercentage()
    {
        percentage = score * 100 / totalAsked;
    }

    public void CalculateGrade()
    {
        if (percentage >= 90)
            grade = "A+";
        else if (percentage >= 80)
            grade = "A";
        else if (percentage >= 70)
            grade = "B";
        else if (percentage >= 60)
            grade = "C";
        else if (percentage >= 50)
            grade = "D";
        else
            grade = "F";
    }

    // Shows the student's answer and the correct answer for every question.
    public void ShowAnswers()
    {
        Console.WriteLine("\n===== CORRECT ANSWERS =====");
        for (int i = 0; i < totalAsked; i++)
        {
            Console.WriteLine("Q" + (i + 1) + ". " + questions[i]);

            if (studentAnswers[i] == correctAns[i])
            {
                Console.WriteLine("    Your answer: " + studentAnswers[i] + "  (Correct)");
            }
            else
            {
                Console.WriteLine("    Your answer: " + studentAnswers[i] + "  (Wrong)  Correct answer: " + correctAns[i]);
            }
        }
    }


    // ===================== RESULT METHODS =====================

    // Adds one line to the end of results.txt, for example:
    //   R-101|Ali Khan|7|10|70|B
    public void SaveResult()
    {
        string line = rollNo + "|" + studentName + "|" + score + "|" + totalAsked + "|"
                    + percentage + "|" + grade;

        File.AppendAllText("results.txt", line + "\n");
        Console.WriteLine("\nResult saved!");
    }

    // Reads every line of results.txt into the resultLines array.
    public void LoadResults()
    {
        resultCount = 0;

        if (File.Exists("results.txt") == false)
        {
            return;
        }

        string[] lines = File.ReadAllLines("results.txt");

        for (int i = 0; i < lines.Length && i < 200; i++)
        {
            resultLines[resultCount] = lines[i];
            resultCount++;
        }
    }

    // Shows the results of all students.
    public void ViewResults()
    {
        LoadResults();

        Console.WriteLine("\n===== ALL RESULTS =====");
        if (resultCount == 0)
        {
            Console.WriteLine("No results yet.");
            return;
        }

        for (int i = 0; i < resultCount; i++)
        {
            string[] parts = resultLines[i].Split('|');
            // parts[0]=Roll No, [1]=Name, [2]=Score, [3]=Total, [4]=Percentage, [5]=Grade

            Console.WriteLine((i + 1) + ". " + parts[1] + " (" + parts[0] + ")  Score: "
                + parts[2] + "/" + parts[3] + "  " + parts[4] + "%  Grade: " + parts[5]);
        }

        Console.WriteLine("Total students: " + resultCount);
    }


    // ===================== INPUT VALIDATION =====================

    // Keeps asking until the user types something (not empty).
    string ReadText(string message)
    {
        string text;
        do
        {
            Console.Write(message);
            text = Console.ReadLine();

            if (text == "")
                Console.WriteLine("Please type something.");

        } while (text == "");

        return text;
    }

    // Keeps asking until the user types A, B, C or D.
    // ToUpper() changes a small letter to a capital letter (b -> B).
    string ReadOption(string message)
    {
        string ans;
        do
        {
            Console.Write(message);
            ans = Console.ReadLine().ToUpper();

            if (ans != "A" && ans != "B" && ans != "C" && ans != "D")
                Console.WriteLine("Wrong input! Type A, B, C or D.");

        } while (ans != "A" && ans != "B" && ans != "C" && ans != "D");

        return ans;
    }

    // Keeps asking until the user types a number between min and max.
    // First we check that every character is a digit (0-9),
    // so Convert.ToInt32 will not crash if the user types letters.
    public int ReadNumber(string message, int min, int max)
    {
        int num = 0;
        bool ok;
        do
        {
            Console.Write(message);
            string input = Console.ReadLine();

            ok = true;
            if (input == "")
                ok = false;

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] < '0' || input[i] > '9')
                    ok = false;
            }

            if (ok == true)
            {
                num = Convert.ToInt32(input);
                if (num < min || num > max)
                    ok = false;
            }

            if (ok == false)
                Console.WriteLine("Wrong input! Type a number from " + min + " to " + max + ".");

        } while (ok == false);

        return num;
    }
}
