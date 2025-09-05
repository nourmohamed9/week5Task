namespace week5Task
{
  abstract  class Question
    {
        public string Header { get; set; }   // Level
        public string Body { get; set; }     // Question text
        public int Marks { get; set; }

        public Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
        }
        public abstract void Show();
    }
    class TrueFalseQuestion : Question
    {
        public string CorrectAnswer { get; set; }

        public TrueFalseQuestion(string header, string body, int marks, string correctAnswer)
            : base(header, body, marks)
        {
            CorrectAnswer = correctAnswer;
        }
        public override void Show()
        {
            Console.WriteLine($"{Header} - {Body} (Marks: {Marks})");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
    }
    class ChooseOneQuestion: Question
    {
        public string[] Options { get; set; }
        public int CorrectAnswerIndex { get; set; }

        public ChooseOneQuestion(string header, string body, int marks, string[] options, int correctIndex)
            : base(header, body, marks)
        {
            Options = options;
            CorrectAnswerIndex = correctIndex;
        }
        public override void Show()
        {
            Console.WriteLine($"{Header} - {Body} (Marks: {Marks})");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }
    }
    class ChooseAllQuestion : Question
    {
        public string[] Options { get; set; }
        public int[] CorrectAnswers { get; set; }

        public ChooseAllQuestion(string header, string body, int marks, string[] options, int[] correctAnswers)
            : base(header, body, marks)
        {
            Options = options;
            CorrectAnswers = correctAnswers;
        }
        public override void Show()
        {
            Console.WriteLine($"{Header} - {Body} (Marks: {Marks})");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
            List<Question> qList = new List<Question>();


            Console.WriteLine("how many question you want:");
            int num = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine("type of question you want ");
                Console.WriteLine("1. true or false " +
                    "2.choose one question" +
                    "3. multi choice question");
                Console.WriteLine("choose between 1-2-3");
                int chooce1 = Convert.ToInt32(Console.ReadLine());
                if (chooce1 == 1)
                {
                    Console.WriteLine("enter question level :");
                    string level = Console.ReadLine();
                    Console.WriteLine("enter question  :");
                    string question = Console.ReadLine();
                    Console.WriteLine("enter question mark :");
                    int mark1 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("enter true answer");
                    string answer1 =  Console.ReadLine();
                    qList.Add(new TrueFalseQuestion(level, question, mark1, answer1));
                }
                else if (chooce1 == 2)
                {


                    Console.WriteLine("enter question level :");
                    string level = Console.ReadLine();
                    Console.WriteLine("enter question  :");
                    string question = Console.ReadLine();
                    Console.WriteLine("enter question mark :");
                    int mark1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("enter choose number1:");
                    string c1 = Console.ReadLine();
                    Console.WriteLine("enter choose number2:");
                    string c2 = Console.ReadLine();
                    Console.WriteLine("enter choose number3:");
                    string c3 = Console.ReadLine();
                    Console.WriteLine("enter choose number4:");
                    string c4 = Console.ReadLine();

                    string[] options = { c1, c2, c3, c4 };

                    Console.WriteLine("enter correct answer index (1-4):");
                    int correctIndex = Convert.ToInt32(Console.ReadLine()) - 1;
                    qList.Add(new ChooseOneQuestion(level, question, mark1, options, correctIndex));
                }
                else if (chooce1 == 3)
                {


                    Console.WriteLine("enter question level :");
                    string level = Console.ReadLine();
                    Console.WriteLine("enter question  :");
                    string question = Console.ReadLine();
                    Console.WriteLine("enter question mark :");
                    int mark1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("enter choose number1:");
                    string c1 = Console.ReadLine();
                    Console.WriteLine("enter choose number2:");
                    string c2 = Console.ReadLine();
                    Console.WriteLine("enter choose number3:");
                    string c3 = Console.ReadLine();
                    Console.WriteLine("enter choose number4:");
                    string c4 = Console.ReadLine();

                    string[] options = { c1, c2, c3, c4 };

                    Console.WriteLine("enter correct answers (like: 1 3):");
                    string[] answer1 = Console.ReadLine().Split(" ");
                    int[] correctAnswers = Array.ConvertAll(answer1, int.Parse);
                    for (int j = 0; j < correctAnswers.Length; j++)
                    {
                        correctAnswers[j] -= 1; // نخليها تبدأ من 0
                    }
                    qList.Add(new ChooseAllQuestion(level, question, mark1, options, correctAnswers));

                }
            }
            Console.WriteLine("=========start Exam ==========");

            DateTime dateTimeh = DateTime.Now;
            Console.WriteLine($"time of exam : {dateTimeh}");
            int totalMarks = 0;
            int studentGrade = 0;

           

            foreach (var q in qList)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine($"Question: {q.Body} (Marks: {q.Marks})");
                q.Show();

                Console.Write("Enter your answer: ");
                string answer = Console.ReadLine();

                // التصحيح
                if (q is TrueFalseQuestion tf)
                {
                    if (answer.ToLower() == tf.CorrectAnswer.ToLower())
                        studentGrade += q.Marks;
                }
                else if (q is ChooseOneQuestion co)
                {
                    int studentAns = Convert.ToInt32(answer) - 1; // علشان يبدأ من 0
                    if (studentAns == co.CorrectAnswerIndex)
                        studentGrade += q.Marks;
                }
                else if (q is ChooseAllQuestion ca)
                {
                    string[] studentAns = answer.Split(" ");
                    int[] ansIndex = Array.ConvertAll(studentAns, int.Parse);
                    for (int j = 0; j < ansIndex.Length; j++)
                        ansIndex[j] -= 1;

                    if (ansIndex.All(a => ca.CorrectAnswers.Contains(a)) &&
                        ca.CorrectAnswers.All(a => ansIndex.Contains(a)))
                    {
                        studentGrade += q.Marks;
                    }
                }

                totalMarks += q.Marks;
            }

            DateTime endTime = DateTime.Now;
            Console.WriteLine("==============================");
            Console.WriteLine($"Exam finished at: {endTime}");
            Console.WriteLine($"Your grade: {studentGrade}/{totalMarks}");
        }
        /* foreach (var q in qList)
         {
             Console.WriteLine("----------------------------");
             Console.WriteLine($"Type of question: {q.GetType().Name}");
             Console.WriteLine($"Level: {q.Header}");
             Console.WriteLine($"Marks: {q.Marks}");
             Console.WriteLine($"Question: {q.Body}");
             q.Show();
         }*/

    }

        }
    
