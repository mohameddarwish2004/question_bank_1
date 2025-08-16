namespace Question_Bank_Task
{
    internal class Program
    {
        abstract class Question
        {
            public string Text { get; set; }
            public int Mark { get; set; }

            public Question(string text, int mark)
            {
                Text = text;
                Mark = mark;
            }

            public abstract void Display();
            public abstract bool CheckAnswer();
        }

        class OneChoice : Question
        {
            public List<string> Options { get; set; }
            public string CorrectAnswer { get; set; }

            public OneChoice(string text, int mark, List<string> options, string answer)
                : base(text, mark)
            {
                Options = options;
                CorrectAnswer = answer;
            }

            public override void Display()
            {
                Console.WriteLine(Text);
                for (int i = 0; i < Options.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Options[i]}");
                }
            }

            public override bool CheckAnswer()
            {
                Console.Write("Your answer: ");
                string ans = Console.ReadLine();

                if (ans == CorrectAnswer)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        class MultipleChoice : Question
        {
            public List<string> Options { get; set; }
            public List<string> CorrectAnswers { get; set; }

            public MultipleChoice(string text, int mark, List<string> options, List<string> answers)
                : base(text, mark)
            {
                Options = options;
                CorrectAnswers = answers;
            }

            public override void Display()
            {
                Console.WriteLine(Text);
                for (int i = 0; i < Options.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Options[i]}");
                }
            }

            public override bool CheckAnswer()
            {
                Console.WriteLine("Enter all correct answers separated by commas:");
                string ans = Console.ReadLine();

                string[] userAnswers = ans.Split(',');
                bool input = true;

                if (userAnswers.Length != CorrectAnswers.Count)
                {
                    input = false;
                }
                else
                {
                    for (int i = 0; i < userAnswers.Length; i++)
                    {
                        if (userAnswers[i].ToLower() != CorrectAnswers[i].ToLower())
                        {
                            input = false;
                            break;
                        }
                    }
                }
                if (input == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        class TrueFalse : Question
        {
            public bool CorrectAnswer { get; set; }

            public TrueFalse(string text, int mark, bool answer)
                : base(text, mark)
            {
                CorrectAnswer = answer;
            }

            public override void Display()
            {
                Console.WriteLine($"{Text} (true/false)");
            }

            public override bool CheckAnswer()
            {
                while (true)
                {
                    Console.Write("Your answer (true/false): ");
                    string input = Console.ReadLine().ToLower();
                    if (input == "true" || input == "t" || input == "yes" || input == "y") return CorrectAnswer == true;
                    if (input == "false" || input == "f" || input == "no" || input == "n") return CorrectAnswer == false;
                    Console.WriteLine("Invalid input. Try again.");
                }
            }
        }

        class Application
        {
            static public List<string> GetOptions(int count)
            {
                var options = new List<string>();
                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Option {i + 1}: ");
                    options.Add(Console.ReadLine());
                }
                return options;


            }
            static public List<string> GetCorrectAnswers(int count)
            {
                var answers = new List<string>();
                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Correct answer {i + 1}: ");
                    answers.Add(Console.ReadLine());
                }
                return answers;
            }
            static public void AddQuestion(List<Question> questions)
            {
                Console.Write("Enter number of questions: ");
                int num = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < num; i++)
                {
                    Console.WriteLine($"Question {i + 1}");
                    Console.WriteLine("1. One Choice");
                    Console.WriteLine("2. Multiple Choice");
                    Console.WriteLine("3. true/false");
                    Console.Write("Select type: ");
                    int type = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter question text: ");
                    string text = Console.ReadLine();

                    Console.Write("Enter mark: ");
                    int mark = Convert.ToInt32(Console.ReadLine());

                    if (type == 1)
                    {
                        var options = GetOptions(4);
                        Console.Write("Enter correct answer: ");
                        string correct = Console.ReadLine();
                        questions.Add(new OneChoice(text, mark, options, correct));
                    }
                    else if (type == 2)
                    {
                        var options = GetOptions(4);
                        Console.Write("How many correct answers? ");
                        int count = Convert.ToInt32(Console.ReadLine());
                        var correctAnswers = new List<string>();
                        for (int c = 0; c < count; c++)
                        {
                            Console.Write($"Correct answer {c + 1}: ");
                            correctAnswers.Add(Console.ReadLine());
                        }
                        questions.Add(new MultipleChoice(text, mark, options, correctAnswers));
                    }
                    else if (type == 3)
                    {
                        Console.Write("Enter correct answer (true/false): ");
                        bool correct = Convert.ToBoolean(Console.ReadLine());
                        questions.Add(new TrueFalse(text, mark, correct));
                    }
                    else
                    {
                        Console.WriteLine("The choice is not available");
                    }
                }
            }
            static public void DisplayQuestions(List<Question> questions)
            {

                Console.WriteLine("..... Exam start ....");
                int totalScore = 0;
                foreach (var T in questions)
                {
                    T.Display();
                    if (T.CheckAnswer())
                    {
                        Console.WriteLine("correct");
                        totalScore += T.Mark;
                    }
                    else
                    {
                        Console.WriteLine("wrong");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine($"your total mark: {totalScore}");
            }



        }

        static void Main()
        {
            List<Question> questions = new List<Question>();

            Application.AddQuestion(questions);
            Application.DisplayQuestions(questions);

        }
    }
}