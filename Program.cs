
// class Program
// {
//     static void Main()
//     {
//         QuizOperations quiz = new QuizOperations();

//         Console.WriteLine("===== MCQ QUIZ SYSTEM =====");
//         Console.WriteLine("Welcome to the Quiz System!");

//         quiz.LoadQuestions();

//         int choice;
//         do
//         {
//             Console.WriteLine("\n========== MAIN MENU ==========");
//             Console.WriteLine("1. Start Quiz");
//             Console.WriteLine("2. Add New Question");
//             Console.WriteLine("3. View All Results");
//             Console.WriteLine("4. Exit");

//             Console.Write("Enter your choice: ");
//             choice = Convert.ToInt32(Console.ReadLine());

//             switch (choice)
//             {
//                 case 1:
//                     quiz.ConductQuiz();
//                     break;
//                 case 2:
//                     quiz.AddQuestion();
//                     break;
//                 case 3:
//                     quiz.ViewResults();
//                     break;
//                 case 4:
//                     Console.WriteLine("Thank you for using the Quiz System. Goodbye!");
//                     break;
//             }

//         } while (choice != 4);
//     }
// }
