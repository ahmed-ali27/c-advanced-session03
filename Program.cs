namespace StudentGrade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise1

            //List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //foreach (var grade in grades)
            //{
            //    Console.WriteLine(grade);//print All Colection
            //}
            //Console.WriteLine($"The Count Grades is {grades.Count}");//8
            //Console.WriteLine(grades.First());//print First Element Of The List = 85
            //Console.WriteLine(grades.Last());//print Last Element Of The List = 65

            //Console.WriteLine("*********Sort the grades ascending, then print*********");
            ////Sort the grades ascending, then print
            //grades.Sort();
            //grades.OrderBy(grade => grade).ToList();
            //foreach (var item in grades)
            //{
            //    Console.WriteLine(item);

            //}

            //Console.WriteLine("*********Get the first grade above 90*********");
            //int isExixts = grades.Find(grade => grade > 90);
            //Console.WriteLine(isExixts);//first match will print ==> 92

            //Console.WriteLine("*********Get all grades below 75 (failing grades)*********");
            //List<int> gradesFailing = grades.FindAll(grade => grade < 75);

            //foreach (var item in gradesFailing)
            //{
            //    Console.WriteLine($" grades below 75: {item} is Failing");//70 & 65
            //}

            //Console.WriteLine("*********Remove all failing grades (below 75)*********");
            //grades.RemoveAll(grade => grade < 75);

            //Console.WriteLine("*********Check if any grade equals 100*********");
            //bool isFound = grades.Contains(100);
            //Console.WriteLine(isFound);//True

            //Console.WriteLine("*********Create a List<string>*********");
            //List<string> formateedGrades = grades.Select(grades => $"Grade: {grades}").ToList();
            //foreach (var grade in formateedGrades)
            //{
            //    Console.WriteLine(grade);
            //}
            #endregion

            #region Exercise2
            //SortedDictionary<int, string> score = new();
            //score.Add(500, "Ahmed");
            //score.Add(200, "Sara");
            //score.Add(800, "Ali");
            //score.Add(350, "Mona");

            //Console.WriteLine("***********Print all entries (they should be sorted by score automatically)***********");
            //foreach (var scoreItem in score)
            //{
            //    Console.WriteLine(scoreItem.Key);
            //}

            //Console.WriteLine("***********Access the first key and first value***********");
            //Console.WriteLine(score.First());//[200, Sara]
            //Console.WriteLine(score.Last());//[800, Ali]

            //Console.WriteLine("***********Check if score 500 exists***********");
            //bool isExists = score.ContainsKey(500);
            //Console.WriteLine(isExists);//True

            //Console.WriteLine("***********Safely get the player with score 999***********");
            //if (score.TryGetValue(999, out string playerName))
            //{
            //    Console.WriteLine($"Player with score 999 is: {playerName}");
            //}
            //else
            //{
            //    Console.WriteLine("The Score does not exist!");

            //}

            //Console.WriteLine("***********Remove the player with score 200 and print the updated list***********");
            //score.Remove(200);
            //foreach (var scoreItem in score)
            //{
            //    Console.WriteLine(scoreItem);
            //}

            #endregion

            #region Exercise3
            //Dictionary<string, int> phoneBook = new()
            //{
            //    ["Ahmed_ALi"] = 01022016305,
            //    ["Yossef_Saead"] = 01112223332,
            //    ["Sara_Zain"] = 01222555444,
            //    ["Mohmed_Reda"] = 01501235449,

            //};
            ////dd a new contact using [J syntax (add or update)
            //phoneBook["Mina_grges"] = 01114445556;
            ////Try adding a duplicate using .Add() — catch the exception and print the error
            //try
            //{
            //    phoneBook.Add("Ahmed_ALi", 01022016305);

            //}
            //catch (ArgumentException ex)
            //{

            //    Console.WriteLine($"Error occurred: {ex.Message}");
            //}
            ////Try adding a duplicate using .TryAdd() — print whether it succeeded
            //bool isAdded = phoneBook.TryAdd("Mohmed_Reda", 01501235449);
            //if (isAdded)
            //{
            //    Console.WriteLine($"Phone Number Is Add Succsufly ");
            //}
            //else
            //{
            //    Console.WriteLine("Failed to add: Name already exists!");

            //}
            ////Search for a contact that doesn't exist
            //bool isFoundPhoneNumber = phoneBook.ContainsKey("Alaa_Mahmoud");
            //Console.WriteLine(isFoundPhoneNumber);//False

            ////Get a contact with a fallback of "Not Found"
            //bool hasNumber = phoneBook.ContainsValue(01293958599);
            //if (hasNumber)
            //    Console.WriteLine("This Number Orady Exists");
            //else
            //    Console.WriteLine("Not Found");


            //Console.WriteLine(string.Join(" | " ,phoneBook.Keys));//print All Keys
            //Console.WriteLine(string.Join(" | ", phoneBook.Values));//Print All Values

            #endregion

            #region Exercise4
            //HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase);
            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");
            //Console.WriteLine(emails.Count);//outPut=2 //print Two Emails Because The StringComparer.OrdinalIgnoreCase The letters are sensitive andhashSet Without repetition this she haja mtkrre btchilha

            //HashSet<int> set_A = new() { 1, 2, 3, 4, 5 };
            //HashSet<int> set_B = new() { 4, 5, 6, 7, 8 };
            ////set_A.UnionWith(set_B);
            ////set_A.IntersectWith(set_B);
            ////set_A.ExceptWith(set_B);
            ////Console.WriteLine(string.Join(",", set_A));//4,5,6,7,8
            ////Console.WriteLine(string.Join(" | ", set_A));//4 | 5 | 6 | 7 | 8
            ////Console.WriteLine(string.Join("&", set_A));//2
            //HashSet<int> subSet = new() {1,2 };
            //bool isSubSetA = subSet.IsSubsetOf(set_A);
            //bool isSubSetB = subSet.IsSubsetOf(set_B);
            //Console.WriteLine(isSubSetA);//True is SubSet
            //Console.WriteLine(isSubSetB);//False not's SubSet


            #endregion

            #region Exercise5
            //Queue<string> simulator = new();

            //simulator.Enqueue("Report.pdf");
            //simulator.Enqueue("Invoice.pdf");
            //simulator.Enqueue("Letter.docx");
            //simulator.Enqueue("Resume.pdf");
            //simulator.Enqueue("Photo.jpg");

            ////Print the queue contents and Count
            //Console.WriteLine($"Count: {simulator.Count}");
            //foreach (var file in simulator)
            //{
            //    Console.WriteLine(file);
            //}

            ////Use Peek to see which document will print next (without removing)
            //Console.WriteLine($"Next document to print: {simulator.Peek()}");

            ////Process the queue: Dequeue each document and print "Printing: [name]
            //while (simulator.Count > 0)
            //{
            //    Console.WriteLine($"Printing: {simulator.Dequeue()}");
            //}

            ////Try TryDequeue on the now-empty queue — what happens?
            //if (simulator.TryDequeue(out string emptyResult))
            //{
            //    Console.WriteLine($"Result: {emptyResult}");
            //}
            //else
            //{
            //    Console.WriteLine("TryDequeue returned false safely because the queue is empty.");
            //}
            #endregion

            #region Exercise6
            //Stack<string> urls = new();
            //urls.Push("google.come");
            //urls.Push("github.com");
            //urls.Push("stackoverFlow.com");
            //urls.Push("youtube.com");
            //urls.Push("claude.ai");
            //Console.WriteLine(urls.Peek());//claude.ai
            //Console.WriteLine(urls.Pop());//claude.ai
            //Console.WriteLine(urls.Pop());//youtube.com
            //Console.WriteLine(urls.Pop());//stackoverFlow.com
            //Console.WriteLine(urls.Peek());// github.com

            //urls.Clear();
            //bool isPop = urls.TryPop(out string result);
            //if (isPop)
            //{
            //    Console.WriteLine($"Popped: {result}");
            //}
            //else
            //{
            //    Console.WriteLine("Stack is empty, TryPop safely returned false without crashing!");

            //}
            #endregion
        }
    }
}
